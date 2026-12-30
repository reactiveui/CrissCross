// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;
using Windows.UI.Text;
using NativeBorder = Microsoft.UI.Xaml.Controls.Border;
using NativeExpander = Microsoft.UI.Xaml.Controls.Expander;
using NativeGrid = Microsoft.UI.Xaml.Controls.Grid;
using NativeRichTextBlock = Microsoft.UI.Xaml.Controls.RichTextBlock;
using NativeStackPanel = Microsoft.UI.Xaml.Controls.StackPanel;
using NativeTextBlock = Microsoft.UI.Xaml.Controls.TextBlock;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Controls.BBCode;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Controls.BBCode;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the content that <see cref="BbCodeRenderer"/> creates for BBCode markup.</summary>
public sealed class BbCodeRendererPropertyTests
{
    /// <summary>The number of generated documents, each of which creates elements.</summary>
    private const int Cases = 60;

    /// <summary>The most items, rows or columns.</summary>
    private const int Most = 4;

    /// <summary>The copies behind blurred text and the text itself.</summary>
    private const int BlurLayers = 17;

    /// <summary>The font size of the content.</summary>
    private const double FontSize = 14D;

    /// <summary>The longest time to show and remove one document. A doubling of cost for each level passes it at 30 levels.</summary>
    private static readonly TimeSpan ShowTimeout = TimeSpan.FromSeconds(20);

    /// <summary>Generates words that hold no markup.</summary>
    private static readonly Gen<string> Words = Gen.Char['a', 'z'].Array[1, 12].Select(static characters => new string(characters));

    /// <summary>A formatting tag gives a span with its look around the text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_FormatsTheTextOfATag() =>
        await Assert.That(static () => Words.Sample(
                static word =>
                {
                    var bold = (Span)Render($"[b]{word}[/b]");
                    var italic = (Span)Render($"[i]{word}[/i]");
                    var underline = (Span)Render($"[u]{word}[/u]");
                    var strike = (Span)Render($"[s]{word}[/s]");
                    return bold.FontWeight.Weight == FontWeights.Bold.Weight
                        && italic.FontStyle == FontStyle.Italic
                        && underline.TextDecorations == TextDecorations.Underline
                        && strike.TextDecorations == TextDecorations.Strikethrough
                        && TextOf(bold) == word
                        && ((Run)Render(word)).Text == word
                        && Render("[br]") is LineBreak;
                },
                iter: Cases,
                threads: 1)).ThrowsNothing();

    /// <summary>An allowed address gives a link; any other leaves only the content.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_LinksOnlyAllowedAddresses() =>
        await Assert.That(static () => Words.Sample(
                static word => Render($"[url=https://example.com/{word}]{word}[/url]") is Hyperlink link
                    && TextOf(link) == word
                    && Render($"[url=javascript:{word}]{word}[/url]") is Run { Text: var text } && text == word,
                iter: Cases,
                threads: 1)).ThrowsNothing();

    /// <summary>A list has a row for each item and a table a cell for each entry.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_CreatesARowForEachItem() =>
        await Assert.That(static () => Gen.Select(Gen.Int[1, Most], Gen.Int[1, Most], Words, Drawn.Of).Sample(
                static (rows, columns, word) =>
                {
                    var items = string.Concat(Enumerable.Repeat($"[li]{word}[/li]", rows));
                    var cells = string.Concat(Enumerable.Repeat($"[td]{word}[/td]", columns));
                    var list = (NativeStackPanel)Block($"[ul]{items}[/ul]");
                    var table = (NativeGrid)Block($"[table]{string.Concat(Enumerable.Repeat($"[tr]{cells}[/tr]", rows))}[/table]");
                    return list.Children.Count == rows
                        && table.RowDefinitions.Count == rows
                        && table.ColumnDefinitions.Count == columns
                        && table.Children.Count == rows * columns;
                },
                iter: Cases,
                threads: 1)).ThrowsNothing();

    /// <summary>Each block tag gives its own element, holding the text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_CreatesTheElementOfABlockTag() =>
        await Assert.That(static () => Gen.Select(Words, Gen.Int[1, Most], Drawn.Of).Sample(
                static (word, level) =>
                {
                    var spoiler = (NativeExpander)Block($"[spoiler]{word}[/spoiler]");
                    var code = (NativeBorder)Block($"[code]{word}[/code]");
                    var quote = (NativeBorder)Block($"[quote={word}]{word}[/quote]");
                    var heading = (NativeRichTextBlock)Block($"[h{level}]{word}[/h{level}]");
                    var center = (NativeRichTextBlock)Block($"[center]{word}[/center]");
                    return Equals(spoiler.Header, "Spoiler")
                        && !spoiler.IsExpanded
                        && ((NativeTextBlock)code.Child).Text == word
                        && ((NativeStackPanel)quote.Child).Children.Count == 2
                        && heading.Blocks.Count == 1
                        && center.TextAlignment == TextAlignment.Center
                        && Block("[hr]") is Microsoft.UI.Xaml.Shapes.Rectangle
                        && Block($"[p]{word}[/p]") is NativeRichTextBlock;
                },
                iter: Cases,
                threads: 1)).ThrowsNothing();

