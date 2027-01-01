// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>The rules in templates, after the body and in framesets. Each returns <see langword="false"/> to have the token handled again.</summary>
internal sealed partial class HtmlTreeBuilder
{
    /// <summary>Handles a token in a template.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool InTemplate(HtmlToken token)
    {
        switch (token.Kind)
        {
            case HtmlTokenKind.StartTag:
                return TemplateStartTag(token);
            case HtmlTokenKind.EndTag:
                return token.Tag != HtmlTag.Template || InHead(token);
            case HtmlTokenKind.EndOfFile:
            {
                if (!HasOpenTemplate())
                {
                    return true;
                }

                PopUntil(HtmlTag.Template);
                ClearFormattingToMarker();
                if (_templateModes.Count > 0)
                {
                    _templateModes.RemoveAt(_templateModes.Count - 1);
                }

                ResetInsertionMode();
                return false;
            }

            default:
                return true;
        }
    }

    /// <summary>Handles a start tag in a template, which decides what the template holds.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool TemplateStartTag(HtmlToken token)
    {
        if (HtmlElementGroups.IsHeadContent(token.Tag))
        {
            return InHead(token);
        }

        var mode = token.Tag switch
        {
            HtmlTag.Caption or HtmlTag.Colgroup or HtmlTag.Tbody or HtmlTag.Tfoot or HtmlTag.Thead => HtmlInsertionMode.InTable,
            HtmlTag.Col => HtmlInsertionMode.InColumnGroup,
            HtmlTag.Tr => HtmlInsertionMode.InTableBody,
            HtmlTag.Td or HtmlTag.Th => HtmlInsertionMode.InRow,
            _ => HtmlInsertionMode.InBody,
        };

        if (_templateModes.Count > 0)
        {
            _templateModes[^1] = mode;
        }

        _state = _state with { Mode = mode };
        return false;
    }

    /// <summary>Handles a token after the body.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool AfterBody(HtmlToken token)
    {
        if (token.Kind is HtmlTokenKind.DocumentType or HtmlTokenKind.EndOfFile)
        {
            return true;
        }

        if (token.Tag != HtmlTag.Html)
        {
            _state = _state with { Mode = HtmlInsertionMode.InBody };
            return false;
        }

        if (token.Kind == HtmlTokenKind.StartTag)
        {
            return InBody(token);
        }

        if (_nodes.Context is null)
        {
            _state = _state with { Mode = HtmlInsertionMode.AfterAfterBody };
        }

        return true;
    }

    /// <summary>Handles a token after the root element.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool AfterAfterBody(HtmlToken token)
    {
        if (token.Kind is HtmlTokenKind.DocumentType or HtmlTokenKind.EndOfFile)
        {
            return true;
        }

        if (token is { Kind: HtmlTokenKind.StartTag, Tag: HtmlTag.Html })
        {
            return InBody(token);
        }

        _state = _state with { Mode = HtmlInsertionMode.InBody };
        return false;
    }

    /// <summary>Handles a token in a frameset.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool InFrameset(HtmlToken token)
    {
        if (token is { Kind: HtmlTokenKind.EndTag, Tag: HtmlTag.Frameset })
        {
            if (_open.Count > 1)
            {
                Pop();
                if (_nodes.Context is null && !HtmlElementGroups.Is(CurrentNode, HtmlTag.Frameset))
                {
                    _state = _state with { Mode = HtmlInsertionMode.AfterFrameset };
                }
            }

            return true;
        }

        if (token.Kind != HtmlTokenKind.StartTag)
        {
            return true;
        }

        switch (token.Tag)
        {
            case HtmlTag.Html:
                return InBody(token);
            case HtmlTag.Frameset:
            {
                _ = InsertElement(token);
                return true;
            }

            case HtmlTag.Frame:
            {
                InsertVoid(token);
                return true;
            }

            case HtmlTag.Noframes:
                return InHead(token);
            default:
                return true;
        }
    }

    /// <summary>Handles a token after a frameset.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool AfterFrameset(HtmlToken token)
    {
        if (token is { Kind: HtmlTokenKind.EndTag, Tag: HtmlTag.Html })
        {
            _state = _state with { Mode = HtmlInsertionMode.AfterAfterFrameset };
            return true;
        }

        return AfterAfterFrameset(token);
    }

    /// <summary>Handles a token after the root element of a document with a frameset.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool AfterAfterFrameset(HtmlToken token)
    {
        if (token.Kind != HtmlTokenKind.StartTag)
        {
            return true;
        }

        return token.Tag switch
        {
            HtmlTag.Html => InBody(token),
            HtmlTag.Noframes => InHead(token),
            _ => true,
        };
    }
}
