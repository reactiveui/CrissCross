// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>The groups of elements the tree construction rules of the HTML standard name.</summary>
internal static class HtmlElementGroups
{
    /// <summary>The formatting elements.</summary>
    private static readonly HtmlTagSet Formatting = new(
        HtmlTag.A,
        HtmlTag.B,
        HtmlTag.Big,
        HtmlTag.Code,
        HtmlTag.Em,
        HtmlTag.Font,
        HtmlTag.I,
        HtmlTag.Nobr,
        HtmlTag.S,
        HtmlTag.Small,
        HtmlTag.Strike,
        HtmlTag.Strong,
        HtmlTag.Tt,
        HtmlTag.U);

    /// <summary>The elements that only belong in the head.</summary>
    private static readonly HtmlTagSet HeadContent = new(
        HtmlTag.Base,
        HtmlTag.Basefont,
        HtmlTag.Bgsound,
        HtmlTag.Link,
        HtmlTag.Meta,
        HtmlTag.Noframes,
        HtmlTag.Script,
        HtmlTag.Style,
        HtmlTag.Template,
        HtmlTag.Title);

    /// <summary>The parts of a table.</summary>
    private static readonly HtmlTagSet TableParts = new(
        HtmlTag.Caption,
        HtmlTag.Col,
        HtmlTag.Colgroup,
        HtmlTag.Tbody,
        HtmlTag.Td,
        HtmlTag.Tfoot,
        HtmlTag.Th,
        HtmlTag.Thead,
        HtmlTag.Tr);

    /// <summary>The elements whose end tag may be left out.</summary>
    private static readonly HtmlTagSet ImpliedEnd = new(
        HtmlTag.Dd,
        HtmlTag.Dt,
        HtmlTag.Li,
        HtmlTag.Optgroup,
        HtmlTag.Option,
        HtmlTag.P,
        HtmlTag.Rb,
        HtmlTag.Rp,
        HtmlTag.Rt,
        HtmlTag.Rtc);

    /// <summary>The formula elements that hold text read as HTML.</summary>
    private static readonly HtmlTagSet MathMlText = new(HtmlTag.Mi, HtmlTag.Mo, HtmlTag.Mn, HtmlTag.Ms, HtmlTag.Mtext);

    /// <summary>The drawing elements that hold HTML.</summary>
    private static readonly HtmlTagSet SvgIntegrationPoints = new(HtmlTag.ForeignObject, HtmlTag.Desc, HtmlTag.Title);

    /// <summary>The formula elements that bound a scope.</summary>
    private static readonly HtmlTagSet MathMlBounds = new(HtmlTag.Mi, HtmlTag.Mo, HtmlTag.Mn, HtmlTag.Ms, HtmlTag.Mtext, HtmlTag.AnnotationXml);

    /// <summary>The elements of HTML that bound a scope.</summary>
    private static readonly HtmlTagSet HtmlBounds = new(
        HtmlTag.Applet,
        HtmlTag.Caption,
        HtmlTag.Html,
        HtmlTag.Table,
        HtmlTag.Td,
        HtmlTag.Th,
        HtmlTag.Marquee,
        HtmlTag.Object,
        HtmlTag.Select,
        HtmlTag.Template);

    /// <summary>The special elements of HTML that are in none of the other groups.</summary>
    private static readonly HtmlTagSet OtherSpecial = new(
        HtmlTag.Address,
        HtmlTag.Applet,
        HtmlTag.Area,
        HtmlTag.Article,
        HtmlTag.Aside,
        HtmlTag.Blockquote,
        HtmlTag.Body,
        HtmlTag.Br,
        HtmlTag.Button,
        HtmlTag.Center,
        HtmlTag.Dd,
        HtmlTag.Details,
        HtmlTag.Dir,
        HtmlTag.Div,
        HtmlTag.Dl,
        HtmlTag.Dt,
        HtmlTag.Embed,
        HtmlTag.Fieldset,
        HtmlTag.Figcaption,
        HtmlTag.Figure,
        HtmlTag.Footer,
        HtmlTag.Form,
        HtmlTag.Frame,
        HtmlTag.Frameset,
        HtmlTag.Head,
        HtmlTag.Header,
        HtmlTag.Hgroup,
        HtmlTag.Hr,
        HtmlTag.Html,
        HtmlTag.Iframe,
        HtmlTag.Img,
        HtmlTag.Input,
        HtmlTag.Keygen,
        HtmlTag.Li,
        HtmlTag.Listing,
        HtmlTag.Main,
        HtmlTag.Marquee,
        HtmlTag.Menu,
        HtmlTag.Nav,
        HtmlTag.Noembed,
        HtmlTag.Noscript,
        HtmlTag.Object,
        HtmlTag.Ol,
        HtmlTag.P,
        HtmlTag.Param,
        HtmlTag.Plaintext,
        HtmlTag.Pre,
        HtmlTag.Search,
        HtmlTag.Section,
        HtmlTag.Select,
        HtmlTag.Source,
        HtmlTag.Summary,
        HtmlTag.Table,
        HtmlTag.Textarea,
        HtmlTag.Track,
        HtmlTag.Ul,
        HtmlTag.Wbr,
        HtmlTag.Xmp);

