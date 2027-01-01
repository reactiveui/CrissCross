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
/// Builds a document from tokens by the tree construction rules of the HTML standard, with scripting off. Nothing recurses over the
/// tree, and no more than a set number of elements are open at once, so deeply nested input costs time and memory in proportion to its
/// size.
/// </summary>
internal sealed partial class HtmlTreeBuilder
{
    /// <summary>The fewest elements that can be open: the root, the body and one inside it.</summary>
    private const int FewestOpen = 3;

    /// <summary>The elements of a table that text is collected in.</summary>
    private static readonly HtmlTagSet TextCollectingElements = new(HtmlTag.Table, HtmlTag.Tbody, HtmlTag.Template, HtmlTag.Tfoot, HtmlTag.Thead, HtmlTag.Tr);

    /// <summary>The open elements, the root first.</summary>
    private readonly List<HtmlNode> _open = [];

    /// <summary>The insertion modes of the open templates.</summary>
    private readonly List<HtmlInsertionMode> _templateModes = [];

    /// <summary>Text that is directly in a table, until it is known whether any of it is more than white space.</summary>
    private readonly HtmlBuffer _tableText = new();

    /// <summary>The most elements that may be open.</summary>
    private readonly int _maximumDepth;

    /// <summary>
    /// The modes and flags, which change with most tags. They are apart from <see cref="_nodes"/> so that changing one copies a few
    /// numbers and no references, which is what kept a small document as fast to read as before.
    /// </summary>
    private HtmlTreeBuilderState _state = new() { FramesetAllowed = true };

    /// <summary>The nodes the builder keeps hold of, which change a few times in a document.</summary>
    private HtmlTreeBuilderNodes _nodes = new() { Document = HtmlNode.CreateDocument() };

    /// <summary>Initializes a new instance of the <see cref="HtmlTreeBuilder"/> class.</summary>
    /// <param name="maximumDepth">The most elements that may be open.</param>
    internal HtmlTreeBuilder(int maximumDepth) => _maximumDepth = Math.Max(FewestOpen, maximumDepth);

    /// <summary>Gets or sets how the tokenizer is to read what follows, when the last token changed it.</summary>
    internal HtmlContentModel? RequestedContentModel { get; set; }

    /// <summary>Gets a value indicating whether the content here is part of a drawing or formula.</summary>
    internal bool IsForeign => _open.Count > 0 && AdjustedCurrentNode.Namespace != HtmlNamespaceKind.Html;

    /// <summary>Gets the document that was built.</summary>
    internal HtmlNode Document => _nodes.Document;

    /// <summary>Gets the innermost open element.</summary>
    private HtmlNode CurrentNode => _open[^1];

    /// <summary>Gets the element whose rules apply, which for the root of a fragment is the element the fragment is read in.</summary>
    private HtmlNode AdjustedCurrentNode => _nodes.Context is not null && _open.Count == 1 ? _nodes.Context : CurrentNode;

    /// <summary>Prepares to read the content of an element.</summary>
    /// <param name="context">The element.</param>
    /// <returns>The element of the fragment that will hold what is read.</returns>
    internal HtmlNode StartFragment(HtmlNode context)
    {
        _state = _state with { IsQuirks = !HasStandardType(context.Document) };
        _nodes = _nodes with { Context = context, Document = context.Document.CreateFragment() };
        var root = _nodes.Document.CreateElement(HtmlName.Get("html"), HtmlNamespaceKind.Html, null);
        _nodes.Document.Link(root, null);
        _open.Add(root);
        if (HtmlElementGroups.Is(context, HtmlTag.Template))
        {
            _templateModes.Add(HtmlInsertionMode.InTemplate);
        }

        ResetInsertionMode();
        for (var node = context; node is not null; node = node.ParentElement)
        {
            if (!HtmlElementGroups.Is(node, HtmlTag.Form))
            {
                continue;
            }

            _nodes = _nodes with { Form = node };
            break;
        }

        return root;
    }

    /// <summary>Handles a tag, comment, document type or the end of the source.</summary>
    /// <param name="token">The token.</param>
    internal void Process(HtmlToken token)
    {
        _state = _state with { SkipLineFeed = false };
        if (_state.Mode == HtmlInsertionMode.InTableText)
        {
            FlushTableText();
        }

        if (token.Kind == HtmlTokenKind.Comment)
        {
            ProcessComment(token);
            return;
        }

        while (!(UsesForeignRules(token) ? ProcessForeign(token) : ProcessByMode(token, _state.Mode)))
        {
            // The token is handled again in the mode the last rule moved to.
        }
    }

