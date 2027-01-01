// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>The rules before and in the head of a document. Each returns <see langword="false"/> to have the token handled again.</summary>
internal sealed partial class HtmlTreeBuilder
{
    /// <summary>The elements of the head that a noscript element of the head may hold.</summary>
    private static readonly HtmlTagSet HeadContentOfNoScript =
        new(HtmlTag.Basefont, HtmlTag.Bgsound, HtmlTag.Link, HtmlTag.Meta, HtmlTag.Noframes, HtmlTag.Style);

    /// <summary>Determines whether a tag in a noscript element of the head is ignored.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="true"/> for the start of a head or of another noscript element, and for most end tags.</returns>
    private static bool IsIgnoredInNoScript(HtmlToken token) =>
        token.Kind == HtmlTokenKind.StartTag
            ? token.Tag is HtmlTag.Head or HtmlTag.Noscript
            : token.Kind == HtmlTokenKind.EndTag && token.Tag is not (HtmlTag.Noscript or HtmlTag.Br);

    /// <summary>Determines whether a token is an end tag that makes the element that is left out before it.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="true"/> when it is an end tag that is otherwise ignored.</returns>
    private static bool IsIgnoredEndTag(HtmlToken token) =>
        token.Kind == HtmlTokenKind.EndTag && token.Tag is not (HtmlTag.Head or HtmlTag.Body or HtmlTag.Html or HtmlTag.Br);

    /// <summary>Handles a token before the document type.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool Initial(HtmlToken token)
    {
        _state = _state with { Mode = HtmlInsertionMode.BeforeHtml };
        if (token.Kind == HtmlTokenKind.DocumentType)
        {
            _nodes.Document.Link(_nodes.Document.CreateDocumentType(token.Name), null);
            _state = _state with { IsQuirks = token.IsQuirks };
            return true;
        }

        _state = _state with { IsQuirks = true };
        return false;
    }

    /// <summary>Handles a token before the root element.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool BeforeHtml(HtmlToken token)
    {
        if (token.Kind == HtmlTokenKind.DocumentType || IsIgnoredEndTag(token))
        {
            return true;
        }

        if (token is { Kind: HtmlTokenKind.StartTag, Tag: HtmlTag.Html })
        {
            InsertRoot(token.TakeAttributes(), token.SourceIndex);
            return true;
        }

        InsertRoot(null, -1);
        return false;
    }

    /// <summary>Handles a token before the head.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool BeforeHead(HtmlToken token)
    {
        if (token.Kind == HtmlTokenKind.DocumentType || IsIgnoredEndTag(token))
        {
            return true;
        }

        if (token.Kind == HtmlTokenKind.StartTag)
        {
            if (token.Tag == HtmlTag.Html)
            {
                return InBody(token);
            }

            if (token.Tag == HtmlTag.Head)
            {
                InsertHead(token.TakeAttributes(), token.SourceIndex);
                return true;
            }
        }

        InsertHead(null, -1);
        return false;
    }

    /// <summary>Handles a token in the head.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool InHead(HtmlToken token)
    {
        if (token.Kind == HtmlTokenKind.DocumentType)
        {
            return true;
        }

        if (token.Kind == HtmlTokenKind.StartTag)
        {
            return InHeadStartTag(token);
        }

        if (token is { Kind: HtmlTokenKind.EndTag, Tag: HtmlTag.Template })
        {
            CloseTemplate();
            return true;
        }

        if (IsIgnoredEndTag(token))
        {
            return true;
        }

        // The end of the head ends it, and anything else ends it and is handled again after it.
        Pop();
        _state = _state with { Mode = HtmlInsertionMode.AfterHead };
        return token is { Kind: HtmlTokenKind.EndTag, Tag: HtmlTag.Head };
    }

