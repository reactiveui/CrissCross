// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Buffers;
using System.Globalization;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Writes the marked copy of the source, and reads its markers.</summary>
internal static partial class HtmlDrawnTextMap
{
    /// <summary>The number of different markers. They fill the two private use planes.</summary>
    internal const int MarkerCount = PlaneMarkers + PlaneMarkers;

    /// <summary>The start of a character data section.</summary>
    private const string CharacterDataStart = "<![CDATA[";

    /// <summary>The end of a character data section.</summary>
    private const string CharacterDataEnd = "]]>";

    /// <summary>The first marker.</summary>
    private const int FirstMarker = 0xF0000;

    /// <summary>The number of characters in one plane that can be markers.</summary>
    private const int PlaneMarkers = 0xFFFE;

    /// <summary>The number of code points in one plane.</summary>
    private const int PlaneSize = 0x10000;

    /// <summary>The number of characters in the longest entity name, with its semicolon.</summary>
    private const int LongestEntityName = 32;

    /// <summary>The number of UTF-16 units of a marker.</summary>
    private const int MarkerUnits = 2;

    /// <summary>The characters that HTML treats as white space, which stay as they are because they change how markup is read.</summary>
    private static readonly SearchValues<char> Spaces = SearchValues.Create(" \t\r\n\f");

    /// <summary>The characters that stay as they are, because they are white space or the parser can drop them.</summary>
    private static readonly SearchValues<char> Unmarked = SearchValues.Create(" \t\r\n\f\0");

    /// <summary>The elements whose content is never drawn, and is left as it is.</summary>
    private static readonly string[] HiddenTextElements = ["script", "style"];

    /// <summary>Finds the number of a marker from its slot, which markers share when a source has more characters than there are slots.</summary>
    /// <param name="slot">The slot.</param>
    /// <param name="last">The number of the marker read before this one.</param>
    /// <returns>The number with the slot that is nearest to the last one.</returns>
    internal static int ResolveMarker(int slot, int last) => slot + (Math.Max(0, last - slot + PlaneMarkers) / MarkerCount * MarkerCount);

    /// <summary>Appends one marker.</summary>
    /// <param name="marked">The marked source.</param>
    /// <param name="number">The number of the marker.</param>
    internal static void AppendMarker(StringBuilder marked, int number)
    {
        var slot = number % MarkerCount;
        var rune = new Rune(FirstMarker + (slot < PlaneMarkers ? slot : slot - PlaneMarkers + PlaneSize));
        Span<char> units = stackalloc char[MarkerUnits];
        _ = marked.Append(units[..rune.EncodeToUtf16(units)]);
    }

    /// <summary>Reads one marker.</summary>
    /// <param name="drawn">The drawn text of the marked source.</param>
    /// <param name="index">The position.</param>
    /// <param name="last">The number of the marker read before this one.</param>
    /// <param name="number">Receives the number of the marker.</param>
    /// <param name="length">Receives the number of characters of the marker.</param>
    /// <returns><see langword="true"/> when a marker is there.</returns>
    internal static bool TryReadMarker(string drawn, int index, int last, out int number, out int length)
    {
        number = 0;
        length = 0;
        if (!Rune.TryGetRuneAt(drawn, index, out var rune) || rune.Value < FirstMarker)
        {
            return false;
        }

        var offset = rune.Value - FirstMarker;
        number = ResolveMarker(offset < PlaneSize ? offset : offset - PlaneSize + PlaneMarkers, last);
        length = rune.Utf16SequenceLength;
        return true;
    }

    /// <summary>Reads a character reference as the parser reads one in text.</summary>
    /// <param name="source">The source.</param>
    /// <param name="start">The position of the ampersand.</param>
    /// <returns>The position after the reference and the text it stands for, or the next position and nothing when there is none.</returns>
    internal static CharacterReference ReadReference(string source, int start) =>
        start + 1 < source.Length && source[start + 1] == '#' ? ReadNumericReference(source, start) : ReadNamedReference(source, start);