    /// <summary>Blurred text is copied once; blur inside blur is not copied again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_CopiesBlurredTextOnlyOnce()
    {
        var grid = (NativeGrid)Block("[blur][blur]text[/blur][/blur]");
        var content = (NativeStackPanel)grid.Children[^1];
        await Assert.That(new BlurCounts(grid.Children.Count, ((NativeGrid)content.Children[0]).Children.Count)).IsEqualTo(new (BlurLayers, 1));
    }

    /// <summary>A link inside a link shows as the content of the inner one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_DoesNotNestLinks()
    {
        var link = (Hyperlink)Render("[url=https://example.com/a][url=https://example.com/b]x[/url][/url]");
        var inner = (Span)link.Inlines[0];
        await Assert.That(($"{link.Inlines.Count} {inner is Hyperlink} {TextOf(inner)}")).IsEqualTo("1 False x");
    }

    /// <summary>A link with a picture inside another link builds one button, and the picture stays.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_OfALinkWithAPictureInALink_BuildsOneLink()
    {
        var button = (Microsoft.UI.Xaml.Controls.HyperlinkButton)Block("[url=https://example.com/a][url=https://example.com/b][img]ms-appx:///a.png[/img][/url][/url]");
        var panel = (NativeStackPanel)button.Content;
        await Assert.That(($"{panel.Children.Count} {panel.Children[0] is NativeStackPanel}")).IsEqualTo("1 True");
    }

    /// <summary>A block inside a block is a panel child, and the look around it applies to the text on both sides.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_OfABlockInABlock_StacksTheTextAroundIt()
    {
        var quote = (NativeBorder)Block("[quote][b]a[quote]c[/quote]d[/b][/quote]");
        var content = (NativeStackPanel)((NativeStackPanel)quote.Child).Children[0];
        static string Bold(UIElement element)
        {
            var span = (Span)((Paragraph)((NativeRichTextBlock)element).Blocks[0]).Inlines[0];
            return $"{span.FontWeight.Weight == FontWeights.Bold.Weight} {TextOf(span)}";
        }
        await Assert.That(($"{content.Children.Count} {Bold(content.Children[0])} {content.Children[1] is NativeBorder} {Bold(content.Children[2])}")).IsEqualTo("3 True a True True d");
    }

    /// <summary>A block that holds a block takes its alignment from the tag around it.</summary>
    /// <param name="tag">The alignment tag.</param>
    /// <param name="expected">Where the inner block lies.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("left", HorizontalAlignment.Stretch)]
    [Arguments("center", HorizontalAlignment.Center)]
    [Arguments("right", HorizontalAlignment.Right)]
    public async Task Render_OfABlockInAnAlignedBlock_AlignsIt(string tag, HorizontalAlignment expected) =>
        await Assert.That(((FrameworkElement)((NativeStackPanel)Block($"[{tag}][quote]a[/quote][/{tag}]")).Children[0]).HorizontalAlignment)
            .IsEqualTo(expected);

    /// <summary>Links and unknown tags that hold a block keep their content, and a link that is off keeps its color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_OfTagsAroundABlockInABlock_KeepsTheirContent()
    {
        static string Content(string markup)
        {
            var quote = (NativeBorder)Block($"[quote]{markup}[/quote]");
            var panel = (NativeStackPanel)((NativeStackPanel)quote.Child).Children[0];
            List<string> parts = [];
            foreach (var child in panel.Children)
            {
                parts.Add(child is NativeRichTextBlock text ? TextsOf(((Paragraph)text.Blocks[0]).Inlines) : child.GetType().Name);
            }

            return string.Join(',', parts);
        }
        await Assert.That(string.Join(
                '|',
                Content("[url=javascript:x][hr]a[/url]"),
                Content("[url=https://example.com/a][hr][/url]"),
                Content("[x][hr][/x]"),
                Content("[li][hr][/li]"))).IsEqualTo("Rectangle,a|HyperlinkButton|[x],Rectangle,[/x]|Rectangle");
    }

    /// <summary>Block tags are built to a fixed depth, and a deeper one shows as its text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_BuildsBlocksToAFixedDepth()
    {
        const int levels = BbCodeRenderer.MaximumBlockDepth + 1;
        var markup = $"{string.Concat(Enumerable.Repeat("[center]", levels))}deep{string.Concat(Enumerable.Repeat("[/center]", levels))}";
        var renderer = new BbCodeRenderer(new BBCodeBlock(), new FontFamily("Segoe UI"), FontSize);
        var root = new BbCodeParser(markup, new() { MaximumNestingDepth = levels }).Parse();
        var element = ((InlineUIContainer)renderer.Render(root).Inlines[0]).Child;
        var built = 0;
        while (element is NativeStackPanel panel)
        {
            built++;
            element = panel.Children[0];
        }

        await Assert.That(new BlockDepthAndText(built, TextsOf(((Paragraph)((NativeRichTextBlock)element).Blocks[0]).Inlines))).IsEqualTo(new (BbCodeRenderer.MaximumBlockDepth, "deep"));
    }

