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

/// <summary>The stack of open elements, and putting nodes into the document.</summary>
internal sealed partial class HtmlTreeBuilder
{
    /// <summary>The elements that bound a search inside the current table.</summary>
    private static readonly HtmlTagSet TableScopeBounds = new(HtmlTag.Html, HtmlTag.Table, HtmlTag.Template);

    /// <summary>The lists, which also bound the search for an open list item.</summary>
    private static readonly HtmlTagSet ListScopeBounds = new(HtmlTag.Ol, HtmlTag.Ul);

    /// <summary>Which search for an element that is in scope is being made.</summary>
    private enum Scope
    {
        /// <summary>The usual search.</summary>
        Default = 0,

        /// <summary>A search that lists also bound.</summary>
        ListItem = 1,

        /// <summary>A search that buttons also bound.</summary>
        Button = 2,

        /// <summary>A search inside the current table.</summary>
        Table = 3,
    }

    /// <summary>Determines whether an element bounds a search.</summary>
    /// <param name="node">The element.</param>
    /// <param name="scope">The search.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    private static bool Bounds(HtmlNode node, Scope scope) =>
        scope == Scope.Table
            ? node.Namespace == HtmlNamespaceKind.Html && TableScopeBounds.Contains(node.Tag)
            : HtmlElementGroups.BoundsScope(node) || BoundsNarrowerSearch(node, scope);

    /// <summary>Determines whether an element bounds only a list or button search.</summary>
    /// <param name="node">The element.</param>
    /// <param name="scope">The search.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    private static bool BoundsNarrowerSearch(HtmlNode node, Scope scope)
    {
        if (node.Namespace != HtmlNamespaceKind.Html)
        {
            return false;
        }

        return scope == Scope.ListItem ? ListScopeBounds.Contains(node.Tag) : scope == Scope.Button && node.Tag == HtmlTag.Button;
    }

    /// <summary>Determines whether an element is a heading of HTML.</summary>
    /// <param name="node">The element.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    private static bool IsHtmlHeading(HtmlNode node) => node.Namespace == HtmlNamespaceKind.Html && HtmlElementGroups.IsHeading(node.Tag);

    /// <summary>Determines whether an element of HTML with a name is in scope.</summary>
    /// <param name="tag">The name.</param>
    /// <param name="scope">The search.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    private bool InScope(HtmlTag tag, Scope scope = Scope.Default)
    {
        // The root element bounds every search, so the walk always stops on an open element.
        var index = _open.Count - 1;
        while (!HtmlElementGroups.Is(_open[index], tag) && !Bounds(_open[index], scope))
        {
            index--;
        }

        return HtmlElementGroups.Is(_open[index], tag);
    }

    /// <summary>Determines whether an open element is in scope.</summary>
    /// <param name="element">The element.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    private bool InScope(HtmlNode element)
    {
        var index = _open.Count - 1;
        while (_open[index] != element && !HtmlElementGroups.BoundsScope(_open[index]))
        {
            index--;
        }

        return _open[index] == element;
    }

    /// <summary>Determines whether any heading is in scope.</summary>
    /// <returns><see langword="true"/> when one is.</returns>
    private bool HeadingInScope()
    {
        var index = _open.Count - 1;
        while (!IsHtmlHeading(_open[index]) && !HtmlElementGroups.BoundsScope(_open[index]))
        {
            index--;
        }

        return IsHtmlHeading(_open[index]);
    }

    /// <summary>Determines whether a template is open.</summary>
    /// <returns><see langword="true"/> when one is.</returns>
    private bool HasOpenTemplate() => LastIndexOfOpen(HtmlTag.Template) >= 0;

    /// <summary>Finds the innermost open element of HTML with a name.</summary>
    /// <param name="tag">The name.</param>
    /// <returns>The position, or -1.</returns>
    private int LastIndexOfOpen(HtmlTag tag)
    {
        for (var index = _open.Count - 1; index >= 0; index--)
        {
            if (HtmlElementGroups.Is(_open[index], tag))
            {
                return index;
            }
        }

        return -1;
    }

    /// <summary>Closes the innermost element.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void Pop() => _open.RemoveAt(_open.Count - 1);

    /// <summary>Closes elements up to and including the innermost one of HTML with a name.</summary>
    /// <param name="tag">The name.</param>
    private void PopUntil(HtmlTag tag)
    {
        // The root element stays open whatever is asked for.
        var index = Math.Max(1, _open.Count - 1);
        while (index > 1 && !HtmlElementGroups.Is(_open[index], tag))
        {
            index--;
        }

        _open.RemoveRange(index, _open.Count - index);
    }

