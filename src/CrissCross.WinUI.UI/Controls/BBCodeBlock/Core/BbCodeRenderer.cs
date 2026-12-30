// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Windows.UI.Text;
using NativeTextBlock = Microsoft.UI.Xaml.Controls.TextBlock;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.BBCode;
#else
namespace CrissCross.WinUI.UI.Controls.BBCode;
#endif

/// <summary>Creates inline content from a parsed BBCode document.</summary>
internal sealed partial class BbCodeRenderer
{
    /// <summary>How deep tags are formatted. WinUI builds and lays out nested text by recursion, so a deeper tag is shown as text.</summary>
    internal const int MaximumFormattingDepth = 64;

    /// <summary>How deep block tags are built. WinUI builds and lays out nested elements by recursion, so a deeper tag is shown as text.</summary>
    internal const int MaximumBlockDepth = 32;

    /// <summary>The smallest change of a width that needs a new layout.</summary>
    private const double WidthTolerance = 0.01D;

    /// <summary>The control that owns the content.</summary>
    private readonly BBCodeBlock _source;

    /// <summary>The font of the content.</summary>
    private readonly FontFamily _fontFamily;

    /// <summary>The font size of the content.</summary>
    private readonly double _fontSize;

    /// <summary>The elements that are as wide as the control, each with the space taken by the elements around it.</summary>
    private readonly List<WideElement> _wideElements = [];

    /// <summary>The values that change.</summary>
    private BbCodeRendererState _state;

    /// <summary>Initializes a new instance of the <see cref="BbCodeRenderer"/> class.</summary>
    /// <param name="source">The owning control.</param>
    /// <param name="fontFamily">The font of the content.</param>
    /// <param name="fontSize">The font size of the content.</param>
    internal BbCodeRenderer(BBCodeBlock source, FontFamily fontFamily, double fontSize)
    {
        _source = source;
        _fontFamily = fontFamily;
        _fontSize = fontSize;
    }

    /// <summary>Gets how a control that is not stretched lies for an alignment of text.</summary>
    /// <param name="alignment">The alignment of the text.</param>
    /// <returns>The alignment of the control.</returns>
    internal static HorizontalAlignment ToHorizontalAlignment(TextAlignment? alignment) =>
        alignment switch
        {
            TextAlignment.Center => HorizontalAlignment.Center,
            TextAlignment.Right => HorizontalAlignment.Right,
            _ => HorizontalAlignment.Stretch,
        };

    /// <summary>Renders a parsed document.</summary>
    /// <param name="root">The document root.</param>
    /// <returns>The rendered span.</returns>
    internal Span Render(BbCodeNode root)
    {
        Span span = new();
        AddChildren(span.Inlines, root.Children);
        return span;
    }

    /// <summary>Sets the width of rules and aligned blocks.</summary>
    /// <param name="width">The width that the control can use.</param>
    internal void SetAvailableWidth(double width)
    {
        foreach (var (element, inset, minimum) in _wideElements)
        {
            var elementWidth = BbCodeRenderHelpers.GetWideWidth(width, inset, minimum);
            if (double.IsNaN(element.Width) || Math.Abs(element.Width - elementWidth) > WidthTolerance)
            {
                element.Width = elementWidth;
            }
        }
    }

    /// <summary>Creates the span for a tag that formats text.</summary>
    /// <param name="node">The tag.</param>
    /// <returns>The span without its content, or null when the tag does not format text.</returns>
    private static Span? CreateSpan(BbCodeNode node)
    {
        switch (node.Name)
        {
            case "b" or "strong":
            {
                return new Span { FontWeight = FontWeights.Bold };
            }

            case "i" or "em":
            {
                return new Span { FontStyle = FontStyle.Italic };
            }

            case "u" or "ins":
            {
                return new Span { TextDecorations = TextDecorations.Underline };
            }

            case "s" or "strike" or "del":
            {
                return new Span { TextDecorations = TextDecorations.Strikethrough };
            }

            case "sup" or "sub":
            {
                Span span = new();
                Typography.SetVariants(span, node.Name == "sup" ? FontVariants.Superscript : FontVariants.Subscript);
                return span;
            }

            case "color":
            {
                return CreateSpan(null, node.Value, null);
            }

            case "font":
            {
                return CreateSpan(null, null, node.Value);
            }

            case "size":
            {
                return CreateSpan(node.Value, null, null);
            }

            case "style":
            {
                _ = node.Attributes.TryGetValue("size", out var size);
                _ = node.Attributes.TryGetValue("color", out var color);
                _ = node.Attributes.TryGetValue("font", out var font);
                return CreateSpan(size, color, font);
            }

            default:
            {
                return null;
            }
        }
    }

