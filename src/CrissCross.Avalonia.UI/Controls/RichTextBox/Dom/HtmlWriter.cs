// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Buffers;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Writes a document, or part of one, as markup, by the serialization rules of the HTML standard.</summary>
internal static class HtmlWriter
{
    /// <summary>The characters of text that are written as references. The last is a no-break space.</summary>
    private static readonly SearchValues<char> TextEscapes = SearchValues.Create("&<>\u00A0");

    /// <summary>The characters of an attribute value that are written as references.</summary>
    private static readonly SearchValues<char> ValueEscapes = SearchValues.Create("&<>\"\u00A0");

    /// <summary>The elements that never hold anything and have no end tag.</summary>
    private static readonly HtmlTagSet VoidElements = new(
        HtmlTag.Area,
        HtmlTag.Base,
        HtmlTag.Basefont,
        HtmlTag.Bgsound,
        HtmlTag.Br,
        HtmlTag.Col,
        HtmlTag.Embed,
        HtmlTag.Frame,
        HtmlTag.Hr,
        HtmlTag.Img,
        HtmlTag.Input,
        HtmlTag.Keygen,
        HtmlTag.Link,
        HtmlTag.Meta,
        HtmlTag.Param,
        HtmlTag.Source,
        HtmlTag.Track,
        HtmlTag.Wbr);

    /// <summary>The elements whose text is written as it is.</summary>
    private static readonly HtmlTagSet RawTextElements = new(
        HtmlTag.Style,
        HtmlTag.Script,
        HtmlTag.Xmp,
        HtmlTag.Iframe,
        HtmlTag.Noembed,
        HtmlTag.Noframes,
        HtmlTag.Plaintext);

    /// <summary>Writes a node as a string.</summary>
    /// <param name="node">The node. A document or the content of a template is written as everything it holds.</param>
    /// <param name="includeSelf">Whether to write the tags of an element, or only what it holds.</param>
    /// <returns>The markup.</returns>
    internal static string WriteString(HtmlNode node, bool includeSelf)
    {
        ArgumentExceptionHelper.ThrowIfNull(node);

        // The markup is put together in a shared array, so that the string is the only thing writing makes.
        var markup = new HtmlBuffer(isPooled: true);
        try
        {
            WriteTo(node, markup, includeSelf);
            return markup.Span.ToString();
        }
        finally
        {
            markup.Release();
        }
    }

    /// <summary>
    /// Writes a node by following the links of the document, with no recursion and no list of what is left, so that no depth of
    /// nesting can use up the stack.
    /// </summary>
    /// <param name="root">The node.</param>
    /// <param name="output">Where to write.</param>
    /// <param name="includeSelf">Whether to write the tags of an element.</param>
    private static void WriteTo(HtmlNode root, HtmlBuffer output, bool includeSelf)
    {
        var walk = new Walk(root, includeSelf && root.Kind is not (HtmlNodeKind.Document or HtmlNodeKind.Fragment));

        // The content of a template has no link back to its element, so the templates being written are kept here.
        Stack<HtmlNode>? templates = null;
        var node = walk.WritesRoot ? root : walk.Content.FirstChild;
        while (node is not null)
        {
            if (!WriteStart(node, output))
            {
                node = Leave(node, walk, output, templates);
                continue;
            }

            if ((node.TemplateContent ?? node).FirstChild is not { } child)
            {
                WriteEnd(node, output);
                node = Leave(node, walk, output, templates);
                continue;
            }

            if (node.TemplateContent is not null)
            {
                (templates ??= new()).Push(node);
            }

            node = child;
        }
    }

    /// <summary>Finds the node that is written after a node and everything it holds, and writes the end tags that come before it.</summary>
    /// <param name="node">The node that is finished.</param>
    /// <param name="walk">What is being written.</param>
    /// <param name="output">Where to write.</param>
    /// <param name="templates">The templates whose content is being written.</param>
    /// <returns>The next node, or <see langword="null"/> when everything is written.</returns>
    private static HtmlNode? Leave(HtmlNode node, Walk walk, HtmlBuffer output, Stack<HtmlNode>? templates)
    {
        while (!ReferenceEquals(node, walk.Root))
        {
            if (node.NextSibling is { } sibling)
            {
                return sibling;
            }

            var parent = node.Parent!;
            if (ReferenceEquals(parent, walk.Content))
            {
                if (walk.WritesRoot)
                {
                    WriteEnd(walk.Root, output);
                }

                return null;
            }

            node = templates is { Count: > 0 } && ReferenceEquals(templates.Peek().TemplateContent, parent) ? templates.Pop() : parent;
            WriteEnd(node, output);
        }

        return null;
    }