    /// <summary>Closes the elements whose end tags may be left out.</summary>
    /// <param name="except">An element that stays open.</param>
    private void GenerateImpliedEndTags(HtmlTag except = HtmlTag.Unknown)
    {
        while (HtmlElementGroups.HasImpliedEnd(CurrentNode) && (except == HtmlTag.Unknown || CurrentNode.Tag != except))
        {
            Pop();
        }
    }

    /// <summary>Closes the elements whose end tags may be left out, including the parts of a table.</summary>
    private void GenerateAllImpliedEndTags()
    {
        while (HtmlElementGroups.HasImpliedEnd(CurrentNode)
            || (CurrentNode.Namespace == HtmlNamespaceKind.Html && HtmlElementGroups.IsTablePart(CurrentNode.Tag)))
        {
            Pop();
        }
    }

    /// <summary>Closes the open paragraph, when there is one in scope.</summary>
    private void CloseParagraph()
    {
        if (!InScope(HtmlTag.P, Scope.Button))
        {
            return;
        }

        GenerateImpliedEndTags(HtmlTag.P);
        PopUntil(HtmlTag.P);
    }

    /// <summary>Chooses the mode from the open elements.</summary>
    private void ResetInsertionMode()
    {
        for (var index = _open.Count - 1; index >= 0; index--)
        {
            var isLast = index == 0;
            var node = isLast && _nodes.Context is not null ? _nodes.Context : _open[index];
            if (node.Namespace == HtmlNamespaceKind.Html && ModeFor(node.Tag, isLast) is { } mode)
            {
                _state = _state with { Mode = mode };
                return;
            }

            if (isLast)
            {
                break;
            }
        }

        _state = _state with { Mode = HtmlInsertionMode.InBody };
    }

    /// <summary>Gets the mode that an open element calls for.</summary>
    /// <param name="tag">The element.</param>
    /// <param name="isLast">Whether it is the outermost element.</param>
    /// <returns>The mode, or <see langword="null"/> when the element does not decide it.</returns>
    private HtmlInsertionMode? ModeFor(HtmlTag tag, bool isLast) => tag switch
    {
        HtmlTag.Td or HtmlTag.Th when !isLast => HtmlInsertionMode.InCell,
        HtmlTag.Tr => HtmlInsertionMode.InRow,
        HtmlTag.Tbody or HtmlTag.Thead or HtmlTag.Tfoot => HtmlInsertionMode.InTableBody,
        HtmlTag.Caption => HtmlInsertionMode.InCaption,
        HtmlTag.Colgroup => HtmlInsertionMode.InColumnGroup,
        HtmlTag.Table => HtmlInsertionMode.InTable,
        HtmlTag.Template when _templateModes.Count > 0 => _templateModes[^1],
        HtmlTag.Head when !isLast => HtmlInsertionMode.InHead,
        HtmlTag.Body => HtmlInsertionMode.InBody,
        HtmlTag.Frameset => HtmlInsertionMode.InFrameset,
        HtmlTag.Html => _nodes.Head is null ? HtmlInsertionMode.BeforeHead : HtmlInsertionMode.AfterHead,
        _ => null,
    };

    /// <summary>Gets where the next node goes.</summary>
    /// <param name="target">The element it belongs in, or <see langword="null"/> for the current one.</param>
    /// <returns>The place.</returns>
    private HtmlInsertionPlace GetPlace(HtmlNode? target)
    {
        target ??= CurrentNode;
        return _state.FosterParenting && target.Namespace == HtmlNamespaceKind.Html && target.Tag is HtmlTag.Table or HtmlTag.Tbody or HtmlTag.Tfoot or HtmlTag.Thead or HtmlTag.Tr
            ? GetFosterPlace()
            : new(target.TemplateContent ?? target, null);
    }

    /// <summary>Gets the place in front of the current table.</summary>
    /// <returns>The place.</returns>
    private HtmlInsertionPlace GetFosterPlace()
    {
        var template = LastIndexOfOpen(HtmlTag.Template);
        var table = LastIndexOfOpen(HtmlTag.Table);
        if (template > table)
        {
            return new(_open[template].TemplateContent!, null);
        }

        // Nothing takes an open table out of the document, so it has a parent.
        return table < 0 ? new(_open[0], null) : new(_open[table].Parent!, _open[table]);
    }