    /// <summary>Creates a span with a size, a color and a font. A missing or invalid value changes nothing.</summary>
    /// <param name="size">The font size.</param>
    /// <param name="color">The text color.</param>
    /// <param name="font">The font name.</param>
    /// <returns>The span.</returns>
    private static Span CreateSpan(string? size, string? color, string? font)
    {
        Span span = new();
        if (BbCodeRenderHelpers.TryParseFontSize(size, out var fontSize))
        {
            span.FontSize = fontSize;
        }

        if (BbCodeRenderHelpers.TryParseColor(color, out var foreground))
        {
            span.Foreground = new SolidColorBrush(foreground);
        }

        if (!string.IsNullOrWhiteSpace(font))
        {
            span.FontFamily = new(font);
        }

        return span;
    }

    /// <summary>Adds rendered child nodes to an inline collection.</summary>
    /// <param name="target">The target inline collection.</param>
    /// <param name="nodes">The child nodes.</param>
    private void AddChildren(InlineCollection target, IEnumerable<BbCodeNode> nodes)
    {
        foreach (var node in nodes)
        {
            AddNode(target, node);
        }
    }

    /// <summary>Adds one rendered node to an inline collection.</summary>
    /// <param name="target">The target inline collection.</param>
    /// <param name="node">The node to render.</param>
    private void AddNode(InlineCollection target, BbCodeNode node)
    {
        if (node.IsText)
        {
            target.Add(new Run { Text = node.GetText() });
            return;
        }

        // Tags can be nested deeper than WinUI can lay out when the limit is raised. Show what is left as text.
        if (_state.Depth >= MaximumFormattingDepth)
        {
            target.Add(new Run { Text = node.GetText() });
            return;
        }

        _state = _state with { Depth = _state.Depth + 1 };
        AddElement(target, node);
        _state = _state with { Depth = _state.Depth - 1 };
    }

    /// <summary>Adds the element a tag stands for.</summary>
    /// <param name="target">Where the element goes.</param>
    /// <param name="node">The tag.</param>
    private void AddElement(InlineCollection target, BbCodeNode node)
    {
        if (CreateSpan(node) is { } span)
        {
            AddChildren(span.Inlines, node.Children);
            target.Add(span);
            return;
        }

        if (Blocks.TryGetValue(node.Name, out var createBlock))
        {
            AddBlock(target, node, createBlock);
            return;
        }

        AddSimpleNode(target, node);
    }

    /// <summary>Adds the element of a block tag that no other block holds.</summary>
    /// <param name="target">Where the element goes.</param>
    /// <param name="node">The tag.</param>
    /// <param name="createBlock">Creates the element.</param>
    private void AddBlock(InlineCollection target, BbCodeNode node, Func<BbCodeRenderer, BbCodeNode, UIElement> createBlock)
    {
        // Content inside a block that holds further blocks goes through AddBlockToFlow, which limits their depth.
        _state = _state with { BlockDepth = _state.BlockDepth + 1 };
        target.Add(new InlineUIContainer { Child = createBlock(this, node) });
        _state = _state with { BlockDepth = _state.BlockDepth - 1 };
    }

    /// <summary>Adds a line break, a link, literal text, or a tag that has no look of its own.</summary>
    /// <param name="target">The target inline collection.</param>
    /// <param name="node">The node.</param>
    private void AddSimpleNode(InlineCollection target, BbCodeNode node)
    {
        switch (node.Name)
        {
            case "br":
            {
                target.Add(new LineBreak());
                return;
            }

            case "noparse":
            {
                target.Add(new Run { Text = node.GetText() });
                return;
            }

            case "url" or "link" or "email" or "mail":
            {
                AddHyperlink(target, node);
                return;
            }

            case "*" or "li" or "row" or "tr" or "td" or "th":
            {
                AddChildren(target, node.Children);
                return;
            }

            default:
            {
                target.Add(new Run { Text = node.RawOpeningTag });
                AddChildren(target, node.Children);
                target.Add(new Run { Text = $"[/{node.Name}]" });
                return;
            }
        }
    }

    /// <summary>Renders a link. An address that is not allowed leaves only the content of the link.</summary>
    /// <param name="target">The target inline collection.</param>
    /// <param name="node">The link node.</param>
    private void AddHyperlink(InlineCollection target, BbCodeNode node)
    {
        var address = BbCodeRenderHelpers.GetLinkAddress(node);
        if (!BbCodeTags.TryCreateAllowedUri(address, out var uri))
        {
            AddChildren(target, node.Children);
            return;
        }

        var content = node.Children.Count == 0 ? new List<BbCodeNode> { new(address) } : node.Children;
        if (_state.AreLinksOff)
        {
            Span span = new() { Foreground = _source.LinkForeground };
            AddChildren(span.Inlines, content);
            target.Add(span);
            return;
        }

        _state = _state with { AreLinksOff = true };
        target.Add(HasBlock(content) ? new InlineUIContainer { Child = CreateBlockLink(content, uri) } : CreateTextLink(content, uri));
        _state = _state with { AreLinksOff = false };
    }