    /// <summary>Determines whether an element is one of HTML with a name.</summary>
    /// <param name="node">The element.</param>
    /// <param name="tag">The name.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    internal static bool Is(HtmlNode node, HtmlTag tag) => node.Tag == tag && node.Namespace == HtmlNamespaceKind.Html;

    /// <summary>Determines whether a tag is one of the headings.</summary>
    /// <param name="tag">The tag.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    internal static bool IsHeading(HtmlTag tag) => tag is >= HtmlTag.H1 and <= HtmlTag.H6;

    /// <summary>Determines whether a tag is one of the formatting elements.</summary>
    /// <param name="tag">The tag.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsFormatting(HtmlTag tag) => Formatting.Contains(tag);

    /// <summary>Determines whether a tag is one that only belongs in the head, and is read the same way everywhere.</summary>
    /// <param name="tag">The tag.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsHeadContent(HtmlTag tag) => HeadContent.Contains(tag);

    /// <summary>Determines whether a tag is a part of a table.</summary>
    /// <param name="tag">The tag.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsTablePart(HtmlTag tag) => TableParts.Contains(tag);

    /// <summary>Determines whether a tag is a table body.</summary>
    /// <param name="tag">The tag.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    internal static bool IsTableSection(HtmlTag tag) => tag is HtmlTag.Tbody or HtmlTag.Tfoot or HtmlTag.Thead;

    /// <summary>Determines whether the end tag of an element may be left out.</summary>
    /// <param name="node">The element.</param>
    /// <returns><see langword="true"/> when it may.</returns>
    internal static bool HasImpliedEnd(HtmlNode node) => node.Namespace == HtmlNamespaceKind.Html && ImpliedEnd.Contains(node.Tag);

    /// <summary>Determines whether a formula element holds text that is read as HTML.</summary>
    /// <param name="node">The element.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    internal static bool IsTextIntegrationPoint(HtmlNode node) => node.Namespace == HtmlNamespaceKind.MathMl && MathMlText.Contains(node.Tag);

    /// <summary>Determines whether an element of a drawing or formula holds HTML.</summary>
    /// <param name="node">The element.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    internal static bool IsHtmlIntegrationPoint(HtmlNode node) => node.Namespace switch
    {
        HtmlNamespaceKind.Svg => SvgIntegrationPoints.Contains(node.Tag),
        HtmlNamespaceKind.MathMl => node.Tag == HtmlTag.AnnotationXml && HoldsHtmlEncoding(node.GetAttribute("encoding")),
        _ => false,
    };

    /// <summary>Determines whether an element bounds the search for an element that is in scope.</summary>
    /// <param name="node">The element.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    internal static bool BoundsScope(HtmlNode node) => node.Namespace switch
    {
        HtmlNamespaceKind.Html => HtmlBounds.Contains(node.Tag),
        HtmlNamespaceKind.MathMl => MathMlBounds.Contains(node.Tag),
        _ => SvgIntegrationPoints.Contains(node.Tag),
    };

    /// <summary>Determines whether an element is in the group the standard calls special.</summary>
    /// <param name="node">The element.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    internal static bool IsSpecial(HtmlNode node)
    {
        // Of drawings and formulas, the special elements are those that bound a scope.
        if (node.Namespace != HtmlNamespaceKind.Html)
        {
            return BoundsScope(node);
        }

        var tag = node.Tag;
        return IsHeading(tag) || TableParts.Contains(tag) || HeadContent.Contains(tag) || OtherSpecial.Contains(tag);
    }

    /// <summary>Determines whether the encoding of an annotation says that it holds HTML.</summary>
    /// <param name="encoding">The value of the attribute.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    private static bool HoldsHtmlEncoding(string? encoding) =>
        string.Equals(encoding, "text/html", StringComparison.OrdinalIgnoreCase) || string.Equals(encoding, "application/xhtml+xml", StringComparison.OrdinalIgnoreCase);
}
