// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>The rules for start tags in the body.</summary>
internal sealed partial class HtmlTreeBuilder
{
    /// <summary>The number of element names.</summary>
    private const int TagCount = (int)HtmlTag.Xmp + 1;

    /// <summary>The blocks that close an open paragraph and do nothing else.</summary>
    private static readonly HtmlTagSet PlainBlocks = new(
        HtmlTag.Address,
        HtmlTag.Article,
        HtmlTag.Aside,
        HtmlTag.Blockquote,
        HtmlTag.Center,
        HtmlTag.Details,
        HtmlTag.Dialog,
        HtmlTag.Dir,
        HtmlTag.Div,
        HtmlTag.Dl,
        HtmlTag.Fieldset,
        HtmlTag.Figcaption,
        HtmlTag.Figure,
        HtmlTag.Footer,
        HtmlTag.Header,
        HtmlTag.Hgroup,
        HtmlTag.Main,
        HtmlTag.Menu,
        HtmlTag.Nav,
        HtmlTag.Ol,
        HtmlTag.P,
        HtmlTag.Search,
        HtmlTag.Section,
        HtmlTag.Summary,
        HtmlTag.Ul);

    /// <summary>The rules of start tags, by name.</summary>
    private static readonly Action<HtmlTreeBuilder, HtmlToken>?[] BodyStartRules = CreateBodyStartRules();

    /// <summary>Makes the rules of the start tags that have rules of their own, each at the position of its name.</summary>
    /// <returns>The rules.</returns>
    private static Action<HtmlTreeBuilder, HtmlToken>?[] CreateBodyStartRules()
    {
        var rules = new Action<HtmlTreeBuilder, HtmlToken>?[TagCount];
        Add(rules, static (builder, token) => builder.StartHeading(token), HtmlTag.H1, HtmlTag.H2, HtmlTag.H3, HtmlTag.H4, HtmlTag.H5, HtmlTag.H6);
        Add(rules, static (builder, token) => builder.StartPreformatted(token), HtmlTag.Pre, HtmlTag.Listing);
        Add(rules, static (builder, token) => builder.StartForm(token), HtmlTag.Form);
        Add(rules, static (builder, token) => builder.StartListItem(token, HtmlTag.Li, HtmlTag.Li), HtmlTag.Li);
        Add(rules, static (builder, token) => builder.StartListItem(token, HtmlTag.Dd, HtmlTag.Dt), HtmlTag.Dd, HtmlTag.Dt);
        Add(rules, static (builder, token) => builder.StartPlainText(token), HtmlTag.Plaintext);
        Add(rules, static (builder, token) => builder.StartTable(token), HtmlTag.Table);
        Add(rules, static (builder, token) => builder.StartRule(token), HtmlTag.Hr);
        Add(rules, static (builder, token) => builder.StartExample(token), HtmlTag.Xmp);
        Add(rules, static (builder, token) => builder.StartButton(token), HtmlTag.Button);
        Add(rules, static (builder, token) => builder.StartObject(token), HtmlTag.Applet, HtmlTag.Marquee, HtmlTag.Object);
        Add(rules, static (builder, token) => builder.StartVoidInLine(token), HtmlTag.Area, HtmlTag.Br, HtmlTag.Embed, HtmlTag.Img, HtmlTag.Keygen, HtmlTag.Wbr);
        Add(rules, static (builder, token) => builder.StartInput(token), HtmlTag.Input);
        Add(rules, static (builder, token) => builder.InsertVoid(token), HtmlTag.Param, HtmlTag.Source, HtmlTag.Track);
        Add(rules, static (builder, token) => builder.StartImage(token), HtmlTag.Image);
        Add(rules, static (builder, token) => builder.StartTextArea(token), HtmlTag.Textarea);
        Add(rules, static (builder, token) => builder.StartInlineFrame(token), HtmlTag.Iframe);
        Add(rules, static (builder, token) => builder.InsertTextElement(token, HtmlContentModel.RawText), HtmlTag.Noembed);
        Add(rules, static (builder, token) => builder.MergeRoot(token), HtmlTag.Html);
        Add(rules, static (builder, token) => builder.MergeBody(token), HtmlTag.Body);
        Add(rules, static (builder, token) => builder.ReplaceBodyWithFrameset(token), HtmlTag.Frameset);
        Add(rules, static (builder, token) => builder.StartSelect(token), HtmlTag.Select);
        Add(rules, static (builder, token) => builder.StartOption(token), HtmlTag.Option, HtmlTag.Optgroup);
        Add(rules, static (builder, token) => builder.StartRubyText(token), HtmlTag.Rb, HtmlTag.Rtc, HtmlTag.Rp, HtmlTag.Rt);
        Add(rules, static (builder, token) => builder.StartForeign(token), HtmlTag.Math, HtmlTag.Svg);
        Add(rules, static (_, _) => { }, HtmlTag.Frame, HtmlTag.Head);
        return rules;
    }