    /// <summary>Writes a node that holds nothing, or the start of one that can hold others.</summary>
    /// <param name="node">The node.</param>
    /// <param name="output">Where to write.</param>
    /// <returns><see langword="true"/> when what the node holds is written next, and then its end.</returns>
    private static bool WriteStart(HtmlNode node, HtmlBuffer output)
    {
        switch (node.Kind)
        {
            case HtmlNodeKind.Text:
            {
                WriteText(node, output);
                return false;
            }

            case HtmlNodeKind.Comment:
            {
                output.Append("<!--");
                output.Append(node.Data);
                output.Append("-->");
                return false;
            }

            case HtmlNodeKind.DocumentType:
            {
                output.Append("<!DOCTYPE ");
                output.Append(node.LocalName);
                output.Append('>');
                return false;
            }

            case HtmlNodeKind.Element:
            {
                WriteStartTag(node, output);
                return !(node.IsHtmlElement && VoidElements.Contains(node.Tag));
            }

            default:
                return true;
        }
    }

    /// <summary>Writes the end tag of an element. Any other node has none.</summary>
    /// <param name="node">The node.</param>
    /// <param name="output">Where to write.</param>
    private static void WriteEnd(HtmlNode node, HtmlBuffer output)
    {
        if (node.Kind != HtmlNodeKind.Element)
        {
            return;
        }

        output.Append("</");
        output.Append(node.LocalName);
        output.Append('>');
    }

    /// <summary>Determines whether the text of an element is written as it is.</summary>
    /// <param name="parent">The element.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    private static bool HoldsRawText(HtmlNode? parent) => parent is { IsHtmlElement: true } && RawTextElements.Contains(parent.Tag);

    /// <summary>Writes a text node.</summary>
    /// <param name="node">The node.</param>
    /// <param name="output">Where to write.</param>
    private static void WriteText(HtmlNode node, HtmlBuffer output)
    {
        if (HoldsRawText(node.Parent))
        {
            output.Append(node.Data);
            return;
        }

        WriteEscaped(node.Data, TextEscapes, output);
    }

    /// <summary>Writes the start tag of an element.</summary>
    /// <param name="node">The element.</param>
    /// <param name="output">Where to write.</param>
    private static void WriteStartTag(HtmlNode node, HtmlBuffer output)
    {
        output.Append('<');
        output.Append(node.LocalName);
        foreach (var attribute in node.AttributeSpan)
        {
            output.Append(' ');
            output.Append(attribute.Name);
            output.Append("=\"");
            WriteEscaped(attribute.Value, ValueEscapes, output);
            output.Append('"');
        }

        output.Append('>');

        // A parser drops a line break that directly follows one of these tags, so one more keeps the text as it is.
        if (node is { IsHtmlElement: true, Tag: HtmlTag.Pre or HtmlTag.Textarea or HtmlTag.Listing, FirstChild: { IsText: true, Data: ['\n', ..] } })
        {
            output.Append('\n');
        }
    }

    /// <summary>Writes text with references for the characters that need them.</summary>
    /// <param name="value">The text.</param>
    /// <param name="escapes">The characters that need a reference.</param>
    /// <param name="output">Where to write.</param>
    private static void WriteEscaped(ReadOnlySpan<char> value, SearchValues<char> escapes, HtmlBuffer output)
    {
        for (var at = value.IndexOfAny(escapes); at >= 0; at = value.IndexOfAny(escapes))
        {
            output.Append(value[..at]);
            output.Append(GetReference(value[at]));
            value = value[(at + 1)..];
        }

        output.Append(value);
    }

    /// <summary>Gets the reference that one of the escaped characters is written as.</summary>
    /// <param name="character">An ampersand, an angle bracket, a quotation mark or a no-break space.</param>
    /// <returns>The reference.</returns>
    private static string GetReference(char character)
    {
        if (character == '&')
        {
            return "&amp;";
        }

        if (character == '<')
        {
            return "&lt;";
        }

        if (character == '>')
        {
            return "&gt;";
        }

        return character == '"' ? "&quot;" : "&nbsp;";
    }

    /// <summary>What one call writes.</summary>
    /// <param name="Root">The node that was asked for.</param>
    /// <param name="WritesRoot">Whether the tags of the node are written, and not only what it holds.</param>
    private readonly record struct Walk(HtmlNode Root, bool WritesRoot)
    {
        /// <summary>Gets the node whose children are written: the node, or for a template its content.</summary>
        public HtmlNode Content => Root.TemplateContent ?? Root;
    }
}