    /// <summary>Creates a link that holds only text.</summary>
    /// <param name="content">The content of the link.</param>
    /// <param name="uri">The address.</param>
    /// <returns>The link.</returns>
    private Hyperlink CreateTextLink(IEnumerable<BbCodeNode> content, Uri uri)
    {
        Hyperlink hyperlink = new() { Foreground = _source.LinkForeground };
        hyperlink.Click += (_, _) => _source.Follow(uri);
        AddChildren(hyperlink.Inlines, content);
        return hyperlink;
    }

    /// <summary>Creates a link that holds a picture or another block.</summary>
    /// <param name="content">The content of the link.</param>
    /// <param name="uri">The address.</param>
    /// <returns>The link.</returns>
    private Microsoft.UI.Xaml.Controls.HyperlinkButton CreateBlockLink(IEnumerable<BbCodeNode> content, Uri uri)
    {
        var text = CreateContent(content, new() { Foreground = _source.LinkForeground, IsSelectionOff = true });
        Microsoft.UI.Xaml.Controls.HyperlinkButton button = new() { Padding = default, Content = text };
        button.Click += (_, _) => _source.Follow(uri);
        return button;
    }

    /// <summary>
    /// Creates the element that shows child nodes: one text element, or a stack of text elements and blocks when the nodes
    /// hold a block. WinUI takes twice as long to remove text nested in text for each level, so blocks are never nested so.
    /// </summary>
    /// <param name="nodes">The child nodes.</param>
    /// <param name="look">The look of the text.</param>
    /// <param name="inset">The horizontal space that the caller puts around the element.</param>
    /// <returns>The element.</returns>
    private FrameworkElement CreateContent(IEnumerable<BbCodeNode> nodes, in BbCodeTextLook look = default, double inset = 0D)
    {
        _state = _state with { Inset = _state.Inset + inset };
        FrameworkElement content;
        if (HasBlock(nodes))
        {
            var flowLook = look;
            BbCodeFlow flow = new(() => CreateRichText(flowLook));
            AddToFlow(flow, nodes, look);
            content = flow.Panel;
        }
        else
        {
            var text = CreateRichText(look);
            AddChildren(((Paragraph)text.Blocks[0]).Inlines, nodes);
            content = text;
        }

        _state = _state with { Inset = _state.Inset - inset };
        return content;
    }

    /// <summary>Creates a text element with one empty paragraph.</summary>
    /// <param name="look">The look of the text.</param>
    /// <returns>The text element.</returns>
    private RichTextBlock CreateRichText(in BbCodeTextLook look)
    {
        RichTextBlock text = new()
        {
            Style = FindStyle("BBCodeBlockRichTextStyle"),
            FontFamily = _fontFamily,
            FontSize = look.FontSize ?? _fontSize,
            IsTextSelectionEnabled = !look.IsSelectionOff && _source.IsTextSelectionEnabled,
        };
        if (look.FontWeight is { } weight)
        {
            text.FontWeight = weight;
        }

        if (look.Foreground is { } foreground)
        {
            text.Foreground = foreground;
        }

        if (look.Alignment is { } alignment)
        {
            text.TextAlignment = alignment;
        }

        text.Blocks.Add(new Paragraph());
        return text;
    }

    /// <summary>Adds child nodes to a stack of text and blocks.</summary>
    /// <param name="flow">The stack.</param>
    /// <param name="nodes">The child nodes.</param>
    /// <param name="look">The look of the text.</param>
    private void AddToFlow(BbCodeFlow flow, IEnumerable<BbCodeNode> nodes, in BbCodeTextLook look)
    {
        foreach (var node in nodes)
        {
            // A node without a block inside goes into the text as it is.
            if (node.IsText || _state.Depth >= MaximumFormattingDepth || !(Blocks.ContainsKey(node.Name) || HasBlock(node.Children)))
            {
                AddNode(flow.GetInlines(), node);
                continue;
            }

            _state = _state with { Depth = _state.Depth + 1 };
            AddElementToFlow(flow, node, look);
            _state = _state with { Depth = _state.Depth - 1 };
        }
    }

