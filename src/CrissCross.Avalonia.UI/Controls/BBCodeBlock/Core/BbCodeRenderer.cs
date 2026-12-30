// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls.Documents;
using Avalonia.Layout;
using Avalonia.Media;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls.BBCode;
#else
namespace CrissCross.Avalonia.UI.Controls.BBCode;
#endif

/// <summary>Creates Avalonia inline content from a parsed BBCode document.</summary>
internal sealed class BbCodeRenderer
{
    /// <summary>The preferred monospaced font families for code formatting.</summary>
    private const string MonospaceFontFamily = "Consolas, Cascadia Mono, monospace";

    /// <summary>The marker style of items outside an ordered list.</summary>
    private const string BulletStyle = "disc";

    /// <summary>Configures spans for simple BBCode format tags.</summary>
    private static readonly Dictionary<string, Action<Span>> SimpleFormatters = new(comparer: StringComparer.Ordinal)
    {
        ["b"] = static span => span.FontWeight = FontWeight.Bold,
        ["strong"] = static span => span.FontWeight = FontWeight.Bold,
        ["i"] = static span => span.FontStyle = FontStyle.Italic,
        ["em"] = static span => span.FontStyle = FontStyle.Italic,
        ["u"] = static span => span.TextDecorations = TextDecorations.Underline,
        ["ins"] = static span => span.TextDecorations = TextDecorations.Underline,
        ["s"] = static span => span.TextDecorations = TextDecorations.Strikethrough,
        ["strike"] = static span => span.TextDecorations = TextDecorations.Strikethrough,
        ["del"] = static span => span.TextDecorations = TextDecorations.Strikethrough,
        ["code"] = static span => span.FontFamily = new(MonospaceFontFamily),
        ["c"] = static span => span.FontFamily = new(MonospaceFontFamily),
        ["pre"] = static span => span.FontFamily = new(MonospaceFontFamily),
        ["nfo"] = static span => span.FontFamily = new(MonospaceFontFamily),
    };

    /// <summary>The control that owns the rendered content.</summary>
    private readonly BBCodeBlock _source;

    /// <summary>The marker style of the list being drawn.</summary>
    private string _markerStyle = BulletStyle;

    /// <summary>The number of items drawn so far in the list.</summary>
    private int _itemNumber;

    /// <summary>Initializes a new instance of the <see cref="BbCodeRenderer"/> class.</summary>
    /// <param name="source">The owning control.</param>
    internal BbCodeRenderer(BBCodeBlock source) => _source = source;

    /// <summary>Renders a document root.</summary>
    /// <param name="root">The parsed document.</param>
    /// <returns>The rendered root span.</returns>
    internal Span Render(BbCodeNode root)
    {
        var span = new Span();
        AddChildren(span.Inlines, root.Children);
        return span;
    }

    /// <summary>Renders nodes into an inline collection.</summary>
    /// <param name="target">The output collection.</param>
    /// <param name="nodes">The source nodes.</param>
    private void AddChildren(InlineCollection target, IEnumerable<BbCodeNode> nodes)
    {
        // A "*" marker holds nothing: its item is what follows, up to the next item or the end of the list.
        var isItemOpen = false;
        foreach (var node in nodes)
        {
            if (isItemOpen && node.Name is "*" or "li")
            {
                target.Add(new LineBreak());
                isItemOpen = false;
            }

            AddNode(target, node);
            isItemOpen = node.Name == "*" || (isItemOpen && node.Text?.EndsWith('\n') != true);
        }

        if (!isItemOpen)
        {
            return;
        }

        target.Add(new LineBreak());
    }

    /// <summary>Renders one node.</summary>
    /// <param name="target">The output collection.</param>
    /// <param name="node">The source node.</param>
    private void AddNode(InlineCollection target, BbCodeNode node)
    {
        if (node.IsText)
        {
            target.Add(new Run(node.Text));
            return;
        }

        AddMarkupNode(target, node);
    }

    /// <summary>Renders a non-text node.</summary>
    /// <param name="target">The output collection.</param>
    /// <param name="node">The source node.</param>
    private void AddMarkupNode(InlineCollection target, BbCodeNode node)
    {
        if (TryAddSimpleFormatting(target, node) || TryAddParameterizedFormatting(target, node) || TryAddLayout(target, node))
        {
            return;
        }

        AddUnformattedMarkup(target, node);
    }

    /// <summary>Renders an unsupported or non-formatting markup node.</summary>
    /// <param name="target">The output collection.</param>
    /// <param name="node">The source node.</param>
    private void AddUnformattedMarkup(InlineCollection target, BbCodeNode node)
    {
        if (node.Name is "url" or "link" or "email" or "mail")
        {
            AddLink(target, node);
            return;
        }

        if (node.Name == "br")
        {
            target.Add(new LineBreak());
            return;
        }

        if (node.Name is "list" or "ul" or "ol")
        {
            AddList(target, node);
            return;
        }

        if (node.Name == "root")
        {
            AddChildren(target, node.Children);
            return;
        }

        AddLeafOrUnknown(target, node);
    }

    /// <summary>Renders a list, numbering its items in the list's own style.</summary>
    /// <param name="target">The output collection.</param>
    /// <param name="node">The list node.</param>
    private void AddList(InlineCollection target, BbCodeNode node)
    {
        var outerStyle = _markerStyle;
        var outerNumber = _itemNumber;
        _markerStyle = BbCodeTags.ListStyle(node.Name, node.Value);
        _itemNumber = 0;
        AddChildren(target, node.Children);
        _markerStyle = outerStyle;
        _itemNumber = outerNumber;
    }