    /// <summary>Gives one rule to each of some names.</summary>
    /// <param name="rules">The rules.</param>
    /// <param name="rule">The rule.</param>
    /// <param name="tags">The names.</param>
    private static void Add(Action<HtmlTreeBuilder, HtmlToken>?[] rules, Action<HtmlTreeBuilder, HtmlToken> rule, params ReadOnlySpan<HtmlTag> tags)
    {
        foreach (var tag in tags)
        {
            rules[(int)tag] = rule;
        }
    }

    /// <summary>Handles a start tag in the body.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool BodyStartTag(HtmlToken token)
    {
        var tag = token.Tag;
        if (HtmlElementGroups.IsHeadContent(tag))
        {
            return InHeadStartTag(token);
        }

        if (PlainBlocks.Contains(tag))
        {
            CloseParagraph();
            _ = InsertElement(token);
        }
        else if (HtmlElementGroups.IsFormatting(tag))
        {
            StartFormatting(token);
        }
        else if (!HtmlElementGroups.IsTablePart(tag))
        {
            if (BodyStartRules[(int)tag] is { } rule)
            {
                rule(this, token);
            }
            else
            {
                ReconstructFormatting();
                _ = InsertElement(token);
            }
        }

        return true;
    }

    /// <summary>Handles the start of a formatting element.</summary>
    /// <param name="token">The token.</param>
    private void StartFormatting(HtmlToken token)
    {
        if (token.Tag == HtmlTag.A && FindFormatting(HtmlTag.A) is { } open)
        {
            CloseFormatting(token);
            _ = _formatting.Remove(open);
            _ = _open.Remove(open);
        }

        ReconstructFormatting();
        if (token.Tag == HtmlTag.Nobr && InScope(HtmlTag.Nobr))
        {
            CloseFormatting(token);
            ReconstructFormatting();
        }

        PushFormatting(InsertElement(token));
    }

    /// <summary>Handles the start of a heading, which ends an open one.</summary>
    /// <param name="token">The token.</param>
    private void StartHeading(HtmlToken token)
    {
        CloseParagraph();
        if (IsHtmlHeading(CurrentNode))
        {
            Pop();
        }

        _ = InsertElement(token);
    }

    /// <summary>Handles the start of preformatted text, which drops a line break that follows at once.</summary>
    /// <param name="token">The token.</param>
    private void StartPreformatted(HtmlToken token)
    {
        CloseParagraph();
        _ = InsertElement(token);
        _state = _state with { SkipLineFeed = true, FramesetAllowed = false };
    }

    /// <summary>Handles the start of an item of a list.</summary>
    /// <param name="token">The token.</param>
    /// <param name="first">The first name of the item it ends.</param>
    /// <param name="second">The other name, or the same one.</param>
    private void StartListItem(HtmlToken token, HtmlTag first, HtmlTag second)
    {
        CloseListItem(first, second);
        _ = InsertElement(token);
    }

    /// <summary>Handles the start of an element after which everything is text.</summary>
    /// <param name="token">The token.</param>
    private void StartPlainText(HtmlToken token)
    {
        CloseParagraph();
        _ = InsertElement(token);
        RequestedContentModel = HtmlContentModel.PlainText;
    }

    /// <summary>Handles the start of a table.</summary>
    /// <param name="token">The token.</param>
    private void StartTable(HtmlToken token)
    {
        if (!_state.IsQuirks)
        {
            CloseParagraph();
        }

        _ = InsertElement(token);
        _state = _state with { FramesetAllowed = false, Mode = HtmlInsertionMode.InTable };
    }

