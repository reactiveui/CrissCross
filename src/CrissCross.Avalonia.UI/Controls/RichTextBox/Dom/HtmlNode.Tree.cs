// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Where a node is in its document, and moving it. Each node links to its neighbours, so no move copies a list.</summary>
internal sealed partial class HtmlNode
{
    /// <summary>Gets the node that holds this one.</summary>
    internal HtmlNode? Parent { get; private set; }

    /// <summary>Gets the element that holds this one.</summary>
    internal HtmlNode? ParentElement => Parent is { Kind: HtmlNodeKind.Element } parent ? parent : null;

    /// <summary>Gets the first node this one holds.</summary>
    internal HtmlNode? FirstChild { get; private set; }

    /// <summary>Gets the last node this one holds.</summary>
    internal HtmlNode? LastChild { get; private set; }

    /// <summary>Gets the node before this one in the same parent.</summary>
    internal HtmlNode? PreviousSibling { get; private set; }

    /// <summary>Gets the node after this one in the same parent.</summary>
    internal HtmlNode? NextSibling { get; private set; }

    /// <summary>Gets the first element this one holds.</summary>
    internal HtmlNode? FirstElementChild => FirstElementFrom(FirstChild);

    /// <summary>Gets the element after this one in the same parent.</summary>
    internal HtmlNode? NextElementSibling => FirstElementFrom(NextSibling);

    /// <summary>Gets the document a node belongs to, or the document itself.</summary>
    internal HtmlNode Document => _owner ?? this;

    /// <summary>Gets the root element of the document.</summary>
    internal HtmlNode? DocumentElement => Document.FirstElementChild;

    /// <summary>Gets the head of the document.</summary>
    internal HtmlNode? Head => DocumentElement?.FindChild(HtmlTag.Head);

    /// <summary>Gets the body of the document, or the frameset that stands in for it.</summary>
    internal HtmlNode? Body => DocumentElement is { } root ? root.FindChild(HtmlTag.Body) ?? root.FindChild(HtmlTag.Frameset) : null;

    /// <summary>Takes the node out of its parent. A node without a parent stays as it is.</summary>
    internal void Remove()
    {
        if (Parent is not { } parent)
        {
            return;
        }

        if (PreviousSibling is { } previous)
        {
            previous.NextSibling = NextSibling;
        }
        else
        {
            parent.FirstChild = NextSibling;
        }

        if (NextSibling is { } next)
        {
            next.PreviousSibling = PreviousSibling;
        }
        else
        {
            parent.LastChild = PreviousSibling;
        }

        Parent = null;
        PreviousSibling = null;
        NextSibling = null;
    }

    /// <summary>Puts a node at the end of this one. It leaves the parent it had.</summary>
    /// <param name="child">The node. Of the content of a template, every node it holds is moved.</param>
    /// <returns>The node.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal HtmlNode AppendChild(HtmlNode child) => InsertBefore(child, null);

    /// <summary>Puts a node in front of one that this node holds. It leaves the parent it had.</summary>
    /// <param name="child">The node. Of the content of a template, every node it holds is moved.</param>
    /// <param name="reference">The node it goes in front of, or <see langword="null"/> to put it at the end.</param>
    /// <returns>The node.</returns>
    /// <exception cref="InvalidOperationException">The node holds this one, or the reference is not a child of this node.</exception>
    internal HtmlNode InsertBefore(HtmlNode child, HtmlNode? reference)
    {
        ArgumentExceptionHelper.ThrowIfNull(child);
        if (reference is not null && reference.Parent != this)
        {
            throw new InvalidOperationException("The node to insert before is not a child of this node.");
        }

        for (var node = this; node is not null; node = node.Parent)
        {
            if (node == child)
            {
                throw new InvalidOperationException("A node cannot be put inside itself.");
            }
        }

        if (child.Kind == HtmlNodeKind.Fragment)
        {
            while (child.FirstChild is { } moved)
            {
                Link(moved, reference);
            }

            return child;
        }

        Link(child, reference == child ? child.NextSibling : reference);
        return child;
    }

