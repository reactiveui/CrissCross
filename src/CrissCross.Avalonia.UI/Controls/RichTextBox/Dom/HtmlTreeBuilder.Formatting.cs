// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Generic;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>The formatting elements that stay in effect across other elements, and the handling of misnested ones.</summary>
internal sealed partial class HtmlTreeBuilder
{
    /// <summary>The most times one end tag moves a block out of a formatting element.</summary>
    private const int OuterSteps = 8;

    /// <summary>The number of inner elements after which the rest stop being reopened.</summary>
    private const int InnerSteps = 3;

    /// <summary>The most elements with one name and the same attributes that are reopened.</summary>
    private const int MostAlike = 3;

    /// <summary>The formatting elements in effect. <see langword="null"/> marks the start of a cell, caption, template or object.</summary>
    private readonly List<HtmlNode?> _formatting = [];

    /// <summary>Determines whether two elements have the same name and attributes.</summary>
    /// <param name="first">The first.</param>
    /// <param name="second">The second.</param>
    /// <returns><see langword="true"/> when they have.</returns>
    private static bool IsAlike(HtmlNode first, HtmlNode second)
    {
        if (first.Tag != second.Tag || first.Attributes.Count != second.Attributes.Count)
        {
            return false;
        }

        var attributes = first.Attributes;
        for (var index = 0; index < attributes.Count; index++)
        {
            var attribute = attributes[index];
            if (second.GetAttribute(attribute.Name) != attribute.Value)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Adds an element to the formatting elements in effect.</summary>
    /// <param name="element">The element.</param>
    private void PushFormatting(HtmlNode element)
    {
        var alike = 0;
        var earliest = -1;
        for (var index = _formatting.Count - 1; index >= 0 && _formatting[index] is { } other; index--)
        {
            if (!IsAlike(element, other))
            {
                continue;
            }

            alike++;
            earliest = index;
        }

        if (alike >= MostAlike)
        {
            _formatting.RemoveAt(earliest);
        }

        if (_formatting.Count >= _maximumDepth)
        {
            _formatting.RemoveAt(0);
        }

        _formatting.Add(element);
    }

    /// <summary>Removes the formatting elements after the last marker, and the marker.</summary>
    private void ClearFormattingToMarker()
    {
        // Without a marker, which the depth limit can lead to, everything goes.
        var marker = Math.Max(0, _formatting.LastIndexOf(null));
        _formatting.RemoveRange(marker, _formatting.Count - marker);
    }

    /// <summary>Opens again the formatting elements that were closed without their end tags.</summary>
    private void ReconstructFormatting()
    {
        var index = _formatting.Count - 1;
        if (index < 0 || _formatting[index] is not { } last || _open.Contains(last))
        {
            return;
        }

        while (index > 0 && _formatting[index - 1] is { } earlier && !_open.Contains(earlier))
        {
            index--;
        }

        for (; index < _formatting.Count; index++)
        {
            var entry = _formatting[index]!;
            _formatting[index] = InsertElement(entry.NameValue!, entry.CopyAttributes(), -1);
        }
    }

    /// <summary>Finds the last formatting element with a name after the last marker.</summary>
    /// <param name="tag">The name.</param>
    /// <returns>The element, or <see langword="null"/>.</returns>
    private HtmlNode? FindFormatting(HtmlTag tag)
    {
        for (var index = _formatting.Count - 1; index >= 0 && _formatting[index] is { } entry; index--)
        {
            if (entry.Tag == tag)
            {
                return entry;
            }
        }

        return null;
    }

    /// <summary>Handles the end tag of a formatting element, which may not be the innermost one. The standard calls this the adoption agency.</summary>
    /// <param name="token">The tag.</param>
    private void CloseFormatting(HtmlToken token)
    {
        var tag = token.Tag;
        if (HtmlElementGroups.Is(CurrentNode, tag) && !_formatting.Contains(CurrentNode))
        {
            Pop();
            return;
        }

        for (var step = 0; step < OuterSteps; step++)
        {
            if (FindFormatting(tag) is not { } formatting)
            {
                CloseAnyOther(token);
                return;
            }

            var opened = _open.LastIndexOf(formatting);
            if (opened < 0)
            {
                _ = _formatting.Remove(formatting);
                return;
            }

            if (!InScope(formatting))
            {
                return;
            }

            var block = FindFurthestBlock(opened);
            if (block < 0)
            {
                _open.RemoveRange(opened, _open.Count - opened);
                _ = _formatting.Remove(formatting);
                return;
            }

            MoveBlockOut(formatting, opened, block);
        }
    }

    /// <summary>Finds the outermost special element inside a formatting element.</summary>
    /// <param name="opened">The position of the formatting element.</param>
    /// <returns>The position, or -1.</returns>
    private int FindFurthestBlock(int opened)
    {
        for (var index = opened + 1; index < _open.Count; index++)
        {
            if (HtmlElementGroups.IsSpecial(_open[index]))
            {
                return index;
            }
        }

        return -1;
    }

    /// <summary>Moves a block out of a formatting element, and puts a copy of the formatting element inside the block.</summary>
    /// <param name="formatting">The formatting element.</param>
    /// <param name="opened">Its position on the stack.</param>
    /// <param name="block">The position of the block on the stack.</param>
    private void MoveBlockOut(HtmlNode formatting, int opened, int block)
    {
        var furthest = _open[block];
        var ancestor = _open[opened - 1];
        var bookmark = _formatting.IndexOf(formatting);
        var last = furthest;
        var index = block;
        for (var step = 1; _open[index - 1] != formatting; step++)
        {
            index--;
            var node = _open[index];

            var entry = _formatting.IndexOf(node);
            if (step > InnerSteps && entry >= 0)
            {
                _formatting.RemoveAt(entry);
                bookmark -= entry < bookmark ? 1 : 0;
                entry = -1;
            }

            if (entry < 0)
            {
                _open.RemoveAt(index);
                continue;
            }

            var copy = _nodes.Document.CreateElement(node.NameValue!, HtmlNamespaceKind.Html, node.CopyAttributes());
            _formatting[entry] = copy;
            _open[index] = copy;
            if (last == furthest)
            {
                bookmark = entry + 1;
            }

            copy.Link(last, null);
            last = copy;
        }

        var place = GetPlace(ancestor);
        place.Parent.Link(last, place.Reference);

        var replacement = _nodes.Document.CreateElement(formatting.NameValue!, HtmlNamespaceKind.Html, formatting.CopyAttributes());
        while (furthest.FirstChild is { } child)
        {
            replacement.Link(child, null);
        }

        furthest.Link(replacement, null);

        var old = _formatting.IndexOf(formatting);
        _formatting.RemoveAt(old);
        _formatting.Insert(Math.Min(_formatting.Count, bookmark - (old < bookmark ? 1 : 0)), replacement);
        _ = _open.Remove(formatting);
        _open.Insert(_open.IndexOf(furthest) + 1, replacement);
    }
}