    /// <summary>Handles the start of a horizontal rule.</summary>
    /// <param name="token">The token.</param>
    private void StartRule(HtmlToken token)
    {
        CloseParagraph();
        if (InScope(HtmlTag.Select))
        {
            GenerateImpliedEndTags();
        }

        InsertVoid(token);
        _state = _state with { FramesetAllowed = false };
    }

    /// <summary>Handles the start of the old element for an example.</summary>
    /// <param name="token">The token.</param>
    private void StartExample(HtmlToken token)
    {
        CloseParagraph();
        ReconstructFormatting();
        _state = _state with { FramesetAllowed = false };
        InsertTextElement(token, HtmlContentModel.RawText);
    }

    /// <summary>Handles the start of a button, which ends an open one.</summary>
    /// <param name="token">The token.</param>
    private void StartButton(HtmlToken token)
    {
        if (InScope(HtmlTag.Button))
        {
            GenerateImpliedEndTags();
            PopUntil(HtmlTag.Button);
        }

        ReconstructFormatting();
        _ = InsertElement(token);
        _state = _state with { FramesetAllowed = false };
    }

    /// <summary>Handles the start of an embedded object, inside which formatting starts afresh.</summary>
    /// <param name="token">The token.</param>
    private void StartObject(HtmlToken token)
    {
        ReconstructFormatting();
        _ = InsertElement(token);
        _formatting.Add(null);
        _state = _state with { FramesetAllowed = false };
    }

    /// <summary>Handles an element of a line of text that never holds anything.</summary>
    /// <param name="token">The token.</param>
    private void StartVoidInLine(HtmlToken token)
    {
        ReconstructFormatting();
        InsertVoid(token);
        _state = _state with { FramesetAllowed = false };
    }

    /// <summary>Handles the tag that the standard reads as the img element.</summary>
    /// <param name="token">The token.</param>
    private void StartImage(HtmlToken token)
    {
        token.Name = HtmlName.Get("img");
        StartVoidInLine(token);
    }

    /// <summary>Handles the start of a text area.</summary>
    /// <param name="token">The token.</param>
    private void StartTextArea(HtmlToken token)
    {
        _state = _state with { FramesetAllowed = false };
        InsertTextElement(token, HtmlContentModel.RcData);
        _state = _state with { SkipLineFeed = true };
    }

    /// <summary>Handles the start of an inline frame.</summary>
    /// <param name="token">The token.</param>
    private void StartInlineFrame(HtmlToken token)
    {
        _state = _state with { FramesetAllowed = false };
        InsertTextElement(token, HtmlContentModel.RawText);
    }

    /// <summary>Gives the root the attributes of a second html tag that it does not have.</summary>
    /// <param name="token">The token.</param>
    private void MergeRoot(HtmlToken token)
    {
        if (!HasOpenTemplate())
        {
            _open[0].AddMissingAttributes(token.Attributes);
        }
    }

    /// <summary>Gives the body the attributes of a second body tag that it does not have.</summary>
    /// <param name="token">The token.</param>
    private void MergeBody(HtmlToken token)
    {
        if (_open.Count <= 1 || !HtmlElementGroups.Is(_open[1], HtmlTag.Body) || HasOpenTemplate())
        {
            return;
        }

        _state = _state with { FramesetAllowed = false };
        _open[1].AddMissingAttributes(token.Attributes);
    }

    /// <summary>Handles the start of the text of a ruby annotation.</summary>
    /// <param name="token">The token.</param>
    private void StartRubyText(HtmlToken token)
    {
        if (InScope(HtmlTag.Ruby))
        {
            GenerateImpliedEndTags(token.Tag is HtmlTag.Rp or HtmlTag.Rt ? HtmlTag.Rtc : HtmlTag.Unknown);
        }

        _ = InsertElement(token);
    }

    /// <summary>Handles the start of a drawing or formula.</summary>
    /// <param name="token">The token.</param>
    private void StartForeign(HtmlToken token)
    {
        ReconstructFormatting();
        InsertForeign(token, token.Tag == HtmlTag.Svg ? HtmlNamespaceKind.Svg : HtmlNamespaceKind.MathMl);
    }