    /// <summary>Renders a separator or literal text, or keeps unsupported markup visible.</summary>
    /// <param name="target">The output collection.</param>
    /// <param name="node">The source node.</param>
    private void AddLeafOrUnknown(InlineCollection target, BbCodeNode node)
    {
        if (node.Name is "hr" or "line")
        {
            target.Add(new Separator());
            return;
        }

        if (node.Name == "noparse")
        {
            target.Add(new Run(node.GetText()));
            return;
        }

        AddUnknown(target, node);
    }

    /// <summary>Adds basic style tags.</summary>
    /// <param name="target">The output collection.</param>
    /// <param name="node">The source node.</param>
    /// <returns>Whether the node was handled.</returns>
    private bool TryAddSimpleFormatting(InlineCollection target, BbCodeNode node)
    {
        if (!SimpleFormatters.TryGetValue(node.Name, out var configure))
        {
            return false;
        }

        AddStyledSpan(target, node, configure);
        return true;
    }

    /// <summary>Adds formatting tags with a value.</summary>
    /// <param name="target">The output collection.</param>
    /// <param name="node">The source node.</param>
    /// <returns>Whether the node was handled.</returns>
    private bool TryAddParameterizedFormatting(InlineCollection target, BbCodeNode node)
    {
        if (node.Name == "color")
        {
            AddColor(target, node);
            return true;
        }

        if (node.Name == "size")
        {
            AddSize(target, node);
            return true;
        }

        if (node.Name != "font")
        {
            return false;
        }

        AddFont(target, node);
        return true;
    }

    /// <summary>Adds simple layout tags.</summary>
    /// <param name="target">The output collection.</param>
    /// <param name="node">The source node.</param>
    /// <returns>Whether the node was handled.</returns>
    private bool TryAddLayout(InlineCollection target, BbCodeNode node)
    {
        if (node.Name is "p" or "paragraph")
        {
            target.Add(new LineBreak());
            AddChildren(target, node.Children);
            target.Add(new LineBreak());
            return true;
        }

        if (node.Name is not ("*" or "li"))
        {
            return false;
        }

        _itemNumber++;
        target.Add(new Run($"{BbCodeText.ListMarker(_markerStyle, _itemNumber)} "));
        if (node.Name == "*")
        {
            return true;
        }

        AddChildren(target, node.Children);
        target.Add(new LineBreak());
        return true;
    }

    /// <summary>Adds a span configured by the supplied operation.</summary>
    /// <param name="target">The output collection.</param>
    /// <param name="node">The source node.</param>
    /// <param name="configure">The span configuration.</param>
    private void AddStyledSpan(InlineCollection target, BbCodeNode node, Action<Span> configure)
    {
        var span = new Span();
        configure(span);
        AddChildren(span.Inlines, node.Children);
        target.Add(span);
    }

    /// <summary>Adds valid color formatting.</summary>
    /// <param name="target">The output collection.</param>
    /// <param name="node">The source node.</param>
    private void AddColor(InlineCollection target, BbCodeNode node)
    {
        if (Color.TryParse(node.Value, out var color))
        {
            AddStyledSpan(target, node, span => span.Foreground = new SolidColorBrush(color));
            return;
        }

        AddChildren(target, node.Children);
    }

    /// <summary>Adds valid font-size formatting.</summary>
    /// <param name="target">The output collection.</param>
    /// <param name="node">The source node.</param>
    private void AddSize(InlineCollection target, BbCodeNode node)
    {
        if (BbCodeText.TryParseFontSize(node.Value, out var size))
        {
            AddStyledSpan(target, node, span => span.FontSize = size);
            return;
        }

        AddChildren(target, node.Children);
    }

    /// <summary>Adds font-family formatting.</summary>
    /// <param name="target">The output collection.</param>
    /// <param name="node">The source node.</param>
    private void AddFont(InlineCollection target, BbCodeNode node)
    {
        if (string.IsNullOrWhiteSpace(node.Value))
        {
            AddChildren(target, node.Children);
            return;
        }

        AddStyledSpan(target, node, span => span.FontFamily = new(node.Value));
    }

    /// <summary>Adds a safe interactive link.</summary>
    /// <param name="target">The output collection.</param>
    /// <param name="node">The source node.</param>
    private void AddLink(InlineCollection target, BbCodeNode node)
    {
        var label = node.GetText();
        var address = BbCodeTags.LinkAddress(node.Name, node.Value ?? label);
        if (!BbCodeTags.TryCreateAllowedUri(address, out var uri))
        {
            AddChildren(target, node.Children);
            return;
        }

        var button = new Button
        {
            Background = Brushes.Transparent,
            BorderThickness = default,
            Content = string.IsNullOrWhiteSpace(label) ? address : label,
            HorizontalAlignment = HorizontalAlignment.Left,
            Padding = default,
        };
        button.Classes.Add("hyperlink");
        button.Click += (_, _) => _source.Navigate(uri);
        target.Add(button);
    }

    /// <summary>Preserves unsupported markup visibly.</summary>
    /// <param name="target">The output collection.</param>
    /// <param name="node">The source node.</param>
    private void AddUnknown(InlineCollection target, BbCodeNode node)
    {
        target.Add(new Run(node.RawOpeningTag));
        AddChildren(target, node.Children);
        target.Add(new Run($"[/{node.Name}]"));
    }
}