    /// <summary>
    /// At any depth and for any block tag, the content is shown and removed in a bounded time, and no text element is
    /// hosted inside the text of another hosted element. WinUI takes twice as long to remove each such level.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task Render_AtAnyDepth_ShowsAndRemovesTheContentInBoundedTime() =>
        await Assert.That(await UiProperty.EachAsync(
            Gen.Select(
                Gen.OneOf(
                    new TagPair("[quote]", "[/quote]"),
                    new TagPair("[spoiler]", "[/spoiler]"),
                    new TagPair("[list][*]", "[/list]"),
                    new TagPair("[table][tr][td]", "[/td][/tr][/table]"),
                    new TagPair("[center]", "[/center]"),
                    new TagPair("[h2]", "[/h2]"),
                    new TagPair("[b][quote]", "[/quote][/b]"),
                    new TagPair("[url=https://example.com/a][hr]", "[/url]")),
                Gen.Int[1, 48],
                static (pair, depth) => new NestedTag(pair, depth)),
            Cases,
            static async nested =>
            {
                var markup = $"{string.Concat(Enumerable.Repeat(nested.Pair.Open, nested.Depth))}deep{string.Concat(Enumerable.Repeat(nested.Pair.Close, nested.Depth))}";
                var block = new BBCodeBlock { ResourceLimits = new() { MaximumNestingDepth = int.MaxValue, MaximumTagLength = int.MaxValue } };
                var hosted = 0;
                var started = TimeProvider.System.GetTimestamp();
                block.BBCode = markup;
                await TestWindow.Show(block, () => hosted = HostedDepth(block.Inlines));
                return hosted <= 1 && TimeProvider.System.GetElapsedTime(started) < ShowTimeout;
            })).IsTrue();

    /// <summary>With the limits raised, very deep markup is formatted to a fixed depth and the rest shows as text.</summary>
    /// <param name="tag">The repeated tag.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("b")]
    [Arguments("quote")]
    [Arguments("list")]
    public async Task Render_OfVeryDeepMarkup_ShowsTheTextInAWindow(string tag)
    {
        const int Depth = 10_000;
        var shown = false;
        var markup = $"{string.Concat(Enumerable.Repeat($"[{tag}]", Depth))}deep{string.Concat(Enumerable.Repeat($"[/{tag}]", Depth))}";
        var block = new BBCodeBlock { ResourceLimits = new() { MaximumNestingDepth = int.MaxValue, MaximumTagLength = int.MaxValue } };
        block.BBCode = markup;
        await TestWindow.Show(block, () => shown = block.IsLoaded);

        await Assert.That(shown).IsTrue();
    }

    /// <summary>Renders markup that has one top level node.</summary>
    /// <param name="markup">The markup.</param>
    /// <returns>The inline.</returns>
    private static Inline Render(string markup)
    {
        var renderer = new BbCodeRenderer(new BBCodeBlock(), new FontFamily("Segoe UI"), FontSize);
        return renderer.Render(new BbCodeParser(markup, new()).Parse()).Inlines[0];
    }

    /// <summary>Renders markup of one block tag.</summary>
    /// <param name="markup">The markup.</param>
    /// <returns>The element.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static UIElement Block(string markup) => ((InlineUIContainer)Render(markup)).Child;

    /// <summary>Gets the text of the runs in a collection, spans included.</summary>
    /// <param name="inlines">The inlines.</param>
    /// <returns>The text.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string TextsOf(InlineCollection inlines)
    {
        System.Text.StringBuilder text = new();
        foreach (var inline in inlines)
        {
            _ = text.Append(inline switch
            {
                Run run => run.Text,
                Span span => TextsOf(span.Inlines),
                _ => string.Empty,
            });
        }

        return text.ToString();
    }

    /// <summary>Gets the most elements hosted in text that surround each other below an element.</summary>
    /// <param name="element">The element.</param>
    /// <returns>The number of hosting levels.</returns>
    private static int HostedDepth(object? element)
    {
        switch (element)
        {
            case NativeRichTextBlock text:
            {
                return HostedDepth(((Paragraph)text.Blocks[0]).Inlines);
            }

            case InlineCollection inlines:
            {
                var most = 0;
                foreach (var inline in inlines)
                {
                    var depth = inline switch
                    {
                        InlineUIContainer container => 1 + HostedDepth(container.Child),
                        Span span => HostedDepth(span.Inlines),
                        _ => 0,
                    };
                    most = Math.Max(most, depth);
                }

                return most;
            }

            case Microsoft.UI.Xaml.Controls.Panel panel:
            {
                var most = 0;
                foreach (var child in panel.Children)
                {
                    most = Math.Max(most, HostedDepth(child));
                }

                return most;
            }

            case NativeBorder border:
            {
                return HostedDepth(border.Child);
            }

            case Microsoft.UI.Xaml.Controls.ContentControl control:
            {
                return HostedDepth(control.Content);
            }

            default:
            {
                return 0;
            }
        }
    }

    /// <summary>Gets the text of a span that holds one run.</summary>
    /// <param name="span">The span.</param>
    /// <returns>The text.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string TextOf(Span span) => ((Run)span.Inlines[0]).Text;
}
