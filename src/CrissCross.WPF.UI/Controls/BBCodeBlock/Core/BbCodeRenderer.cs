// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Documents;

using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls.BBCode;
#else
namespace CrissCross.WPF.UI.Controls.BBCode;
#endif

/// <summary>Creates WPF inline content from a parsed BBCode document.</summary>
internal sealed partial class BbCodeRenderer
{
    /// <summary>The shared corner radius for generated content.</summary>
    private const double GeneratedCornerRadius = 4D;

    /// <summary>The outer table spacing.</summary>
    private const double TableSpacing = 4D;

    /// <summary>The horizontal table-cell padding.</summary>
    private const double TableCellHorizontalPadding = 8D;

    /// <summary>The vertical table-cell padding.</summary>
    private const double TableCellVerticalPadding = 5D;

    /// <summary>How many spans are filled while inside one another before one is filled by itself.</summary>
    private const int SpansPerRun = 32;

    /// <summary>The control that owns rendered inline content.</summary>
    private readonly BBCodeBlock _source;

    /// <summary>The limits on this rendering.</summary>
    private readonly ControlResourceLimits _limits;

    /// <summary>Where the content being added stands in the document.</summary>
    private BbCodeRendererState _state;

    /// <summary>Initializes a new instance of the <see cref="BbCodeRenderer"/> class.</summary>
    /// <param name="source">The owning control.</param>
    /// <param name="limits">The limits on this rendering.</param>
    /// <exception cref="ArgumentNullException">Thrown when <c>source</c> is <see langword="null"/>.</exception>
    internal BbCodeRenderer(BBCodeBlock source, ControlResourceLimits limits)
    {
        _source = source ?? throw new ArgumentNullException(nameof(source));
        _limits = limits;
    }

    /// <summary>Adds the words of nodes without their formatting, when there is no stack left to nest them.</summary>
    /// <param name="target">The target inline collection.</param>
    /// <param name="nodes">The nodes.</param>
    /// <param name="hasRoom">Whether there is stack left to nest.</param>
    /// <returns>True when the words were added.</returns>
    internal static bool TryAddAsText(InlineCollection target, IEnumerable<BbCodeNode> nodes, bool hasRoom)
    {
        if (hasRoom)
        {
            return false;
        }

        foreach (var node in nodes)
        {
            target.Add(new Run(node.GetText()));
        }

        return true;
    }

    /// <summary>Renders a parsed document.</summary>
    /// <param name="root">The document root.</param>
    /// <returns>The rendered span.</returns>
    internal Span Render(BbCodeNode root)
    {
        var span = new Span();
        AddChildren(span.Inlines, root.Children);
        return span;
    }

    /// <summary>Adds an inline element and reports the node as handled.</summary>
    /// <param name="target">The target inline collection.</param>
    /// <param name="inline">The inline element.</param>
    /// <returns><see langword="true"/>.</returns>
    private bool AddInlineAndReturnTrue(InlineCollection target, Inline inline)
    {
        _ = _source;
        target.Add(inline);
        return true;
    }

    /// <summary>Adds rendered child nodes to an inline collection.</summary>
    /// <param name="target">The target inline collection.</param>
    /// <param name="nodes">The child nodes.</param>
    private void AddChildren(InlineCollection target, IEnumerable<BbCodeNode> nodes)
    {
        // A raised depth limit must end in plain text, not in a stack overflow.
        if (TryAddAsText(target, nodes, BbStack.HasRoom()))
        {
            return;
        }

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
            target.Add(new Run(node.Text!));
            return;
        }

        if (TryAddFormatting(target, node))
        {
            return;
        }

        if (TryAddInlineElement(target, node))
        {
            return;
        }

        if (TryAddDocumentBlock(target, node))
        {
            return;
        }

        if (TryAddLayoutBlock(target, node))
        {
            return;
        }

        if (TryAddHeading(target, node))
        {
            return;
        }

        if (TryAddMediaBlock(target, node))
        {
            return;
        }

        if (TryAddTransparentNode(target, node))
        {
            return;
        }