    /// <summary>Puts a node where one that this node holds is, and takes that one out.</summary>
    /// <param name="child">The new node.</param>
    /// <param name="old">The node it replaces.</param>
    /// <returns>The node that was replaced.</returns>
    internal HtmlNode ReplaceChild(HtmlNode child, HtmlNode old)
    {
        ArgumentExceptionHelper.ThrowIfNull(old);
        if (child == old)
        {
            return old;
        }

        _ = InsertBefore(child, old);
        old.Remove();
        return old;
    }

    /// <summary>Puts the nodes this one holds where it is, and takes this one out.</summary>
    internal void Unwrap()
    {
        if (Parent is not { } parent)
        {
            return;
        }

        while (FirstChild is { } child)
        {
            parent.Link(child, this);
        }

        Remove();
    }

    /// <summary>Takes out every node this one holds.</summary>
    internal void RemoveChildren()
    {
        while (FirstChild is { } child)
        {
            child.Remove();
        }
    }

    /// <summary>Makes a copy of the node that has no parent.</summary>
    /// <param name="deep">Whether to copy the nodes it holds, and the content of a template.</param>
    /// <returns>The copy.</returns>
    internal HtmlNode Clone(bool deep)
    {
        var copy = CloneSingle();
        if (!deep)
        {
            return copy;
        }

        // The nodes left to copy are kept in a list, so that no depth of nesting can use up the stack.
        var pending = new Stack<NodePair>();
        pending.Push(new(this, copy));
        while (pending.TryPop(out var pair))
        {
            if (pair.Source.TemplateContent is { } content)
            {
                pending.Push(new(content, pair.Copy.TemplateContent!));
            }

            for (var child = pair.Source.FirstChild; child is not null; child = child.NextSibling)
            {
                var childCopy = child.CloneSingle();
                pair.Copy.Link(childCopy, null);
                pending.Push(new(child, childCopy));
            }
        }

        return copy;
    }

    /// <summary>Puts a node in front of a child of this one, without looking for a loop. The parser makes none.</summary>
    /// <param name="child">The node.</param>
    /// <param name="reference">The child it goes in front of, or <see langword="null"/> for the end.</param>
    internal void Link(HtmlNode child, HtmlNode? reference)
    {
        child.Remove();
        child.Parent = this;
        child.NextSibling = reference;
        var previous = reference is null ? LastChild : reference.PreviousSibling;
        child.PreviousSibling = previous;
        if (previous is null)
        {
            FirstChild = child;
        }
        else
        {
            previous.NextSibling = child;
        }

        if (reference is null)
        {
            LastChild = child;
        }
        else
        {
            reference.PreviousSibling = child;
        }
    }

    /// <summary>Gets the first element from a node on.</summary>
    /// <param name="node">The first node to look at.</param>
    /// <returns>The element, or <see langword="null"/>.</returns>
    private static HtmlNode? FirstElementFrom(HtmlNode? node)
    {
        while (node is not null && node.Kind != HtmlNodeKind.Element)
        {
            node = node.NextSibling;
        }

        return node;
    }

    /// <summary>Gets the first child element of HTML with a name.</summary>
    /// <param name="tag">The name.</param>
    /// <returns>The element, or <see langword="null"/>.</returns>
    private HtmlNode? FindChild(HtmlTag tag)
    {
        for (var child = FirstChild; child is not null; child = child.NextSibling)
        {
            if (child.Tag == tag && child.IsHtmlElement)
            {
                return child;
            }
        }

        return null;
    }

    /// <summary>Copies the node alone.</summary>
    /// <returns>The copy.</returns>
    private HtmlNode CloneSingle()
    {
        var copy = Kind switch
        {
            HtmlNodeKind.Element => Document.CreateElement(_name!, Namespace, CopyAttributes()),
            HtmlNodeKind.Text => Document.CreateText(Data),
            HtmlNodeKind.Comment => Document.CreateComment(Data),
            HtmlNodeKind.DocumentType => Document.CreateDocumentType(_name!),
            HtmlNodeKind.Fragment => Document.CreateFragment(),
            _ => CreateDocument(),
        };
        return copy;
    }

    /// <summary>A node and the copy that is being made of it.</summary>
    /// <param name="Source">The node.</param>
    /// <param name="Copy">The copy.</param>
    private readonly record struct NodePair(HtmlNode Source, HtmlNode Copy);
}
