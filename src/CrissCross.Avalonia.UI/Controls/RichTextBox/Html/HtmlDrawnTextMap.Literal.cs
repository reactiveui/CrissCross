// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Finds the parts of the source that the parser reads as text, whatever tags they appear to hold.</summary>
internal static partial class HtmlDrawnTextMap
{
    /// <summary>The elements whose content the parser reads as text, and whether it reads references in it.</summary>
    private static readonly LiteralElement[] LiteralElements =
        [new("xmp", false), new("noembed", false), new("noframes", false), new("plaintext", false), new("textarea", true), new("title", true)];

    /// <summary>Finds where markup can next start after a piece of markup.</summary>
    /// <param name="source">The source.</param>
    /// <param name="start">The start of the markup.</param>
    /// <param name="parsed">How the parser reads the source.</param>
    /// <returns>The position after the markup, and after what follows it that is text rather than markup.</returns>
    internal static int GetNextMarkup(string source, int start, ParsedSource parsed)
    {
        if (parsed.Sections.ContainsKey(start))
        {
            var close = source.IndexOf(CharacterDataEnd, start, StringComparison.Ordinal);
            return close < 0 ? source.Length : close + CharacterDataEnd.Length;
        }

        if (!parsed.Elements.TryGetValue(start, out var isForeign) || HtmlMarkup.FindTagEnd(source, start) is not (>= 0 and var tagEnd))
        {
            return HtmlMarkup.GetEnd(source, start);
        }

        // Inside a drawing or formula a script or style holds markup, like any other element.
        if (isForeign)
        {
            return tagEnd + 1;
        }

        // The text of an element starts at the end of its tag, before the end that is passed for a hidden element.
        var text = GetElementText(source, start, tagEnd + 1, false);
        return text.End > 0 ? text.End : HtmlMarkup.GetEnd(source, start);
    }

    /// <summary>Finds the text that starts with a character data section.</summary>
    /// <param name="source">The source.</param>
    /// <param name="index">The position.</param>
    /// <param name="parsed">How the parser reads the source.</param>
    /// <returns>The section, or nothing where there is none or the parser reads it as a comment.</returns>
    private static LiteralText GetCharacterData(string source, int index, ParsedSource parsed)
    {
        if (!parsed.Sections.TryGetValue(index, out var drawsNull))
        {
            return default;
        }

        var end = source.IndexOf(CharacterDataEnd, index, StringComparison.Ordinal);
        return new(end < 0 ? source.Length : end, false, true, drawsNull);
    }

    /// <summary>Finds the text that follows the start tag of an element whose content is not markup.</summary>
    /// <param name="source">The source.</param>
    /// <param name="start">The start of the markup.</param>
    /// <param name="end">The position after the markup.</param>
    /// <param name="isForeign">Whether the markup is inside a drawing or formula.</param>
    /// <returns>The text, or nothing for any other markup.</returns>
    private static LiteralText GetElementText(string source, int start, int end, bool isForeign)
    {
        if (isForeign || source[start + 1] is '/' or '!' or '?')
        {
            return default;
        }

        var name = HtmlMarkup.GetName(source.AsSpan(start));
        foreach (var (element, readsReferences) in LiteralElements)
        {
            if (name.Equals(element, StringComparison.OrdinalIgnoreCase))
            {
                return new(GetClosing(source, end, element), readsReferences, false, true);
            }
        }

        return default;
    }

    /// <summary>Finds where the text of an element ends.</summary>
    /// <param name="source">The source.</param>
    /// <param name="start">The position after the start tag.</param>
    /// <param name="element">The element name.</param>
    /// <returns>The position of its end tag, or the end of the source. Plain text never ends.</returns>
    private static int GetClosing(string source, int start, string element)
    {
        var closing = element == "plaintext" ? -1 : source.IndexOf($"</{element}", start, StringComparison.OrdinalIgnoreCase);
        return closing < 0 ? source.Length : closing;
    }

    /// <summary>A part of the source that is read as text.</summary>
    /// <param name="End">The position after it. Nothing is 0.</param>
    /// <param name="ReadsReferences">Whether references are read in it.</param>
    /// <param name="IsSection">Whether it is a character data section, whose start and end stay as they are.</param>
    /// <param name="DrawsNull">Whether a null character in it is drawn.</param>
    private readonly record struct LiteralText(int End, bool ReadsReferences, bool IsSection, bool DrawsNull);
}
