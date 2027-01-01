// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>The rules for end tags in the body.</summary>
internal sealed partial class HtmlTreeBuilder
{
    /// <summary>The elements whose end tag closes them when they are in scope: the plain blocks but for the paragraph, and a few more.</summary>
    private static readonly HtmlTagSet ClosedWhenInScope = new(
        HtmlTag.Address,
        HtmlTag.Article,
        HtmlTag.Aside,
        HtmlTag.Blockquote,
        HtmlTag.Button,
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
        HtmlTag.Listing,
        HtmlTag.Main,
        HtmlTag.Menu,
        HtmlTag.Nav,
        HtmlTag.Ol,
        HtmlTag.Pre,
        HtmlTag.Search,
        HtmlTag.Section,
        HtmlTag.Select,
        HtmlTag.Summary,
        HtmlTag.Ul);

    /// <summary>The rules of end tags, by name.</summary>
    private static readonly Action<HtmlTreeBuilder, HtmlToken>?[] BodyEndRules = CreateBodyEndRules();

    /// <summary>Makes the rules of the end tags that have rules of their own, each at the position of its name.</summary>
    /// <returns>The rules.</returns>
    private static Action<HtmlTreeBuilder, HtmlToken>?[] CreateBodyEndRules()
    {
        var rules = new Action<HtmlTreeBuilder, HtmlToken>?[TagCount];
        Add(rules, static (builder, _) => builder.CloseTemplate(), HtmlTag.Template);
        Add(rules, static (builder, _) => builder.CloseForm(), HtmlTag.Form);
        Add(rules, static (builder, _) => builder.EndParagraph(), HtmlTag.P);
        Add(rules, static (builder, token) => builder.CloseInScope(token.Tag, Scope.ListItem), HtmlTag.Li);
        Add(rules, static (builder, token) => builder.CloseInScope(token.Tag, Scope.Default), HtmlTag.Dd, HtmlTag.Dt);
        Add(rules, static (builder, _) => builder.CloseHeading(), HtmlTag.H1, HtmlTag.H2, HtmlTag.H3, HtmlTag.H4, HtmlTag.H5, HtmlTag.H6);
        Add(rules, static (builder, token) => builder.CloseObject(token.Tag), HtmlTag.Applet, HtmlTag.Marquee, HtmlTag.Object);
        Add(rules, static (builder, token) => builder.EndBreak(token), HtmlTag.Br);
        return rules;
    }

    /// <summary>Handles an end tag in the body.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool BodyEndTag(HtmlToken token)
    {
        var tag = token.Tag;
        if (HtmlElementGroups.IsFormatting(tag))
        {
            CloseFormatting(token);
            return true;
        }

        if (ClosedWhenInScope.Contains(tag))
        {
            _ = CloseInScope(tag, Scope.Default);
            return true;
        }

        if (tag is HtmlTag.Body or HtmlTag.Html)
        {
            return CloseBody(tag);
        }

        if (BodyEndRules[(int)tag] is { } rule)
        {
            rule(this, token);
        }
        else
        {
            CloseAnyOther(token);
        }

        return true;
    }

    /// <summary>Handles the end of the body or of the document.</summary>
    /// <param name="tag">Which of the two.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool CloseBody(HtmlTag tag)
    {
        if (!InScope(HtmlTag.Body))
        {
            return true;
        }

        _state = _state with { Mode = HtmlInsertionMode.AfterBody };
        return tag == HtmlTag.Body;
    }

    /// <summary>Handles the end of a paragraph, which makes an empty one when none is open.</summary>
    private void EndParagraph()
    {
        if (!InScope(HtmlTag.P, Scope.Button))
        {
            _ = InsertElement(HtmlName.Get("p"), null, -1);
        }

        CloseParagraph();
    }

    /// <summary>Handles the end of an embedded object.</summary>
    /// <param name="tag">The element.</param>
    private void CloseObject(HtmlTag tag)
    {
        if (CloseInScope(tag, Scope.Default))
        {
            ClearFormattingToMarker();
        }
    }

    /// <summary>Handles the end tag of a line break, which the standard reads as a line break.</summary>
    /// <param name="token">The token.</param>
    private void EndBreak(HtmlToken token)
    {
        ReconstructFormatting();
        _ = InsertElement(token.Name, null, -1);
        Pop();
        _state = _state with { FramesetAllowed = false };
    }

    /// <summary>Closes an element that is in scope, and what it holds.</summary>
    /// <param name="tag">The element.</param>
    /// <param name="scope">The search.</param>
    /// <returns><see langword="true"/> when there was one.</returns>
    private bool CloseInScope(HtmlTag tag, Scope scope)
    {
        if (!InScope(tag, scope))
        {
            return false;
        }

        GenerateImpliedEndTags(tag);
        PopUntil(tag);
        return true;
    }

    /// <summary>Closes the innermost heading, whatever its level.</summary>
    private void CloseHeading()
    {
        if (!HeadingInScope())
        {
            return;
        }

        GenerateImpliedEndTags();
        PopUntilHeading();
    }

    /// <summary>Handles the end of a form. Outside a template the form closes and what it holds stays open.</summary>
    private void CloseForm()
    {
        if (HasOpenTemplate())
        {
            _ = CloseInScope(HtmlTag.Form, Scope.Default);
            return;
        }

        var form = _nodes.Form;
        _nodes = _nodes with { Form = null };
        if (form is null || !InScope(form))
        {
            return;
        }

        GenerateImpliedEndTags();
        _ = _open.Remove(form);
    }

    /// <summary>Handles an end tag that has no rule of its own: it closes the element it names, unless a special element is in the way.</summary>
    /// <param name="token">The token.</param>
    private void CloseAnyOther(HtmlToken token)
    {
        var name = token.Name;
        for (var index = _open.Count - 1; index > 0; index--)
        {
            var node = _open[index];
            if (node.Namespace == HtmlNamespaceKind.Html && node.Tag == name.Tag && string.Equals(node.LocalName, name.Text, StringComparison.Ordinal))
            {
                while (HtmlElementGroups.HasImpliedEnd(CurrentNode) && CurrentNode != node)
                {
                    Pop();
                }

                if (index < _open.Count)
                {
                    _open.RemoveRange(index, _open.Count - index);
                }

                return;
            }

            if (HtmlElementGroups.IsSpecial(node))
            {
                return;
            }
        }
    }
}
