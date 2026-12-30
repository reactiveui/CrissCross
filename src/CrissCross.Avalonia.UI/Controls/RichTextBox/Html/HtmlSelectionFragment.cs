// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Text;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Copies source markup while preserving the ancestors of a text selection.</summary>
internal static class HtmlSelectionFragment
{
    /// <summary>HTML elements that have no closing tag.</summary>
    private static readonly HashSet<string> VoidElements = [with(StringComparer.OrdinalIgnoreCase),
        "area", "base", "br", "col", "embed", "hr", "img", "input", "link", "meta", "param", "source", "track", "wbr",
    ];

    /// <summary>The list and table elements which are around the words of a copied list item or cell.</summary>
    private static readonly HashSet<string> Containers = [with(StringComparer.Ordinal), "ul", "ol", "li", "table", "tbody", "thead", "tfoot", "tr", "td", "th"];

    /// <summary>Creates a balanced fragment for rendered document positions.</summary>
    /// <param name="source">The source markup.</param>
    /// <param name="start">The selected rendered offset.</param>
    /// <param name="length">The selected rendered length.</param>
    /// <returns>The selected markup with its inherited formatting.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string Create(string source, int start, int length) => Create(source, start, length, ControlResourceLimits.Default);

    /// <summary>Creates a balanced fragment within the limits.</summary>
    /// <param name="source">The source markup.</param>
    /// <param name="start">The selected rendered offset.</param>
    /// <param name="length">The selected rendered length.</param>
    /// <param name="limits">The limits.</param>
    /// <returns>The selected markup with its inherited formatting.</returns>
    internal static string Create(string source, int start, int length, ControlResourceLimits limits)
    {
        var projection = HtmlTextProjection.Create(source, limits);
        if (length <= 0 || start >= projection.Length)
        {
            return string.Empty;
        }

        if (start <= 0 && length >= projection.Length)
        {
            return source;
        }

        var (sourceStart, sourceLength) = projection.GetSourceRange(start, length);
        var ancestors = new List<OpenMarkupElement>();
        TrackElements(source, 0, sourceStart, ancestors);
        var result = new StringBuilder();
        foreach (var ancestor in ancestors)
        {
            _ = result.Append(ancestor.Markup);
        }

        _ = result.Append(source, sourceStart, sourceLength);
        TrackElements(source, sourceStart, sourceStart + sourceLength, ancestors);
        for (var index = ancestors.Count - 1; index >= 0; index--)
        {
            _ = result.Append("</").Append(ancestors[index].Name).Append('>');
        }

        return result.ToString();
    }

    /// <summary>
    /// Gets markup as it goes into a selection. One paragraph or heading put inside another gives up its own element, because the
    /// parser would otherwise end the outer one there and split the text.
    /// </summary>
    /// <param name="projection">The source.</param>
    /// <param name="start">The rendered selection start.</param>
    /// <param name="length">The rendered selection length.</param>
    /// <param name="fragment">The markup.</param>
    /// <returns>The markup to put there.</returns>
    internal static string MergeIntoParagraph(HtmlTextProjection projection, int start, int length, string fragment)
    {
        // The whole document is replaced outright, so nothing is around the fragment.
        if (start <= 0 && length >= projection.Length && length > 0)
        {
            return fragment;
        }

        if (FindOnlyText(HtmlDocumentNormalizer.ParseAsBody(fragment)) is not { } block)
        {
            return fragment;
        }

        var ancestors = new List<OpenMarkupElement>();
        TrackElements(projection.Source, 0, projection.GetSourceRange(start, length).Start, ancestors);
        foreach (var (name, _) in ancestors)
        {
            if (IsTextBlock(name))
            {
                return block.InnerHtml;
            }
        }

        return fragment;
    }

    /// <summary>Replaces a rendered range while balancing the retained formatting elements.</summary>
    /// <param name="source">The document markup.</param>
    /// <param name="start">The rendered start offset.</param>
    /// <param name="length">The rendered selection length.</param>
    /// <param name="replacement">The inserted markup.</param>
    /// <returns>The balanced document markup.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string Replace(string source, int start, int length, string replacement) =>
        Replace(source, start, length, replacement, ControlResourceLimits.Default);

    /// <summary>Replaces a rendered range within the limits.</summary>
    /// <param name="source">The document markup.</param>
    /// <param name="start">The rendered start offset.</param>
    /// <param name="length">The rendered selection length.</param>
    /// <param name="replacement">The inserted markup.</param>
    /// <param name="limits">The limits.</param>
    /// <returns>The balanced document markup.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string Replace(string source, int start, int length, string replacement, ControlResourceLimits limits) =>
        Replace(HtmlTextProjection.Create(source, limits), start, length, replacement);

