// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>
/// Refuses HTML whose elements are nested too deeply, before it is parsed. The time and memory a parser needs grow with the square of
/// the depth. The depth is followed in one pass, closing the elements that HTML closes without an end tag.
/// </summary>
internal static class HtmlNesting
{
    /// <summary>The elements that never stay open.</summary>
    private static readonly string[] VoidElements =
        ["area", "base", "basefont", "bgsound", "br", "col", "embed", "hr", "img", "input", "keygen", "link", "meta", "param", "source", "track", "wbr"];

    /// <summary>The elements that stay open when an element around them is closed, because a parser opens them again.</summary>
    private static readonly string[] FormattingElements = ["a", "b", "big", "code", "em", "font", "i", "nobr", "s", "small", "strike", "strong", "tt", "u"];

    /// <summary>The elements whose start tag closes an open paragraph.</summary>
    private static readonly string[] Blocks =
    [
        "address", "article", "aside", "blockquote", "dd", "div", "dl", "dt", "figure", "footer", "form", "h1", "h2", "h3", "h4", "h5", "h6", "header", "li", "main",
        "nav", "ol", "p", "pre", "section", "table", "ul",
    ];

    /// <summary>The elements whose start tag closes an earlier one, with what it closes and what keeps it from closing anything.</summary>
    private static readonly ImpliedEnd[] ImpliedEnds =
    [
        new("li", ["li"], ["ul", "ol", "menu"]),
        new("dt", ["dt", "dd"], ["dl"]),
        new("dd", ["dt", "dd"], ["dl"]),
        new("tr", ["tr"], ["table"]),
        new("td", ["td", "th"], ["tr", "table"]),
        new("th", ["td", "th"], ["tr", "table"]),
        new("tbody", ["thead", "tbody", "tfoot"], ["table"]),
        new("thead", ["thead", "tbody", "tfoot"], ["table"]),
        new("tfoot", ["thead", "tbody", "tfoot"], ["table"]),
        new("option", ["option"], ["select", "optgroup"]),
        new("a", ["a"], ["table"]),
        new("button", ["button"], ["table"]),
    ];

    /// <summary>Refuses source that nests elements too deeply.</summary>
    /// <param name="html">The source.</param>
    /// <param name="limits">The limits.</param>
    /// <exception cref="InvalidDataException">The source nests elements more deeply than the limit, or than the thread can walk.</exception>
    internal static void Check(string html, ControlResourceLimits limits)
    {
        var open = new List<string>();
        var foreign = new HtmlForeignContent();
        var deepest = 0;
        for (var index = HtmlMarkup.FindBracket(html, 0); index < html.Length; index = HtmlMarkup.FindBracket(html, index))
        {
            if (!HtmlMarkup.IsMarkup(html, index))
            {
                index++;
                continue;
            }

            var tagEnd = HtmlMarkup.FindTagEnd(html, index);
            if (html[index + 1] is '!' or '?' || tagEnd < 0)
            {
                index = HtmlMarkup.GetEnd(html, index);
                continue;
            }

            var name = HtmlName.GetLower(HtmlMarkup.GetName(html.AsSpan(index))).Text;
            var isEnd = html[index + 1] == '/';
            var isEmpty = html[tagEnd - 1] == '/';
            Follow(open, name, isEnd, foreign.IsForeign && isEmpty);
            foreign.Follow(name, isEnd, isEmpty);
            deepest = CheckDeepest(deepest, open.Count, limits);
            index = !isEnd && name is "script" or "style" ? SkipContent(html, tagEnd, name) : tagEnd + 1;
        }
    }

    /// <summary>Opens or closes the element of one tag.</summary>
    /// <param name="open">The names of the open elements, outermost first.</param>
    /// <param name="name">The tag name in lower case.</param>
    /// <param name="isEnd">Whether it is an end tag.</param>
    /// <param name="isEmpty">Whether the tag closes itself, in a drawing or formula.</param>
    /// <exception cref="InvalidDataException">The element is nested too deeply.</exception>
    private static void Follow(List<string> open, string name, bool isEnd, bool isEmpty)
    {
        if (isEnd)
        {
            var found = open.LastIndexOf(name);
            if (found >= 0)
            {
                Close(open, found);
            }

            return;
        }

        CloseImplied(open, name);
        if (isEmpty || Array.IndexOf(VoidElements, name) >= 0)
        {
            return;
        }

        open.Add(name);
    }

    /// <summary>Refuses a new greatest depth that is over the limit.</summary>
    /// <param name="deepest">The greatest depth so far.</param>
    /// <param name="depth">The depth.</param>
    /// <param name="limits">The limits.</param>
    /// <returns>The greatest depth.</returns>
    /// <exception cref="InvalidDataException">The depth is over the limit, or more than the thread can walk.</exception>
    private static int CheckDeepest(int deepest, int depth, ControlResourceLimits limits)
    {
        if (depth <= deepest)
        {
            return deepest;
        }

        if (depth > limits.MaximumHtmlNestingDepth)
        {
            throw new InvalidDataException("The document nests elements more deeply than the editor accepts.");
        }

        if (DepthGuard.IsStep(depth))
        {
            DepthGuard.Ensure(depth);
        }

        return depth;
    }

    /// <summary>Closes the elements that a start tag ends.</summary>
    /// <param name="open">The open elements.</param>
    /// <param name="name">The tag name.</param>
    private static void CloseImplied(List<string> open, string name)
    {
        if (Array.IndexOf(Blocks, name) >= 0 && open.LastIndexOf("p") is var paragraph and >= 0)
        {
            Close(open, paragraph);
        }

        foreach (var (start, closes, within) in ImpliedEnds)
        {
            if (start == name && FindOpen(open, closes, within) is var found and >= 0)
            {
                Close(open, found);
            }
        }
    }

    /// <summary>Finds the innermost open element that a start tag ends.</summary>
    /// <param name="open">The open elements.</param>
    /// <param name="closes">The elements the tag ends.</param>
    /// <param name="within">The elements it cannot reach past.</param>
    /// <returns>The position, or -1.</returns>
    private static int FindOpen(List<string> open, string[] closes, string[] within)
    {
        var index = open.Count - 1;
        while (index >= 0 && Array.IndexOf(closes, open[index]) < 0)
        {
            index = Array.IndexOf(within, open[index]) < 0 ? index - 1 : -1;
        }

        return index;
    }

    /// <summary>Closes an element, and those inside it that a parser does not open again.</summary>
    /// <param name="open">The open elements.</param>
    /// <param name="found">The position of the element.</param>
    private static void Close(List<string> open, int found)
    {
        var isFormatting = Array.IndexOf(FormattingElements, open[found]) >= 0;
        for (var index = open.Count - 1; index > found && !isFormatting; index--)
        {
            if (Array.IndexOf(FormattingElements, open[index]) < 0)
            {
                open.RemoveAt(index);
            }
        }

        open.RemoveAt(found);
    }

    /// <summary>Skips the content of a script or style.</summary>
    /// <param name="html">The source.</param>
    /// <param name="tagEnd">The position of the end of the start tag.</param>
    /// <param name="name">The element name.</param>
    /// <returns>The position of its end tag, or the end of the source.</returns>
    private static int SkipContent(string html, int tagEnd, string name)
    {
        var closing = html.IndexOf($"</{name}", tagEnd, StringComparison.OrdinalIgnoreCase);
        return closing < 0 ? html.Length : closing;
    }
}
