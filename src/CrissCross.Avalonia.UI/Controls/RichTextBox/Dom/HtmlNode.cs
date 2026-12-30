// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Generic;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>
/// One node of a parsed document: the document, its type, an element, text, a comment or the content of a template.
/// <see cref="Kind"/> says which. A member that does not suit a kind gives nothing.
/// </summary>
internal sealed partial class HtmlNode
{
    /// <summary>How many times larger the room for text is made when more text is added than it holds.</summary>
    private const long DataGrowth = 2;

    /// <summary>The name of an element or document type.</summary>
    private readonly HtmlName? _name;

    /// <summary>The document a node belongs to, or <see langword="null"/> for the document.</summary>
    private readonly HtmlNode? _owner;

    /// <summary>The text of a text node or a comment, unless it is being added to.</summary>
    private string? _text;

    /// <summary>
    /// The text while it is added to piece by piece, of which the first <see cref="_addedLength"/> characters are used. It is made
    /// into one string when the text is first read, so that adding many pieces costs no more than adding one.
    /// </summary>
    private char[]? _added;

    /// <summary>The number of characters of text that is being added to.</summary>
    private int _addedLength;

    /// <summary>Initializes a new instance of the <see cref="HtmlNode"/> class.</summary>
    /// <param name="kind">The kind.</param>
    /// <param name="owner">The document.</param>
    /// <param name="name">The name.</param>
    /// <param name="space">The namespace.</param>
    private HtmlNode(HtmlNodeKind kind, HtmlNode? owner, HtmlName? name, HtmlNamespaceKind space)
    {
        Kind = kind;
        _owner = owner;
        _name = name;
        Namespace = space;
    }

    /// <summary>Gets what the node is.</summary>
    internal HtmlNodeKind Kind { get; }

    /// <summary>Gets a value indicating whether the node is an element.</summary>
    internal bool IsElement => Kind == HtmlNodeKind.Element;

    /// <summary>Gets a value indicating whether the node is text.</summary>
    internal bool IsText => Kind == HtmlNodeKind.Text;

    /// <summary>Gets a value indicating whether the node is a comment.</summary>
    internal bool IsComment => Kind == HtmlNodeKind.Comment;

    /// <summary>Gets the namespace of an element.</summary>
    internal HtmlNamespaceKind Namespace { get; }

    /// <summary>Gets a value indicating whether the node is an element of HTML, and not of a drawing or formula.</summary>
    internal bool IsHtmlElement => Kind == HtmlNodeKind.Element && Namespace == HtmlNamespaceKind.Html;

    /// <summary>Gets the name of an element, or an empty string.</summary>
    internal string LocalName => _name?.Text ?? string.Empty;

    /// <summary>Gets the name of an element as the DOM reports it: in capitals for HTML, and as written for anything else.</summary>
    internal string TagName => _name is { } name ? Cased(name) : string.Empty;

    /// <summary>Gets which element this is, when the parser reads it in its own way.</summary>
    internal HtmlTag Tag => _name?.Tag ?? HtmlTag.Unknown;

    /// <summary>Gets the name, which is shared when it is a common one.</summary>
    internal HtmlName? NameValue => _name;

    /// <summary>Gets the document that the node belongs to. A document belongs to none.</summary>
    internal HtmlNode? Owner => _owner;

    /// <summary>Gets the content of a template element, or <see langword="null"/> for any other node.</summary>
    internal HtmlNode? TemplateContent { get; private set; }

    /// <summary>Gets or sets the position in the source of the tag that made an element, in the units of the source, or -1 when no tag did.</summary>
    internal int SourceIndex { get; set; } = -1;

    /// <summary>Gets or sets the text of a text node or a comment.</summary>
    internal string Data
    {
        get
        {
            if (_added is not null)
            {
                _text = new(_added, 0, _addedLength);
                _added = null;
                _addedLength = 0;
            }

            return _text ?? string.Empty;
        }

        set
        {
            _text = value ?? string.Empty;
            _added = null;
            _addedLength = 0;
        }
    }

    /// <summary>Makes an empty document.</summary>
    /// <returns>The document.</returns>
    internal static HtmlNode CreateDocument() => new(HtmlNodeKind.Document, null, null, HtmlNamespaceKind.Html);

    /// <summary>Makes an empty holder of nodes that belongs to this document.</summary>
    /// <returns>The holder.</returns>
    internal HtmlNode CreateFragment() => new(HtmlNodeKind.Fragment, Document, null, HtmlNamespaceKind.Html);

    /// <summary>Makes an element of this document. It has no parent.</summary>
    /// <param name="name">The name, which is put in lower case.</param>
    /// <returns>The element.</returns>
    internal HtmlNode CreateElement(string name)
    {
        ArgumentExceptionHelper.ThrowIfNull(name);
        return CreateElement(HtmlName.GetLower(name), HtmlNamespaceKind.Html, null);
    }

    /// <summary>Makes an element of this document. It has no parent.</summary>
    /// <param name="name">The name.</param>
    /// <param name="space">The namespace.</param>
    /// <param name="attributes">The attributes, which the element keeps.</param>
    /// <returns>The element.</returns>
    internal HtmlNode CreateElement(HtmlName name, HtmlNamespaceKind space, HtmlAttribute[]? attributes)
    {
        var element = new HtmlNode(HtmlNodeKind.Element, Document, name, space) { _attributes = attributes };
        if (name.Tag == HtmlTag.Template && space == HtmlNamespaceKind.Html)
        {
            element.TemplateContent = CreateFragment();
        }

        return element;
    }

    /// <summary>Makes a text node of this document. It has no parent.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The node.</returns>
    internal HtmlNode CreateText(string text) => new(HtmlNodeKind.Text, Document, null, HtmlNamespaceKind.Html) { _text = text ?? string.Empty };

    /// <summary>Makes a text node of this document. It has no parent.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The node.</returns>
    internal HtmlNode CreateText(ReadOnlySpan<char> text) => new(HtmlNodeKind.Text, Document, null, HtmlNamespaceKind.Html) { _text = text.ToString() };

    /// <summary>Makes a comment of this document. It has no parent.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The node.</returns>
    internal HtmlNode CreateComment(ReadOnlySpan<char> text) => new(HtmlNodeKind.Comment, Document, null, HtmlNamespaceKind.Html) { _text = text.ToString() };

    /// <summary>Makes the document type of this document. It has no parent.</summary>
    /// <param name="name">The name.</param>
    /// <returns>The node.</returns>
    internal HtmlNode CreateDocumentType(HtmlName name) => new(HtmlNodeKind.DocumentType, Document, name, HtmlNamespaceKind.Html);

    /// <summary>Adds text to the end of a text node.</summary>
    /// <param name="text">The text.</param>
    internal void AppendData(ReadOnlySpan<char> text)
    {
        var held = _added is null ? _text.AsSpan() : _added.AsSpan(0, _addedLength);
        var needed = checked(held.Length + text.Length);
        if (_added is null || needed > _added.Length)
        {
            var grown = new char[(int)Math.Min(Array.MaxLength, Math.Max(needed, DataGrowth * held.Length))];
            held.CopyTo(grown);
            _added = grown;
            _text = null;
        }

        text.CopyTo(_added.AsSpan(held.Length));
        _addedLength = needed;
    }

    /// <summary>Gets a name as the DOM reports it for this element.</summary>
    /// <param name="name">The name.</param>
    /// <returns>The name in capitals for HTML.</returns>
    private string Cased(HtmlName name) => Namespace == HtmlNamespaceKind.Html ? name.Upper : name.Text;
}