    /// <summary>Replaces a visible range of a source that has already been read.</summary>
    /// <param name="projection">The projection of the source.</param>
    /// <param name="start">The zero-based visible start offset.</param>
    /// <param name="length">The visible character count.</param>
    /// <param name="replacement">The replacement HTML.</param>
    /// <returns>The updated HTML with balanced structural boundaries.</returns>
    internal static string Replace(HtmlTextProjection projection, int start, int length, string replacement)
    {
        var source = projection.Source;
        if (start <= 0 && length >= projection.Length && length > 0)
        {
            return replacement;
        }

        var (sourceStart, sourceLength) = projection.GetSourceRange(start, length);
        var before = new List<OpenMarkupElement>();
        TrackElements(source, 0, sourceStart, before);
        var after = new List<OpenMarkupElement>(before);
        TrackElements(source, sourceStart, sourceStart + sourceLength, after);
        var shared = CountShared(before, after);

        // Usually no tag has to be closed or opened again, and the three parts join without a buffer.
        if (shared == before.Count && shared == after.Count)
        {
            return string.Concat(source.AsSpan(0, sourceStart), replacement, source.AsSpan(sourceStart + sourceLength));
        }

        var result = new StringBuilder(source.Length + replacement.Length);
        _ = result.Append(source, 0, sourceStart).Append(replacement);
        for (var index = before.Count - 1; index >= shared; index--)
        {
            _ = result.Append("</").Append(before[index].Name).Append('>');
        }

        for (var index = shared; index < after.Count; index++)
        {
            _ = result.Append(after[index].Markup);
        }

        _ = result.Append(source, sourceStart + sourceLength, source.Length - sourceStart - sourceLength);
        return result.ToString();
    }

    /// <summary>Counts the outer elements that are open both before and after a replaced part.</summary>
    /// <param name="before">The elements open before it.</param>
    /// <param name="after">The elements open after it.</param>
    /// <returns>The number that match from the outside in.</returns>
    private static int CountShared(List<OpenMarkupElement> before, List<OpenMarkupElement> after)
    {
        var shared = 0;
        while (shared < before.Count && shared < after.Count && before[shared] == after[shared])
        {
            shared++;
        }

        return shared;
    }

    /// <summary>
    /// Gets the element that holds the words of markup which is one paragraph, heading, list item or cell, however many lists and
    /// tables are around it, as a copy of part of one is.
    /// </summary>
    /// <param name="body">The markup.</param>
    /// <returns>The innermost such element, or <see langword="null"/> when the markup is anything else.</returns>
    private static HtmlNode? FindOnlyText(HtmlNode body)
    {
        HtmlNode? found = null;
        var element = body;
        while (element.FirstChild is { IsElement: true, NextSibling: null } child && (IsTextBlock(child.LocalName) || Containers.Contains(child.LocalName)))
        {
            element = child;
            if (IsTextBlock(child.LocalName) || child.LocalName is "li" or "td" or "th")
            {
                found = child;
            }
        }

        return found;
    }

    /// <summary>Gets whether an element is a paragraph or a heading, which the parser ends when another begins.</summary>
    /// <param name="name">The element name.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    private static bool IsTextBlock(string name) =>
        name.Equals("p", StringComparison.OrdinalIgnoreCase) || (name.Length == 2 && name[0] is 'h' or 'H' && (uint)(name[1] - '1') <= '6' - '1');

    /// <summary>Tracks open elements in a source interval.</summary>
    /// <param name="source">The source markup.</param>
    /// <param name="start">The interval start.</param>
    /// <param name="end">The interval end.</param>
    /// <param name="elements">The open element stack.</param>
    private static void TrackElements(string source, int start, int end, List<OpenMarkupElement> elements)
    {
        var index = start;
        while (index < end)
        {
            if (!HtmlMarkup.IsMarkup(source, index))
            {
                index++;
                continue;
            }

            var next = HtmlMarkup.GetEnd(source, index);
            if (next > end)
            {
                break;
            }

            // Comments and hidden elements end after their first tag, and leave nothing open.
            if (next == HtmlMarkup.FindTagEnd(source, index) + 1 && source[index + 1] is not '!' and not '?')
            {
                TrackTag(source[index..next], elements);
            }

            index = next;
        }
    }

    /// <summary>Updates the open element stack for one tag.</summary>
    /// <param name="markup">The tag.</param>
    /// <param name="elements">The open element stack.</param>
    private static void TrackTag(string markup, List<OpenMarkupElement> elements)
    {
        var name = HtmlMarkup.GetName(markup).ToString();
        if (markup[1] == '/')
        {
            var match = elements.FindLastIndex(element => string.Equals(element.Name, name, StringComparison.OrdinalIgnoreCase));
            if (match >= 0)
            {
                elements.RemoveRange(match, elements.Count - match);
            }
        }
        else if (!VoidElements.Contains(name) && !markup.EndsWith("/>", StringComparison.Ordinal))
        {
            elements.Add(new(name, markup));
        }
    }
}