    /// <summary>Handles a start tag in the head.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool InHeadStartTag(HtmlToken token)
    {
        switch (token.Tag)
        {
            case HtmlTag.Html:
                return InBody(token);
            case HtmlTag.Base or HtmlTag.Basefont or HtmlTag.Bgsound or HtmlTag.Link or HtmlTag.Meta:
            {
                InsertVoid(token);
                return true;
            }

            case HtmlTag.Title:
            {
                InsertTextElement(token, HtmlContentModel.RcData);
                return true;
            }

            case HtmlTag.Noframes or HtmlTag.Style:
            {
                InsertTextElement(token, HtmlContentModel.RawText);
                return true;
            }

            case HtmlTag.Script:
            {
                InsertTextElement(token, HtmlContentModel.Script);
                return true;
            }

            case HtmlTag.Noscript:
            {
                _ = InsertElement(token);
                _state = _state with { Mode = HtmlInsertionMode.InHeadNoScript };
                return true;
            }

            case HtmlTag.Template:
            {
                _ = InsertElement(token);
                _formatting.Add(null);
                _state = _state with { FramesetAllowed = false, Mode = HtmlInsertionMode.InTemplate };
                _templateModes.Add(HtmlInsertionMode.InTemplate);
                return true;
            }

            case HtmlTag.Head:
                return true;
            default:
            {
                Pop();
                _state = _state with { Mode = HtmlInsertionMode.AfterHead };
                return false;
            }
        }
    }

    /// <summary>Closes the innermost template.</summary>
    private void CloseTemplate()
    {
        if (!HasOpenTemplate())
        {
            return;
        }

        GenerateAllImpliedEndTags();
        PopUntil(HtmlTag.Template);
        ClearFormattingToMarker();
        if (_templateModes.Count > 0)
        {
            _templateModes.RemoveAt(_templateModes.Count - 1);
        }

        ResetInsertionMode();
    }

    /// <summary>Handles a token in a noscript element of the head.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool InHeadNoScript(HtmlToken token)
    {
        if (token.Kind == HtmlTokenKind.DocumentType || IsIgnoredInNoScript(token))
        {
            return true;
        }

        if (token is { Kind: HtmlTokenKind.StartTag, Tag: HtmlTag.Html })
        {
            return InBody(token);
        }

        if (token.Kind == HtmlTokenKind.StartTag && HeadContentOfNoScript.Contains(token.Tag))
        {
            return InHead(token);
        }

        Pop();
        _state = _state with { Mode = HtmlInsertionMode.InHead };
        return token is { Kind: HtmlTokenKind.EndTag, Tag: HtmlTag.Noscript };
    }

    /// <summary>Handles a token between the head and the body.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool AfterHead(HtmlToken token)
    {
        if (token.Kind == HtmlTokenKind.DocumentType)
        {
            return true;
        }

        if (token.Kind == HtmlTokenKind.StartTag)
        {
            return AfterHeadStartTag(token);
        }

        if (token is { Kind: HtmlTokenKind.EndTag, Tag: HtmlTag.Template })
        {
            return InHead(token);
        }

        if (token.Kind == HtmlTokenKind.EndTag && token.Tag is not (HtmlTag.Body or HtmlTag.Html or HtmlTag.Br))
        {
            return true;
        }

        _ = InsertElement(HtmlName.Get("body"), null, -1);
        _state = _state with { Mode = HtmlInsertionMode.InBody };
        return false;
    }

    /// <summary>Handles a start tag between the head and the body.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool AfterHeadStartTag(HtmlToken token)
    {
        if (HtmlElementGroups.IsHeadContent(token.Tag))
        {
            var head = _nodes.Head!;
            _open.Add(head);
            _ = InHead(token);
            _ = _open.Remove(head);
            return true;
        }

        switch (token.Tag)
        {
            case HtmlTag.Html:
                return InBody(token);
            case HtmlTag.Body:
            {
                _ = InsertElement(token);
                _state = _state with { FramesetAllowed = false, Mode = HtmlInsertionMode.InBody };
                return true;
            }

            case HtmlTag.Frameset:
            {
                _ = InsertElement(token);
                _state = _state with { Mode = HtmlInsertionMode.InFrameset };
                return true;
            }

            case HtmlTag.Head:
                return true;
            default:
            {
                _ = InsertElement(HtmlName.Get("body"), null, -1);
                _state = _state with { Mode = HtmlInsertionMode.InBody };
                return false;
            }
        }
    }

    /// <summary>Handles the end of an element whose content is text.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool InText(HtmlToken token)
    {
        Pop();
        _state = _state with { Mode = _state.OriginalMode };
        return token.Kind != HtmlTokenKind.EndOfFile;
    }
}