    /// <summary>Handles a run of text.</summary>
    /// <param name="text">The text.</param>
    internal void ProcessCharacters(ReadOnlySpan<char> text)
    {
        if (_state.SkipLineFeed)
        {
            _state = _state with { SkipLineFeed = false };
            if (text is ['\n', ..])
            {
                text = text[1..];
            }
        }

        while (!text.IsEmpty)
        {
            var used = TakesForeignText() ? ForeignCharacters(text) : CharactersByMode(text);
            text = text[used..];
        }
    }

    /// <summary>Determines whether a document has a document type that puts it in standards mode.</summary>
    /// <param name="document">The document.</param>
    /// <returns><see langword="true"/> when it has.</returns>
    private static bool HasStandardType(HtmlNode document)
    {
        for (var node = document.FirstChild; node is not null; node = node.NextSibling)
        {
            if (node.Kind == HtmlNodeKind.DocumentType)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Gets the number of white space characters at the start of some text.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The number.</returns>
    private static int CountSpaces(ReadOnlySpan<char> text)
    {
        var index = text.IndexOfAnyExcept(HtmlAscii.Spaces);
        return index < 0 ? text.Length : index;
    }

    /// <summary>Determines whether text here is read by the rules of foreign content.</summary>
    /// <returns><see langword="true"/> when it is.</returns>
    private bool TakesForeignText() =>
        IsForeign && !HtmlElementGroups.IsTextIntegrationPoint(AdjustedCurrentNode) && !HtmlElementGroups.IsHtmlIntegrationPoint(AdjustedCurrentNode);

    /// <summary>Determines whether a tag in a drawing or formula is read by the rules of foreign content.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    private bool UsesForeignRules(HtmlToken token) => token.Kind switch
    {
        HtmlTokenKind.StartTag => IsForeign && IsForeignStartTag(token.Tag),
        HtmlTokenKind.EndTag => IsForeign,
        _ => false,
    };

    /// <summary>Determines whether a start tag inside a drawing or formula is read by the rules of foreign content.</summary>
    /// <param name="tag">The tag.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    private bool IsForeignStartTag(HtmlTag tag)
    {
        var node = AdjustedCurrentNode;
        return HtmlElementGroups.IsTextIntegrationPoint(node)
            ? tag is HtmlTag.Mglyph or HtmlTag.Malignmark
            : !(node is { Namespace: HtmlNamespaceKind.MathMl, Tag: HtmlTag.AnnotationXml } && tag == HtmlTag.Svg) && !HtmlElementGroups.IsHtmlIntegrationPoint(node);
    }

    /// <summary>Puts a comment where the mode puts it.</summary>
    /// <param name="token">The token.</param>
    private void ProcessComment(HtmlToken token)
    {
        var comment = _nodes.Document.CreateComment(token.Data.Span);

        // In a drawing or formula a comment goes where the next node goes, whatever the mode.
        switch (_open.Count > 0 && IsForeign ? HtmlInsertionMode.InBody : _state.Mode)
        {
            case HtmlInsertionMode.Initial or HtmlInsertionMode.BeforeHtml or HtmlInsertionMode.AfterAfterBody or HtmlInsertionMode.AfterAfterFrameset:
            {
                _nodes.Document.Link(comment, null);
                break;
            }

            case HtmlInsertionMode.AfterBody:
            {
                _open[0].Link(comment, null);
                break;
            }

            default:
            {
                var place = GetPlace(null);
                place.Parent.Link(comment, place.Reference);
                break;
            }
        }
    }

    /// <summary>Handles a token by the rules of a mode.</summary>
    /// <param name="token">The token.</param>
    /// <param name="mode">The mode.</param>
    /// <returns><see langword="false"/> when the token is to be handled again.</returns>
    private bool ProcessByMode(HtmlToken token, HtmlInsertionMode mode) => mode switch
    {
        HtmlInsertionMode.Initial => Initial(token),
        HtmlInsertionMode.BeforeHtml => BeforeHtml(token),
        HtmlInsertionMode.BeforeHead => BeforeHead(token),
        HtmlInsertionMode.InHead => InHead(token),
        HtmlInsertionMode.InHeadNoScript => InHeadNoScript(token),
        HtmlInsertionMode.AfterHead => AfterHead(token),
        HtmlInsertionMode.Text => InText(token),
        HtmlInsertionMode.InTable => InTable(token),
        HtmlInsertionMode.InCaption => InCaption(token),
        HtmlInsertionMode.InColumnGroup => InColumnGroup(token),
        HtmlInsertionMode.InTableBody => InTableBody(token),
        HtmlInsertionMode.InRow => InRow(token),
        HtmlInsertionMode.InCell => InCell(token),
        HtmlInsertionMode.InTemplate => InTemplate(token),
        HtmlInsertionMode.AfterBody => AfterBody(token),
        HtmlInsertionMode.InFrameset => InFrameset(token),
        HtmlInsertionMode.AfterFrameset => AfterFrameset(token),
        HtmlInsertionMode.AfterAfterBody => AfterAfterBody(token),
        HtmlInsertionMode.AfterAfterFrameset => AfterAfterFrameset(token),
        _ => InBody(token),
    };

    /// <summary>Handles the start of some text by the rules of the mode.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The number of characters handled. Zero means that the mode changed and the text is handled again.</returns>
    private int CharactersByMode(ReadOnlySpan<char> text) => _state.Mode switch
    {
        HtmlInsertionMode.Initial or HtmlInsertionMode.BeforeHtml or HtmlInsertionMode.BeforeHead => StartCharacters(text),
        HtmlInsertionMode.InHead or HtmlInsertionMode.InHeadNoScript or HtmlInsertionMode.AfterHead or HtmlInsertionMode.InColumnGroup =>
            HeadCharacters(text, CountSpaces(text)),
        HtmlInsertionMode.Text => RawCharacters(text),
        _ => ContentCharacters(text),
    };

    /// <summary>Handles the start of some text in the body, a table, a frameset or after them.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The number of characters handled. Zero means that the mode changed and the text is handled again.</returns>
    private int ContentCharacters(ReadOnlySpan<char> text) => _state.Mode switch
    {
        HtmlInsertionMode.InTable or HtmlInsertionMode.InTableBody or HtmlInsertionMode.InRow => TableCharacters(text),
        HtmlInsertionMode.InTableText => CollectTableText(text),
        HtmlInsertionMode.InFrameset or HtmlInsertionMode.AfterFrameset or HtmlInsertionMode.AfterAfterFrameset => FramesetCharacters(text, CountSpaces(text)),
        HtmlInsertionMode.AfterBody or HtmlInsertionMode.AfterAfterBody => TrailingCharacters(text),
        _ => BodyCharacters(text),
    };

    /// <summary>Handles text before the head, where white space is dropped.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The number of characters handled.</returns>
    private int StartCharacters(ReadOnlySpan<char> text)
    {
        var spaces = CountSpaces(text);
        if (spaces > 0)
        {
            return spaces;
        }

        LeaveStartMode();
        return 0;
    }

    /// <summary>Handles the text of an element that holds nothing but text.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The number of characters handled.</returns>
    private int RawCharacters(ReadOnlySpan<char> text)
    {
        InsertText(text);
        return text.Length;
    }

    /// <summary>Handles text in a table, its body or a row.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The number of characters handled.</returns>
    private int TableCharacters(ReadOnlySpan<char> text)
    {
        if (CurrentNode.Namespace == HtmlNamespaceKind.Html && TextCollectingElements.Contains(CurrentNode.Tag))
        {
            _state = _state with { OriginalMode = _state.Mode, Mode = HtmlInsertionMode.InTableText };
            return 0;
        }

        _state = _state with { FosterParenting = true };
        var used = BodyCharacters(text);
        _state = _state with { FosterParenting = false };
        return used;
    }

    /// <summary>Handles text after the body.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The number of characters handled.</returns>
    private int TrailingCharacters(ReadOnlySpan<char> text)
    {
        var spaces = CountSpaces(text);
        if (spaces > 0)
        {
            return BodyCharacters(text[..spaces]);
        }

        _state = _state with { Mode = HtmlInsertionMode.InBody };
        return 0;
    }

    /// <summary>Makes the element that text before the head calls for.</summary>
    private void LeaveStartMode()
    {
        switch (_state.Mode)
        {
            case HtmlInsertionMode.Initial:
            {
                _state = _state with { IsQuirks = true, Mode = HtmlInsertionMode.BeforeHtml };
                break;
            }

            case HtmlInsertionMode.BeforeHtml:
            {
                InsertRoot(null, -1);
                break;
            }

            default:
            {
                InsertHead(null, -1);
                break;
            }
        }
    }

    /// <summary>Handles text in or around the head, or in a column group.</summary>
    /// <param name="text">The text.</param>
    /// <param name="spaces">The number of white space characters at its start.</param>
    /// <returns>The number of characters handled.</returns>
    private int HeadCharacters(ReadOnlySpan<char> text, int spaces)
    {
        if (spaces > 0)
        {
            InsertText(text[..spaces]);
            return spaces;
        }

        switch (_state.Mode)
        {
            case HtmlInsertionMode.InHead:
            {
                _ = _open.Remove(CurrentNode);
                _state = _state with { Mode = HtmlInsertionMode.AfterHead };
                return 0;
            }

            case HtmlInsertionMode.InHeadNoScript:
            {
                Pop();
                _state = _state with { Mode = HtmlInsertionMode.InHead };
                return 0;
            }

            case HtmlInsertionMode.AfterHead:
            {
                _ = InsertElement(HtmlName.Get("body"), null, -1);
                _state = _state with { Mode = HtmlInsertionMode.InBody };
                return 0;
            }

            default:
            {
                if (!HtmlElementGroups.Is(CurrentNode, HtmlTag.Colgroup))
                {
                    var index = text.IndexOfAny(HtmlAscii.Spaces);
                    return index < 0 ? text.Length : index;
                }

                Pop();
                _state = _state with { Mode = HtmlInsertionMode.InTable };
                return 0;
            }
        }
    }

    /// <summary>Handles text in a frameset, where only white space is kept.</summary>
    /// <param name="text">The text.</param>
    /// <param name="spaces">The number of white space characters at its start.</param>
    /// <returns>The number of characters handled.</returns>
    private int FramesetCharacters(ReadOnlySpan<char> text, int spaces)
    {
        if (spaces > 0)
        {
            if (_state.Mode == HtmlInsertionMode.AfterAfterFrameset)
            {
                return BodyCharacters(text[..spaces]);
            }

            InsertText(text[..spaces]);
            return spaces;
        }

        var index = text.IndexOfAny(HtmlAscii.Spaces);
        return index < 0 ? text.Length : index;
    }

    /// <summary>Handles text by the rules of the body, which drop null characters.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The number of characters handled.</returns>
    private int BodyCharacters(ReadOnlySpan<char> text)
    {
        // The tokenizer gives a null character of ordinary text on its own, so a run either is one or holds none.
        if (text[0] == '\0')
        {
            return 1;
        }

        ReconstructFormatting();
        InsertText(text);
        if (CountSpaces(text) != text.Length)
        {
            _state = _state with { FramesetAllowed = false };
        }

        return text.Length;
    }

    /// <summary>Handles text in a drawing or formula.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The number of characters handled.</returns>
    private int ForeignCharacters(ReadOnlySpan<char> text)
    {
        var length = text.IndexOf('\0');
        if (length == 0)
        {
            InsertText("\uFFFD");
            return 1;
        }

        length = length < 0 ? text.Length : length;
        var run = text[..length];
        InsertText(run);
        if (CountSpaces(run) != run.Length)
        {
            _state = _state with { FramesetAllowed = false };
        }

        return length;
    }

    /// <summary>Keeps text that is directly in a table.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The number of characters handled.</returns>
    private int CollectTableText(ReadOnlySpan<char> text)
    {
        // The tokenizer gives a null character of ordinary text on its own, so a run either is one or holds none.
        if (text[0] == '\0')
        {
            return 1;
        }

        _tableText.Append(text);
        return text.Length;
    }

    /// <summary>Inserts the text kept from a table: in front of the table when any of it is more than white space.</summary>
    private void FlushTableText()
    {
        _state = _state with { Mode = _state.OriginalMode };
        if (_tableText.Length == 0)
        {
            return;
        }

        if (CountSpaces(_tableText.Span) == _tableText.Length)
        {
            InsertText(_tableText.Span);
        }
        else
        {
            _state = _state with { FosterParenting = true };
            ReconstructFormatting();
            InsertText(_tableText.Span);
            _state = _state with { FramesetAllowed = false, FosterParenting = false };
        }

        _tableText.Clear();
    }

    /// <summary>The values that change while the object is in use.</summary>
    private readonly record struct HtmlTreeBuilderState
    {
        /// <summary>Gets the insertion mode.</summary>
        public HtmlInsertionMode Mode { get; init; }

        /// <summary>Gets the insertion mode to go back to after text.</summary>
        public HtmlInsertionMode OriginalMode { get; init; }

        /// <summary>Gets a value indicating whether a frameset may still replace the body.</summary>
        public bool FramesetAllowed { get; init; }

        /// <summary>Gets a value indicating whether content that does not belong in a table is moved in front of it.</summary>
        public bool FosterParenting { get; init; }

        /// <summary>Gets a value indicating whether the next line feed is dropped.</summary>
        public bool SkipLineFeed { get; init; }

        /// <summary>Gets a value indicating whether the document is read in quirks mode.</summary>
        public bool IsQuirks { get; init; }
    }

    /// <summary>The nodes the builder keeps hold of.</summary>
    private readonly record struct HtmlTreeBuilderNodes
    {
        /// <summary>Gets the document being built, or for a fragment, a holder that belongs to the document the fragment is for.</summary>
        public HtmlNode Document { get; init; }

        /// <summary>Gets the element whose content a fragment is read as, or <see langword="null"/> for a document.</summary>
        public HtmlNode? Context { get; init; }

        /// <summary>Gets the head element.</summary>
        public HtmlNode? Head { get; init; }

        /// <summary>Gets the open form element.</summary>
        public HtmlNode? Form { get; init; }
    }
}