    /// <summary>Adds a tag that is a block, or holds one, to a stack of text and blocks.</summary>
    /// <param name="flow">The stack.</param>
    /// <param name="node">The tag.</param>
    /// <param name="look">The look of the text.</param>
    private void AddElementToFlow(BbCodeFlow flow, BbCodeNode node, in BbCodeTextLook look)
    {
        if (CreateSpan(node) is not null)
        {
            AddFormattedToFlow(flow, () => CreateSpan(node)!, node.Children, look);
            return;
        }

        if (Blocks.TryGetValue(node.Name, out var createBlock))
        {
            AddBlockToFlow(flow, node, createBlock, look);
            return;
        }

        AddSimpleNodeToFlow(flow, node, look);
    }

    /// <summary>Adds a link, or a tag that has no look of its own and holds a block, to a stack of text and blocks.</summary>
    /// <param name="flow">The stack.</param>
    /// <param name="node">The tag.</param>
    /// <param name="look">The look of the text.</param>
    private void AddSimpleNodeToFlow(BbCodeFlow flow, BbCodeNode node, in BbCodeTextLook look)
    {
        switch (node.Name)
        {
            case "url" or "link" or "email" or "mail":
            {
                AddHyperlinkToFlow(flow, node, look);
                return;
            }

            case "*" or "li" or "row" or "tr" or "td" or "th":
            {
                AddToFlow(flow, node.Children, look);
                return;
            }

            default:
            {
                flow.GetInlines().Add(new Run { Text = node.RawOpeningTag });
                AddToFlow(flow, node.Children, look);
                flow.GetInlines().Add(new Run { Text = $"[/{node.Name}]" });
                return;
            }
        }
    }

    /// <summary>Adds the element of a block tag to a stack of text and blocks, or the text of one that is nested too deep.</summary>
    /// <param name="flow">The stack.</param>
    /// <param name="node">The tag.</param>
    /// <param name="createBlock">Creates the element.</param>
    /// <param name="look">The look of the text.</param>
    private void AddBlockToFlow(BbCodeFlow flow, BbCodeNode node, Func<BbCodeRenderer, BbCodeNode, FrameworkElement> createBlock, in BbCodeTextLook look)
    {
        if (_state.BlockDepth >= MaximumBlockDepth)
        {
            flow.GetInlines().Add(new Run { Text = node.GetText() });
            return;
        }

        _state = _state with { BlockDepth = _state.BlockDepth + 1 };
        var block = createBlock(this, node);
        _state = _state with { BlockDepth = _state.BlockDepth - 1 };
        block.HorizontalAlignment = ToHorizontalAlignment(look.Alignment);
        flow.AddBlock(block);
    }

    /// <summary>Adds the content of a tag with a look of its own to a stack of text and blocks.</summary>
    /// <param name="flow">The stack.</param>
    /// <param name="createSpan">Creates a span with the look.</param>
    /// <param name="nodes">The content.</param>
    /// <param name="look">The look of the text.</param>
    private void AddFormattedToFlow(BbCodeFlow flow, Func<Span> createSpan, IEnumerable<BbCodeNode> nodes, in BbCodeTextLook look)
    {
        flow.Push(createSpan);
        AddToFlow(flow, nodes, look);
        flow.Pop();
    }

    /// <summary>Adds a link that holds a block to a stack of text and blocks.</summary>
    /// <param name="flow">The stack.</param>
    /// <param name="node">The link node.</param>
    /// <param name="look">The look of the text.</param>
    private void AddHyperlinkToFlow(BbCodeFlow flow, BbCodeNode node, in BbCodeTextLook look)
    {
        if (!BbCodeTags.TryCreateAllowedUri(BbCodeRenderHelpers.GetLinkAddress(node), out var uri))
        {
            AddToFlow(flow, node.Children, look);
            return;
        }

        if (_state.AreLinksOff)
        {
            AddFormattedToFlow(flow, () => new Span { Foreground = _source.LinkForeground }, node.Children, look);
            return;
        }

        _state = _state with { AreLinksOff = true };
        var link = CreateBlockLink(node.Children, uri);
        _state = _state with { AreLinksOff = false };
        link.HorizontalAlignment = ToHorizontalAlignment(look.Alignment);
        flow.AddBlock(link);
    }

    /// <summary>Creates a text element that shows literal text.</summary>
    /// <param name="text">The text.</param>
    /// <param name="styleName">The resource key of the style.</param>
    /// <returns>The text element.</returns>
    private NativeTextBlock CreateText(string text, string styleName = "BBCodeBlockTextStyle") =>
        new() { Style = FindStyle(styleName), FontFamily = _fontFamily, FontSize = _fontSize, Text = text };

    /// <summary>Finds a style of the control library.</summary>
    /// <param name="styleResourceName">The name of the XAML style resource.</param>
    /// <returns>The style, or null when an application removed it.</returns>
    private Style? FindStyle(string styleResourceName) => ThemeResources.Find(_source, styleResourceName) as Style;
}