    /// <summary>Closes elements up to and including the innermost heading. The root element stays open.</summary>
    private void PopUntilHeading()
    {
        var index = Math.Max(1, _open.Count - 1);
        while (index > 1 && !IsHtmlHeading(_open[index]))
        {
            index--;
        }

        _open.RemoveRange(index, _open.Count - index);
    }

    /// <summary>Adds text where the next node goes, joining it to text that is already there.</summary>
    /// <param name="text">The text.</param>
    private void InsertText(ReadOnlySpan<char> text)
    {
        var place = GetPlace(null);
        var previous = place.Reference is null ? place.Parent.LastChild : place.Reference.PreviousSibling;
        if (previous is { IsText: true })
        {
            previous.AppendData(text);
            return;
        }

        place.Parent.Link(_nodes.Document.CreateText(text), place.Reference);
    }

    /// <summary>Makes room on the stack. An element past the limit goes beside the innermost one, not inside it.</summary>
    private void LimitDepth()
    {
        while (_open.Count >= _maximumDepth)
        {
            if (HtmlElementGroups.Is(CurrentNode, HtmlTag.Template))
            {
                ClearFormattingToMarker();
                if (_templateModes.Count > 0)
                {
                    _templateModes.RemoveAt(_templateModes.Count - 1);
                }
            }

            Pop();
        }
    }

    /// <summary>Puts an element where the next node goes and opens it.</summary>
    /// <param name="element">The element.</param>
    private void InsertNode(HtmlNode element)
    {
        var place = GetPlace(null);
        place.Parent.Link(element, place.Reference);
        _open.Add(element);
    }

    /// <summary>Makes an element of HTML, puts it where the next node goes and opens it.</summary>
    /// <param name="name">The name.</param>
    /// <param name="attributes">The attributes.</param>
    /// <param name="sourceIndex">The position of its tag, or -1.</param>
    /// <returns>The element.</returns>
    private HtmlNode InsertElement(HtmlName name, HtmlAttribute[]? attributes, int sourceIndex)
    {
        LimitDepth();
        var element = _nodes.Document.CreateElement(name, HtmlNamespaceKind.Html, attributes);
        element.SourceIndex = sourceIndex;
        InsertNode(element);
        return element;
    }

    /// <summary>Makes the element of a tag, puts it where the next node goes and opens it.</summary>
    /// <param name="token">The tag.</param>
    /// <returns>The element.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private HtmlNode InsertElement(HtmlToken token) => InsertElement(token.Name, token.TakeAttributes(), token.SourceIndex);

    /// <summary>Puts the element of a tag that holds nothing.</summary>
    /// <param name="token">The tag.</param>
    private void InsertVoid(HtmlToken token)
    {
        _ = InsertElement(token);
        Pop();
    }

    /// <summary>Makes the root element.</summary>
    /// <param name="attributes">The attributes.</param>
    /// <param name="sourceIndex">The position of its tag, or -1.</param>
    private void InsertRoot(HtmlAttribute[]? attributes, int sourceIndex)
    {
        var root = _nodes.Document.CreateElement(HtmlName.Get("html"), HtmlNamespaceKind.Html, attributes);
        root.SourceIndex = sourceIndex;
        _nodes.Document.Link(root, null);
        _open.Add(root);
        _state = _state with { Mode = HtmlInsertionMode.BeforeHead };
    }

    /// <summary>Makes the head element.</summary>
    /// <param name="attributes">The attributes.</param>
    /// <param name="sourceIndex">The position of its tag, or -1.</param>
    private void InsertHead(HtmlAttribute[]? attributes, int sourceIndex)
    {
        // The element is made first, because making it reads the nodes that the next line copies.
        var head = InsertElement(HtmlName.Get("head"), attributes, sourceIndex);
        _nodes = _nodes with { Head = head };
        _state = _state with { Mode = HtmlInsertionMode.InHead };
    }

    /// <summary>Opens an element whose content is text.</summary>
    /// <param name="token">The tag.</param>
    /// <param name="content">How its content is read.</param>
    private void InsertTextElement(HtmlToken token, HtmlContentModel content)
    {
        _ = InsertElement(token);
        RequestedContentModel = content;
        _state = _state with { OriginalMode = _state.Mode, Mode = HtmlInsertionMode.Text };
    }
}
