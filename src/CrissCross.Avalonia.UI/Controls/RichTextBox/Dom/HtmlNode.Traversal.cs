// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Generic;
using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>
/// Finding nodes and reading their text. No walk here recurses, so no depth of nesting can use up the stack. The content of a
/// template is not part of the document, and no walk goes into it.
/// </summary>
internal sealed partial class HtmlNode
{
    /// <summary>Gets the nodes this one holds.</summary>
    internal HtmlNodeSiblings ChildNodes => new(FirstChild, ElementsOnly: false);

    /// <summary>Gets the elements this one holds.</summary>
    internal HtmlNodeSiblings Children => new(FirstChild, ElementsOnly: true);

    /// <summary>Gets or sets the text of every text node this node holds, or of the node itself when it is text or a comment.</summary>
    internal string TextContent
    {
        get
        {
            if (Kind is HtmlNodeKind.Text or HtmlNodeKind.Comment)
            {
                return Data;
            }

            return FirstChild is { Kind: HtmlNodeKind.Text, NextSibling: null } only ? only.Data : CollectText();
        }

        set
        {
            if (Kind is HtmlNodeKind.Text or HtmlNodeKind.Comment)
            {
                Data = value;
                return;
            }

            RemoveChildren();
            if (string.IsNullOrEmpty(value))
            {
                return;
            }

            Link(Document.CreateText(value), null);
        }
    }

    /// <summary>Gets the node after this one in document order.</summary>
    /// <param name="root">The node the walk stays inside.</param>
    /// <returns>The node, or <see langword="null"/> after the last.</returns>
    internal HtmlNode? NextInDocument(HtmlNode root)
    {
        if (FirstChild is { } child)
        {
            return child;
        }

        for (var node = this; node is not null && node != root; node = node.Parent)
        {
            if (node.NextSibling is { } next)
            {
                return next;
            }
        }

        return null;
    }

    /// <summary>Gets every node below this one, in document order.</summary>
    /// <returns>The nodes.</returns>
    internal List<HtmlNode> Descendants()
    {
        var nodes = new List<HtmlNode>();
        for (var node = NextInDocument(this); node is not null; node = node.NextInDocument(this))
        {
            nodes.Add(node);
        }

        return nodes;
    }

    /// <summary>Gets every element below this one, in document order.</summary>
    /// <returns>The elements.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal List<HtmlNode> FindAllElements() => FindAll(new HtmlMatch(null));

    /// <summary>Gets every element below this one that any of some descriptions fits, in document order.</summary>
    /// <param name="matches">The descriptions.</param>
    /// <returns>The elements.</returns>
    internal List<HtmlNode> FindAll(params ReadOnlySpan<HtmlMatch> matches)
    {
        var elements = new List<HtmlNode>();
        for (var node = NextInDocument(this); node is not null; node = node.NextInDocument(this))
        {
            if (IsAny(node, matches))
            {
                elements.Add(node);
            }
        }

        return elements;
    }

    /// <summary>Gets the first element below this one that any of some descriptions fits.</summary>
    /// <param name="matches">The descriptions.</param>
    /// <returns>The element, or <see langword="null"/>.</returns>
    internal HtmlNode? FindFirst(params ReadOnlySpan<HtmlMatch> matches)
    {
        for (var node = NextInDocument(this); node is not null; node = node.NextInDocument(this))
        {
            if (IsAny(node, matches))
            {
                return node;
            }
        }

        return null;
    }

    /// <summary>Gets this element, or the nearest one around it, that a description fits.</summary>
    /// <param name="match">The description.</param>
    /// <returns>The element, or <see langword="null"/>.</returns>
    internal HtmlNode? Closest(HtmlMatch match)
    {
        var node = this;
        while (node is not null && !match.Matches(node))
        {
            node = node.ParentElement;
        }

        return node;
    }

    /// <summary>Determines whether any of some descriptions fits a node.</summary>
    /// <param name="node">The node.</param>
    /// <param name="matches">The descriptions.</param>
    /// <returns><see langword="true"/> when one does.</returns>
    private static bool IsAny(HtmlNode node, scoped ReadOnlySpan<HtmlMatch> matches)
    {
        foreach (var match in matches)
        {
            if (match.Matches(node))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Joins the text of every text node below this one.</summary>
    /// <returns>The text.</returns>
    private string CollectText()
    {
        var length = 0;
        for (var node = NextInDocument(this); node is not null; node = node.NextInDocument(this))
        {
            if (node.Kind == HtmlNodeKind.Text)
            {
                length = checked(length + node.Data.Length);
            }
        }

        return string.Create(length, this, static (span, root) =>
        {
            for (var node = root.NextInDocument(root); node is not null; node = node.NextInDocument(root))
            {
                var part = node.Kind == HtmlNodeKind.Text ? node.Data : string.Empty;
                part.CopyTo(span);
                span = span[part.Length..];
            }
        });
    }
}
