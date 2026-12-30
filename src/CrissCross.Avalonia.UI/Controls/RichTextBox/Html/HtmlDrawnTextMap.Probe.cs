// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Text;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>
/// Asks the parser how it reads each character data section and each element that can hold text, by parsing a copy of the source
/// that numbers them.
/// </summary>
internal static partial class HtmlDrawnTextMap
{
    /// <summary>The character before a number written into a character data section.</summary>
    private const char ProbeStart = '\uE000';

    /// <summary>The character after a number written into a character data section.</summary>
    private const char ProbeEnd = '\uE001';

    /// <summary>The attribute that numbers an element.</summary>
    private const string ProbeAttribute = "data-crisscross-probe";

    /// <summary>The elements of drawings and formulas whose content is read as HTML, where a null character is dropped.</summary>
    private static readonly string[] HtmlContainers = ["foreignObject", "desc", "title", "mi", "mo", "mn", "ms", "mtext"];

    /// <summary>Parses the numbered copy of a source.</summary>
    /// <param name="source">The source.</param>
    /// <param name="parse">Parses the copy and gets its body.</param>
    /// <returns>How the parser reads the numbered parts.</returns>
    internal static ParsedSource ReadParse(string source, Func<string, HtmlNode> parse)
    {
        var parsed = new ParsedSource([], [], []);
        var starts = new List<int>();
        var probe = WriteProbe(source, starts);
        if (starts.Count == 0)
        {
            return parsed;
        }

        var body = parse(probe);

        // A comment or text after the end of the document is not inside its root element.
        foreach (var node in body.Owner!.Descendants())
        {
            if (node is { IsElement: true } element)
            {
                ReadElement(element, starts, parsed);
            }
            else if (node is { IsText: true } text)
            {
                ReadSections(source, text, starts, parsed);
            }
        }

        return parsed;
    }

    /// <summary>Finds the next character that can start a numbered part: a bracket or a null character.</summary>
    /// <param name="source">The source.</param>
    /// <param name="start">The first position to look at.</param>
    /// <returns>The position, or -1.</returns>
    internal static int FindNumbered(string source, int start)
    {
        var found = source.AsSpan(start).IndexOfAny('<', '\0');
        return found < 0 ? found : start + found;
    }

    /// <summary>
    /// Writes the source with a number in each character data section and each element that can hold text, and in place of each null
    /// character.
    /// </summary>
    /// <param name="source">The source.</param>
    /// <param name="starts">Receives the source position of each number.</param>
    /// <returns>The numbered copy.</returns>
    private static string WriteProbe(string source, List<int> starts)
    {
        // Most markup has nothing to mark, and is then not copied.
        StringBuilder? probe = null;
        var copied = 0;
        for (var index = FindNumbered(source, 0); index >= 0; index = FindNumbered(source, index + 1))
        {
            var part = ReadNumbered(source, index);
            if (part.Resume == 0)
            {
                continue;
            }

            probe ??= new(source.Length);
            _ = probe.Append(source, copied, part.Kept - copied);
            _ = part.IsAttribute
                ? probe.Append(' ').Append(ProbeAttribute).Append('=').Append(starts.Count).Append(' ')
                : probe.Append(ProbeStart).Append(starts.Count).Append(ProbeEnd);
            copied = part.Resume;
            starts.Add(index);
        }

        return probe?.Append(source, copied, source.Length - copied).ToString() ?? source;
    }

    /// <summary>Finds what is numbered at a bracket or a null character.</summary>
    /// <param name="source">The source.</param>
    /// <param name="index">The position of the bracket or null character.</param>
    /// <returns>Where the number goes, or nothing when the bracket starts neither a section nor an element that can hold text.</returns>
    private static NumberedPart ReadNumbered(string source, int index)
    {
        // The parser drops a null character in HTML and draws one in a drawing or formula, so a number in its place shows which it did.
        if (source[index] == '\0')
        {
            return new(index, index + 1, false);
        }

        if (source.AsSpan(index).StartsWith(CharacterDataStart, StringComparison.Ordinal))
        {
            var after = index + CharacterDataStart.Length;
            return new(after, after, false);
        }

        if (HtmlMarkup.IsMarkup(source, index) && HoldsText(HtmlMarkup.GetName(source.AsSpan(index)), source[index + 1]))
        {
            var after = index + 1 + HtmlMarkup.GetName(source.AsSpan(index)).Length;
            return new(after, after, true);
        }

        return default;
    }