    /// <summary>Handles a token in the body.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool InBody(HtmlToken token) => token.Kind switch
    {
        HtmlTokenKind.StartTag => BodyStartTag(token),
        HtmlTokenKind.EndTag => BodyEndTag(token),
        HtmlTokenKind.EndOfFile => _templateModes.Count == 0 || InTemplate(token),
        _ => true,
    };

    /// <summary>Handles the start of a form. A form inside a form is ignored.</summary>
    /// <param name="token">The token.</param>
    private void StartForm(HtmlToken token)
    {
        var inTemplate = HasOpenTemplate();
        if (_nodes.Form is not null && !inTemplate)
        {
            return;
        }

        CloseParagraph();
        var form = InsertElement(token);
        if (!inTemplate)
        {
            _nodes = _nodes with { Form = form };
        }
    }

    /// <summary>Closes the list item that a new one ends.</summary>
    /// <param name="first">The first name of the item.</param>
    /// <param name="second">The other name, or the same one.</param>
    private void CloseListItem(HtmlTag first, HtmlTag second)
    {
        _state = _state with { FramesetAllowed = false };
        for (var index = _open.Count - 1; index >= 0; index--)
        {
            var node = _open[index];
            if (HtmlElementGroups.Is(node, first) || HtmlElementGroups.Is(node, second))
            {
                GenerateImpliedEndTags(node.Tag);
                PopUntil(node.Tag);
                break;
            }

            if (HtmlElementGroups.IsSpecial(node) && !(node.Namespace == HtmlNamespaceKind.Html && node.Tag is HtmlTag.Address or HtmlTag.Div or HtmlTag.P))
            {
                break;
            }
        }

        CloseParagraph();
    }

    /// <summary>Handles an input tag, which ends a select.</summary>
    /// <param name="token">The token.</param>
    private void StartInput(HtmlToken token)
    {
        if (_nodes.Context is not null && HtmlElementGroups.Is(_nodes.Context, HtmlTag.Select))
        {
            return;
        }

        if (InScope(HtmlTag.Select))
        {
            PopUntil(HtmlTag.Select);
        }

        ReconstructFormatting();
        InsertVoid(token);
        if (!string.Equals(token.GetAttribute("type"), "hidden", StringComparison.OrdinalIgnoreCase))
        {
            _state = _state with { FramesetAllowed = false };
        }
    }

    /// <summary>Replaces an empty body with a frameset.</summary>
    /// <param name="token">The token.</param>
    private void ReplaceBodyWithFrameset(HtmlToken token)
    {
        if (!_state.FramesetAllowed || _open.Count < 2 || !HtmlElementGroups.Is(_open[1], HtmlTag.Body))
        {
            return;
        }

        _open[1].Remove();
        _open.RemoveRange(1, _open.Count - 1);
        _ = InsertElement(token);
        _state = _state with { Mode = HtmlInsertionMode.InFrameset };
    }

    /// <summary>Handles the start of a select. Inside a select it ends the select.</summary>
    /// <param name="token">The token.</param>
    private void StartSelect(HtmlToken token)
    {
        if (_nodes.Context is not null && HtmlElementGroups.Is(_nodes.Context, HtmlTag.Select))
        {
            return;
        }

        if (InScope(HtmlTag.Select))
        {
            PopUntil(HtmlTag.Select);
            return;
        }

        ReconstructFormatting();
        _ = InsertElement(token);
        _state = _state with { FramesetAllowed = false };
    }

    /// <summary>Handles the start of an option or a group of options.</summary>
    /// <param name="token">The token.</param>
    private void StartOption(HtmlToken token)
    {
        if (InScope(HtmlTag.Select))
        {
            GenerateImpliedEndTags(token.Tag == HtmlTag.Option ? HtmlTag.Optgroup : HtmlTag.Unknown);
        }
        else if (HtmlElementGroups.Is(CurrentNode, HtmlTag.Option))
        {
            Pop();
        }

        ReconstructFormatting();
        _ = InsertElement(token);
    }
}