        AddUnknown(target, node);
    }

    /// <summary>Attempts to render a formatting node.</summary>
    /// <param name="target">The target inline collection.</param>
    /// <param name="node">The formatting node.</param>
    /// <returns><see langword="true"/> when the node was handled.</returns>
    private bool TryAddFormatting(InlineCollection target, BbCodeNode node) =>
        node.Name switch
        {
            "b" or "strong" => AddStyledSpanAndReturnTrue(target, node, static span => span.FontWeight = FontWeights.Bold),
            "i" or "em" => AddStyledSpanAndReturnTrue(target, node, static span => span.FontStyle = FontStyles.Italic),
            "u" or "ins" => AddStyledSpanAndReturnTrue(target, node, static span => span.TextDecorations = TextDecorations.Underline),
            "s" or "strike" or "del" => AddStyledSpanAndReturnTrue(target, node, static span => span.TextDecorations = TextDecorations.Strikethrough),
            "sup" => AddStyledSpanAndReturnTrue(target, node, static span => span.BaselineAlignment = BaselineAlignment.Superscript),
            "sub" => AddStyledSpanAndReturnTrue(target, node, static span => span.BaselineAlignment = BaselineAlignment.Subscript),
            _ => TryAddParameterizedFormatting(target, node),
        };

    /// <summary>Attempts to render formatting that accepts a parameter.</summary>
    /// <param name="target">The target inline collection.</param>
    /// <param name="node">The formatting node.</param>
    /// <returns><see langword="true"/> when the node was handled.</returns>
    private bool TryAddParameterizedFormatting(InlineCollection target, BbCodeNode node) =>
        node.Name switch
        {
            "color" => AddStyledSpanAndReturnTrue(target, node, span => BbCodeRenderHelpers.ApplyColor(span, node.Value)),
            "font" => AddStyledSpanAndReturnTrue(target, node, span => BbCodeRenderHelpers.ApplyFont(span, node.Value)),
            "size" => AddStyledSpanAndReturnTrue(target, node, span => BbCodeRenderHelpers.ApplySize(span, node.Value)),
            "style" => AddStyledSpanAndReturnTrue(target, node, span => BbCodeRenderHelpers.ApplyStyle(span, node)),
            _ => false,
        };

    /// <summary>Attempts to render an inline or inline-hosted node.</summary>
    /// <param name="target">The target inline collection.</param>
    /// <param name="node">The node.</param>
    /// <returns><see langword="true"/> when the node was handled.</returns>
    private bool TryAddInlineElement(InlineCollection target, BbCodeNode node) =>
        node.Name switch
        {
            "br" => AddInlineAndReturnTrue(target, new LineBreak()),
            "hr" or "line" => AddInlineAndReturnTrue(target, CreateSeparator()),
            "url" or "link" or "email" or "mail" => AddHyperlinkAndReturnTrue(target, node),
            "img" or "image" => AddInlineAndReturnTrue(target, CreateImage(node)),
            "quote" or "q" => AddInlineAndReturnTrue(target, CreateQuote(node)),
            "spoiler" or "spoil" or "hide" => AddInlineAndReturnTrue(target, CreateSpoiler(node)),
            "blur" => AddInlineAndReturnTrue(target, CreateBlur(node)),
            "noparse" => AddInlineAndReturnTrue(target, new Run(node.GetText())),
            _ => false,
        };

    /// <summary>Attempts to render a block-like node.</summary>
    /// <param name="target">The target inline collection.</param>
    /// <param name="node">The node.</param>
    /// <returns><see langword="true"/> when the node was handled.</returns>
    private bool TryAddDocumentBlock(InlineCollection target, BbCodeNode node) =>
        node.Name switch
        {
            "code" or "c" or "pre" or "nfo" => AddInlineAndReturnTrue(target, CreateCode(node)),
            "ul" or "ol" or "list" => AddInlineAndReturnTrue(target, CreateList(node)),
            "table" => AddInlineAndReturnTrue(target, CreateTable(node)),
            "pipes" => AddInlineAndReturnTrue(target, CreatePipeTable(node)),
            _ => false,
        };

    /// <summary>Attempts to render alignment and paragraph blocks.</summary>
    /// <param name="target">The target inline collection.</param>
    /// <param name="node">The node.</param>
    /// <returns><see langword="true"/> when the node was handled.</returns>
    private bool TryAddLayoutBlock(InlineCollection target, BbCodeNode node)
    {
        if (node.Name is "left" or "center" or "right" or "justify" or "align")
        {
            target.Add(CreateAlignedBlock(node));
            return true;
        }

        if (node.Name is not ("p" or "paragraph"))
        {
            return false;
        }

        target.Add(CreateParagraph(node));
        return true;
    }

    /// <summary>Attempts to render a heading.</summary>
    /// <param name="target">The target inline collection.</param>
    /// <param name="node">The node.</param>
    /// <returns><see langword="true"/> when the node was handled.</returns>
    private bool TryAddHeading(InlineCollection target, BbCodeNode node)
    {
        if (node.Name is not ("h1" or "h2" or "h3" or "h4" or "h5" or "h6" or "header" or "heading"))
        {
            return false;
        }

        target.Add(CreateHeading(node));
        return true;
    }

    /// <summary>Attempts to render ratings and media links.</summary>
    /// <param name="target">The target inline collection.</param>
    /// <param name="node">The node.</param>
    /// <returns><see langword="true"/> when the node was handled.</returns>
    private bool TryAddMediaBlock(InlineCollection target, BbCodeNode node)
    {
        if (node.Name is "rate" or "rating")
        {
            target.Add(CreateRating(node));
            return true;
        }

        if (node.Name is not ("youtube" or "gvideo" or "video" or "bbvideo"))
        {
            return false;
        }

        target.Add(CreateMediaLink(node));
        return true;
    }

    /// <summary>Renders structural nodes that are transparent outside their parent control.</summary>
    /// <param name="target">The target inline collection.</param>
    /// <param name="node">The node.</param>
    /// <returns><see langword="true"/> when the node was handled.</returns>
    private bool TryAddTransparentNode(InlineCollection target, BbCodeNode node)
    {
        if (node.Name is not ("*" or "li" or "row" or "tr" or "td" or "th"))
        {
            return false;
        }

        AddChildren(target, node.Children);
        return true;
    }

    /// <summary>Renders a styled inline span and reports the node as handled.</summary>
    /// <param name="target">The target inline collection.</param>
    /// <param name="node">The source node.</param>
    /// <param name="configure">The style operation.</param>
    /// <returns><see langword="true"/>.</returns>
    private bool AddStyledSpanAndReturnTrue(InlineCollection target, BbCodeNode node, Action<Span> configure)
    {
        AddStyledSpan(target, node, configure);
        return true;
    }

    /// <summary>Renders a hyperlink and reports the node as handled.</summary>
    /// <param name="target">The target inline collection.</param>
    /// <param name="node">The link node.</param>
    /// <returns><see langword="true"/>.</returns>
    private bool AddHyperlinkAndReturnTrue(InlineCollection target, BbCodeNode node)
    {
        AddHyperlink(target, node);
        return true;
    }

    /// <summary>Renders a styled inline span.</summary>
    /// <param name="target">The target inline collection.</param>
    /// <param name="node">The source node.</param>
    /// <param name="configure">The style operation.</param>
    private void AddStyledSpan(InlineCollection target, BbCodeNode node, Action<Span> configure)
    {
        var span = new Span();
        configure(span);

        // WPF moves the whole content of an element that is added after it is filled, and walks up every parent of one that
        // is added first. Adding first, in short runs that are each added filled, keeps both short.
        var outside = _state;
        _state = outside with { SpanDepth = outside.SpanDepth + 1 };
        var startsRun = _state.SpanDepth % SpansPerRun == 0;
        if (!startsRun)
        {
            target.Add(span);
        }

        AddChildren(span.Inlines, node.Children);
        if (startsRun)
        {
            target.Add(span);
        }

        _state = outside;
    }

    /// <summary>Renders a safe hyperlink.</summary>
    /// <param name="target">The target inline collection.</param>
    /// <param name="node">The link node.</param>
    private void AddHyperlink(InlineCollection target, BbCodeNode node)
    {
        var address = BbCodeTags.LinkAddress(node.Name, node.Value ?? node.GetText());

        // WPF refuses a link inside a link, so the inner one shows as its content.
        if (_state.IsInLink || !BbCodeTags.TryCreateAllowedUri(address, out var uri))
        {
            AddChildren(target, node.Children);
            return;
        }

        Hyperlink hyperlink = new() { NavigateUri = uri };
        hyperlink.SetResourceReference(TextElement.ForegroundProperty, "HyperlinkButtonForeground");
        var outside = _state;
        _state = outside with { IsInLink = true };
        AddChildren(hyperlink.Inlines, node.Children);
        _state = outside;
        if (hyperlink.Inlines.Count == 0)
        {
            hyperlink.Inlines.Add(address);
        }

        target.Add(hyperlink);
    }

    /// <summary>Creates a themed text block containing rendered child nodes.</summary>
    /// <param name="nodes">The child nodes.</param>
    /// <returns>The text block.</returns>
    private TextBlock CreateTextBlock(IEnumerable<BbCodeNode> nodes)
    {
        var textBlock = CreateThemedTextBlock();

        // A text block of its own may hold links, also when it sits inside one.
        var outside = _state;
        _state = outside with { IsInLink = false };
        AddChildren(textBlock.Inlines, nodes);
        _state = outside;
        return textBlock;
    }

    /// <summary>Creates a text block linked to the current CrissCross theme.</summary>
    /// <returns>The themed text block.</returns>
    private TextBlock CreateThemedTextBlock()
    {
        TextBlock textBlock = new() { FontFamily = _source.FontFamily, FontSize = _source.FontSize, TextWrapping = TextWrapping.Wrap, };
        textBlock.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorPrimaryBrush");
        return textBlock;
    }

    /// <summary>Creates a border linked to CrissCross theme resources.</summary>
    /// <param name="backgroundKey">The background brush resource key.</param>
    /// <returns>The themed border.</returns>
    private Border CreateThemedBorder(string backgroundKey)
    {
        Border border = new() { BorderThickness = new(1D), CornerRadius = new(GeneratedCornerRadius), FlowDirection = _source.FlowDirection, };
        border.SetResourceReference(Border.BackgroundProperty, backgroundKey);
        border.SetResourceReference(Border.BorderBrushProperty, "ControlStrokeColorDefaultBrush");
        return border;
    }

    /// <summary>Creates a themed grid from table rows.</summary>
    /// <param name="rows">The table rows.</param>
    /// <returns>The table grid.</returns>
    private Grid CreateTableGrid(List<IReadOnlyList<BbCodeNode>> rows)
    {
        Grid grid = new() { Margin = new(0D, TableSpacing, 0D, TableSpacing) };
        var columnCount = 0;
        foreach (var row in rows)
        {
            if (row.Count > columnCount)
            {
                columnCount = row.Count;
            }
        }

        for (var column = 0; column < columnCount; column++)
        {
            grid.ColumnDefinitions.Add(new() { Width = GridLength.Auto });
        }

        AddTableRows(grid, rows);

        return grid;
    }

    /// <summary>Adds the table cell controls to a themed table grid.</summary>
    /// <param name="grid">The target grid.</param>
    /// <param name="rows">The table rows.</param>
    private void AddTableRows(Grid grid, List<IReadOnlyList<BbCodeNode>> rows)
    {
        for (var rowIndex = 0; rowIndex < rows.Count; rowIndex++)
        {
            grid.RowDefinitions.Add(new() { Height = GridLength.Auto });
            AddTableRow(grid, rows[rowIndex], rowIndex);
        }
    }

    /// <summary>Adds a single table row to the grid.</summary>
    /// <param name="grid">The target grid.</param>
    /// <param name="row">The table row.</param>
    /// <param name="rowIndex">The row index.</param>
    private void AddTableRow(Grid grid, IReadOnlyList<BbCodeNode> row, int rowIndex)
    {
        for (var columnIndex = 0; columnIndex < row.Count; columnIndex++)
        {
            var cellNode = row[columnIndex];
            var border = CreateTableCell(cellNode);
            Grid.SetRow(border, rowIndex);
            Grid.SetColumn(border, columnIndex);
            _ = grid.Children.Add(border);
        }
    }

    /// <summary>Creates a themed table cell.</summary>
    /// <param name="cellNode">The cell node.</param>
    /// <returns>The table cell border.</returns>
    private Border CreateTableCell(BbCodeNode cellNode)
    {
        var isHeader = cellNode.Name == "th";
        var border = CreateThemedBorder(isHeader ? "ControlFillColorDefaultBrush" : "CardBackgroundFillColorDefaultBrush");
        border.CornerRadius = default;
        border.Padding = new(TableCellHorizontalPadding, TableCellVerticalPadding, TableCellHorizontalPadding, TableCellVerticalPadding);
        var cell = CreateTextBlock(cellNode.Children.Count > 0 ? cellNode.Children : [cellNode]);
        cell.FontWeight = isHeader ? FontWeights.SemiBold : FontWeights.Normal;
        border.Child = cell;
        return border;
    }

    /// <summary>Preserves an unknown tag literally.</summary>
    /// <param name="target">The target inline collection.</param>
    /// <param name="node">The unknown node.</param>
    private void AddUnknown(InlineCollection target, BbCodeNode node)
    {
        target.Add(new Run(node.RawOpeningTag));
        AddChildren(target, node.Children);
        target.Add(new Run($"[/{node.Name}]"));
    }
}