    /// <summary>Determines whether a tag starts an element whose content can be text rather than markup.</summary>
    /// <param name="name">The tag name.</param>
    /// <param name="second">The character after the opening bracket.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    private static bool HoldsText(ReadOnlySpan<char> name, char second)
    {
        if (!char.IsAsciiLetter(second))
        {
            return false;
        }

        foreach (var (element, _) in LiteralElements)
        {
            if (name.Equals(element, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return name.Equals("script", StringComparison.OrdinalIgnoreCase) || name.Equals("style", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Records whether a numbered element is an HTML element or part of a drawing or formula.</summary>
    /// <param name="element">The element.</param>
    /// <param name="starts">The source position of each number.</param>
    /// <param name="parsed">Receives the answer.</param>
    private static void ReadElement(HtmlNode element, List<int> starts, ParsedSource parsed)
    {
        if (element.GetAttribute(ProbeAttribute) is { } value
            && int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var number)
            && number < starts.Count)
        {
            parsed.Elements[starts[number]] = element.Namespace != HtmlNamespaceKind.Html;
        }
    }

    /// <summary>Records the sections and the null characters whose numbers are in a run of text.</summary>
    /// <param name="source">The source.</param>
    /// <param name="text">The text.</param>
    /// <param name="starts">The source position of each number.</param>
    /// <param name="parsed">Receives the sections and the null characters that are drawn.</param>
    private static void ReadSections(string source, HtmlNode text, List<int> starts, ParsedSource parsed)
    {
        // The content of a template is not walked, so the text has a parent element.
        var drawsNull = DrawsNull(text.ParentElement!);
        var data = text.Data.AsSpan();
        for (var start = data.IndexOf(ProbeStart); start >= 0; start = data.IndexOf(ProbeStart))
        {
            data = data[(start + 1)..];
            var end = data.IndexOf(ProbeEnd);
            if (end <= 0 || !int.TryParse(data[..end], NumberStyles.None, CultureInfo.InvariantCulture, out var number) || number >= starts.Count)
            {
                continue;
            }

            var position = starts[number];
            if (source[position] != '\0')
            {
                parsed.Sections[position] = drawsNull;
            }
            else if (drawsNull)
            {
                _ = parsed.DrawnNulls.Add(position);
            }
        }
    }

    /// <summary>Determines whether a null character in a section of an element is drawn.</summary>
    /// <param name="parent">The element that holds the section.</param>
    /// <returns><see langword="true"/> for an element of a drawing or formula that does not hold HTML.</returns>
    private static bool DrawsNull(HtmlNode parent) =>
        parent.Namespace != HtmlNamespaceKind.Html
        && Array.IndexOf(HtmlContainers, parent.LocalName) < 0
        && !(parent.LocalName == "annotation-xml" && parent.GetAttribute("encoding") is { } encoding
            && (encoding.Equals("text/html", StringComparison.OrdinalIgnoreCase) || encoding.Equals("application/xhtml+xml", StringComparison.OrdinalIgnoreCase)));

    /// <summary>How the parser reads the numbered parts of a source.</summary>
    /// <param name="Sections">The start of each character data section that holds text, and whether a null character in it is drawn.</param>
    /// <param name="Elements">The start of each element that can hold text, and whether it is part of a drawing or formula.</param>
    /// <param name="DrawnNulls">The position of each null character that is drawn, because it is text of a drawing or formula.</param>
    internal readonly record struct ParsedSource(Dictionary<int, bool> Sections, Dictionary<int, bool> Elements, HashSet<int> DrawnNulls);

    /// <summary>A place in the source where the numbered copy holds a number.</summary>
    /// <param name="Kept">The position after the source that is copied before the number.</param>
    /// <param name="Resume">The position the copy goes on from. Nothing is 0.</param>
    /// <param name="IsAttribute">Whether the number is written as an attribute of a tag, and not as text.</param>
    private readonly record struct NumberedPart(int Kept, int Resume, bool IsAttribute);
}