    /// <summary>Reads a named character reference.</summary>
    /// <param name="source">The source.</param>
    /// <param name="start">The position of the ampersand.</param>
    /// <returns>The position after the reference and the text it stands for, or the next position and nothing when there is none.</returns>
    private static CharacterReference ReadNamedReference(string source, int start)
    {
        var index = start + 1;
        while (index < source.Length && index - start <= LongestEntityName && char.IsAsciiLetterOrDigit(source[index]))
        {
            index++;
        }

        if (index < source.Length && source[index] == ';' && HtmlEntities.GetString(source.AsSpan((start + 1)..(index + 1))) is { } symbol)
        {
            return new(index + 1, symbol);
        }

        // Some old names are read without their semicolon, even when letters follow them.
        for (var end = index; end > start + 1; end--)
        {
            if (HtmlEntities.GetString(source.AsSpan((start + 1)..end)) is { } legacy)
            {
                return new(end, legacy);
            }
        }

        return new(start + 1, null);
    }

    /// <summary>Reads a numeric character reference.</summary>
    /// <param name="source">The source.</param>
    /// <param name="start">The position of the ampersand, which a number sign follows.</param>
    /// <returns>The position after the reference and the text it stands for, or the next position and nothing when there is none.</returns>
    private static CharacterReference ReadNumericReference(string source, int start)
    {
        var first = start + "&#".Length;
        var isHex = first < source.Length && source[first] is 'x' or 'X';
        first += isHex ? 1 : 0;
        var end = SkipDigits(source, first, isHex);
        if (end == first)
        {
            return new(start + 1, null);
        }

        var decoded = GetNumberedText(source.AsSpan(first, end - first), isHex);
        return new(end < source.Length && source[end] == ';' ? end + 1 : end, decoded);
    }

    /// <summary>Gets the text that the number of a character reference stands for.</summary>
    /// <param name="digits">The digits.</param>
    /// <param name="isHex">Whether the digits are hexadecimal.</param>
    /// <returns>The character, or the replacement character for a number that is not one.</returns>
    private static string GetNumberedText(ReadOnlySpan<char> digits, bool isHex)
    {
        var style = isHex ? NumberStyles.AllowHexSpecifier : NumberStyles.None;
        var isRead = int.TryParse(digits, style, CultureInfo.InvariantCulture, out var code);
        return isRead && code > 0 && Rune.IsValid(code) ? char.ConvertFromUtf32(code) : "\uFFFD";
    }

    /// <summary>Skips the digits of a numeric character reference.</summary>
    /// <param name="source">The source.</param>
    /// <param name="index">The first position to look at.</param>
    /// <param name="isHex">Whether the digits are hexadecimal.</param>
    /// <returns>The position of the next other character, or the end of the source.</returns>
    private static int SkipDigits(string source, int index, bool isHex)
    {
        while (index < source.Length && (isHex ? char.IsAsciiHexDigit(source[index]) : char.IsAsciiDigit(source[index])))
        {
            index++;
        }

        return index;
    }

    /// <summary>Writes the source with a marker in place of each character of its text.</summary>
    /// <param name="source">The source.</param>
    /// <param name="parsed">How the parser reads the source.</param>
    /// <param name="marked">Receives the marked source.</param>
    /// <param name="markers">Receives the source range of each marker.</param>
    private static void Mark(string source, ParsedSource parsed, StringBuilder marked, List<SourceRange> markers)
    {
        var index = 0;
        LiteralText literal = default;
        while (index < source.Length)
        {
            if (index < literal.End)
            {
                index = MarkCharacter(source, index, literal, marked, markers);
                continue;
            }

            var section = GetCharacterData(source, index, parsed);
            if (section.End > index)
            {
                literal = section;
                _ = marked.Append(CharacterDataStart);
                index += CharacterDataStart.Length;
            }
            else if (literal.IsSection && index == literal.End)
            {
                literal = default;
                _ = marked.Append(CharacterDataEnd);
                index += CharacterDataEnd.Length;
            }
            else if (HtmlMarkup.IsMarkup(source, index))
            {
                var isRead = parsed.Elements.TryGetValue(index, out var isForeign);
                var end = CopyMarkup(source, index, isForeign, marked, markers);
                literal = GetElementText(source, index, end, !isRead || isForeign);
                index = end;
            }
            else
            {
                index = MarkCharacter(source, index, new(source.Length, true, false, parsed.DrawnNulls.Contains(index)), marked, markers);
            }
        }
    }

