// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Removes character formatting from part of a document. Links, bookmarks, tracked changes and tables stay.</summary>
internal static class HtmlFormattingRemover
{
    /// <summary>The comment before each selected piece of text. A comment may stand anywhere, also between table rows.</summary>
    private const string Opening = "clear";

    /// <summary>The comment after each selected piece of text.</summary>
    private const string Closing = "/clear";

    /// <summary>The elements that only change how text looks.</summary>
    private static readonly HashSet<string> FormattingElements = [with(StringComparer.Ordinal), "b", "strong", "i", "em", "u", "s", "strike", "sub", "sup"];

    /// <summary>The attributes that only change how text looks.</summary>
    private static readonly HashSet<string> FormattingAttributes = [with(StringComparer.Ordinal), "style", "color", "face", "size"];

    /// <summary>The elements that must stay directly inside their parent.</summary>
    private static readonly HashSet<string> TableParts = [with(StringComparer.Ordinal), "tbody", "thead", "tfoot", "tr", "td", "th", "caption", "li"];

    /// <summary>The elements that hold other elements but no text of their own.</summary>
    private static readonly HashSet<string> TextlessElements = [with(StringComparer.Ordinal), "table", "tbody", "thead", "tfoot", "tr", "ul", "ol"];

    /// <summary>Removes the formatting of a range.</summary>
    /// <param name="source">The document.</param>
    /// <param name="start">The first rendered position.</param>
    /// <param name="length">The number of rendered positions.</param>
    /// <param name="limits">The limits.</param>
    /// <returns>The document without that formatting.</returns>
    internal static string Remove(string source, int start, int length, ControlResourceLimits limits)
    {
        if (length <= 0 || source.Length == 0)
        {
            return source;
        }

        var marked = HtmlFormattingHelper.WrapMarkup(source, start, length, $"<!--{Opening}-->", $"<!--{Closing}-->", limits);

        // A comment at the start of the document is kept inside the body.
        var body = HtmlDocumentParser.ParseBodyContent(marked).Body!;
        var selected = TakeSelected(body);
        var parents = new HashSet<HtmlNode>();
        foreach (var node in selected)
        {
            var parent = node.Parent;
            while (parent is not null && parents.Add(parent))
            {
                parent = parent.Parent;
            }
        }

        foreach (var node in selected)
        {
            while (FindFormatting(node) is { } formatting)
            {
                MoveToOthers(formatting, formatting, selected, parents);
                formatting.Unwrap();
            }
        }

        return body.InnerHtml;
    }

    /// <summary>Collects the selected nodes, and removes the comments that mark them.</summary>
    /// <param name="body">The document.</param>
    /// <returns>The nodes.</returns>
    private static HashSet<HtmlNode> TakeSelected(HtmlNode body)
    {
        var selected = new HashSet<HtmlNode>();
        var comments = body.Descendants();
        _ = comments.RemoveAll(static node => !node.IsComment);
        foreach (var comment in comments)
        {
            if (comment.Data == Opening)
            {
                _ = selected.Add(comment.NextSibling!);
            }
        }

        foreach (var comment in comments)
        {
            if (comment.Data is Opening or Closing)
            {
                comment.Remove();
            }
        }

        return selected;
    }

    /// <summary>Finds the nearest element that formats a node.</summary>
    /// <param name="node">The node.</param>
    /// <returns>The element, or <see langword="null"/> when nothing formats it.</returns>
    private static HtmlNode? FindFormatting(HtmlNode node)
    {
        var parent = node.ParentElement;
        while (parent is not null && !IsFormatting(parent))
        {
            parent = parent.ParentElement;
        }

        return parent;
    }

    /// <summary>Determines whether an element does nothing but change how text looks.</summary>
    /// <param name="element">The element.</param>
    /// <returns><see langword="true"/> when it can be removed without losing anything else.</returns>
    private static bool IsFormatting(HtmlNode element)
    {
        if (FormattingElements.Contains(element.LocalName))
        {
            return true;
        }

        if (element.LocalName is not ("span" or "font"))
        {
            return false;
        }

        var attributes = element.Attributes;
        for (var index = 0; index < attributes.Count; index++)
        {
            var attribute = attributes[index];
            if (!FormattingAttributes.Contains(attribute.Name) || attribute.Value.Contains("text-align", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Gives the formatting of an element to everything inside it that is not selected.</summary>
    /// <param name="formatting">The element with the formatting.</param>
    /// <param name="parent">The element whose children to look at.</param>
    /// <param name="selected">The selected nodes.</param>
    /// <param name="parents">Every element around a selected node.</param>
    private static void MoveToOthers(HtmlNode formatting, HtmlNode parent, HashSet<HtmlNode> selected, HashSet<HtmlNode> parents)
    {
        HtmlNode? wrapper = null;
        HtmlNode[] children = [.. parent.ChildNodes];
        foreach (var child in children)
        {
            if (child is { IsElement: true } element && (parents.Contains(child) || TableParts.Contains(element.LocalName)))
            {
                wrapper = null;
                MoveToOthers(formatting, element, selected, parents);
            }
            else if (selected.Contains(child) || TextlessElements.Contains(parent.LocalName))
            {
                wrapper = null;
            }
            else
            {
                if (wrapper is null)
                {
                    wrapper = formatting.Clone(false);
                    _ = parent.InsertBefore(wrapper, child);
                }

                _ = wrapper.AppendChild(child);
            }
        }
    }
}