    /// <summary>Copies a tag or comment, with a marker as the address of a picture, and the content of a script or style after it.</summary>
    /// <param name="source">The source.</param>
    /// <param name="start">The start of the markup.</param>
    /// <param name="isForeign">Whether it is inside a drawing or formula.</param>
    /// <param name="marked">Receives the marked source.</param>
    /// <param name="markers">Receives the source range of each marker.</param>
    /// <returns>The position after what was copied.</returns>
    private static int CopyMarkup(string source, int start, bool isForeign, StringBuilder marked, List<SourceRange> markers)
    {
        var name = HtmlMarkup.GetName(source.AsSpan(start));
        var end = GetMarkupEnd(source, start, name, isForeign);
        var copied = start;
        if (HtmlMarkup.IsPicture(source, start)
            && !string.IsNullOrWhiteSpace(WebUtility.HtmlDecode(HtmlMarkup.GetAttribute(source, start, "src").ToString())))
        {
            // The first of two attributes with one name counts, so the marker goes before the address that is written.
            copied = start + 1 + name.Length;
            _ = marked.Append(source, start, copied - start).Append(" src=\"");
            AppendMarker(marked, markers.Count);
            _ = marked.Append('"');
            markers.Add(new(start, end));
        }

        _ = marked.Append(source, copied, end - copied);
        return end;
    }

    /// <summary>Finds the end of markup that stays as it is.</summary>
    /// <param name="source">The source.</param>
    /// <param name="start">The start of the markup.</param>
    /// <param name="name">The tag name.</param>
    /// <param name="isForeign">Whether it is inside a drawing or formula.</param>
    /// <returns>The position after the tag or comment, and after the content of a script or style.</returns>
    private static int GetMarkupEnd(string source, int start, ReadOnlySpan<char> name, bool isForeign)
    {
        if (source[start + 1] is '!' or '?')
        {
            return HtmlMarkup.GetEnd(source, start);
        }

        var tagEnd = HtmlMarkup.FindTagEnd(source, start);
        if (tagEnd < 0)
        {
            return source.Length;
        }

        // Inside a drawing a script or style holds text that is drawn, like any other element.
        if (source[start + 1] == '/' || isForeign)
        {
            return tagEnd + 1;
        }

        foreach (var element in HiddenTextElements)
        {
            if (name.Equals(element, StringComparison.OrdinalIgnoreCase))
            {
                return GetClosing(source, tagEnd + 1, element);
            }
        }

        return tagEnd + 1;
    }

    /// <summary>Writes one character or character reference, with a marker for each unit that it draws.</summary>
    /// <param name="source">The source.</param>
    /// <param name="index">The position.</param>
    /// <param name="literal">How the text there is read.</param>
    /// <param name="marked">Receives the marked source.</param>
    /// <param name="markers">Receives the source range of each marker.</param>
    /// <returns>The position after it.</returns>
    private static int MarkCharacter(string source, int index, LiteralText literal, StringBuilder marked, List<SourceRange> markers)
    {
        var (end, decoded) = source[index] == '&' && literal.ReadsReferences ? ReadReference(source, index) : new(index + 1, null);

        // A byte order mark is dropped only at the start.
        if (IsKept(source[index], decoded, literal) || (index == 0 && source[index] == '\uFEFF'))
        {
            _ = marked.Append(source, index, end - index);
            return end;
        }

        // The parser handles the text before a bracket apart from the text after it, which in a table moves them differently,
        // so the bracket stays in front of its marker.
        if (source[index] == '<')
        {
            _ = marked.Append('<');
        }

        for (var unit = 0; unit < (decoded?.Length ?? 1); unit++)
        {
            AppendMarker(marked, markers.Count);
            markers.Add(new(index, end));
        }

        return end;
    }

    /// <summary>Determines whether a character or reference stays as it is.</summary>
    /// <param name="character">The character, or the ampersand of the reference.</param>
    /// <param name="decoded">The text of the reference, or <see langword="null"/> for a character.</param>
    /// <param name="literal">How the text there is read.</param>
    /// <returns><see langword="true"/> for white space and the characters a marker would change the reading of.</returns>
    private static bool IsKept(char character, string? decoded, LiteralText literal)
    {
        if (decoded is not null)
        {
            return decoded.Length == 1 && Spaces.Contains(decoded[0]);
        }

        return character == '\0' ? !literal.DrawsNull : Unmarked.Contains(character);
    }
}
