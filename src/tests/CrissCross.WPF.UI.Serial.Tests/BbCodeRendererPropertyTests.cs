// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Effects;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Controls.BBCode;
using LibraryImage = CrissCross.Reactive.WPF.UI.Controls.Image;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Controls.BBCode;
using LibraryImage = CrissCross.WPF.UI.Controls.Image;
#endif
using SystemExpander = System.Windows.Controls.Expander;
using SystemGrid = System.Windows.Controls.Grid;
using SystemText = System.Windows.Controls.TextBlock;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks what each BBCode tag draws.</summary>
public sealed partial class BbCodeRendererPropertyTests
{
    /// <summary>Verifies the tags that style their text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StyleTags_StyleTheirText() =>
        await Assert.That(Span("[b]x[/b]", static span => span.FontWeight == FontWeights.Bold)
            && Span("[I]x[/I]", static span => span.FontStyle == FontStyles.Italic)
            && Span("[u]x[/u]", static span => Equals(span.TextDecorations, TextDecorations.Underline))
            && Span("[strike]x[/strike]", static span => Equals(span.TextDecorations, TextDecorations.Strikethrough))
            && Span("[sup]x[/sup]", static span => span.BaselineAlignment == BaselineAlignment.Superscript)
            && Span("[sub]x[/sub]", static span => span.BaselineAlignment == BaselineAlignment.Subscript)
            && Span("[color=Red]x[/color]", static span => span.Foreground is SolidColorBrush brush && brush.Color == Colors.Red)
            && Span("[font=Consolas]x[/font]", static span => span.FontFamily.Source == "Consolas")
            && Span("[size=large]x[/size]", static span => span.ReadLocalValue(TextElement.FontSizeProperty) != DependencyProperty.UnsetValue)
            && Span("[style color=Red]x[/style]", static span => span.Foreground is SolidColorBrush brush && brush.Color == Colors.Red)).IsTrue();

    /// <summary>Verifies line breaks, rules, and tags shown as written.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InlineTags_DrawTheirElement() =>
        await Assert.That(All<LineBreak>("a[br]b").Count == 1
            && All<System.Windows.Shapes.Rectangle>("a[hr]b").Count == 1
            && Text("[noparse][b]x[/b][/noparse]") == "[b]x[/b]"
            && Text("[mystery]x[/mystery]") == "[mystery]x[/mystery]"
            && Text("[li]a[/li][td]b[/td]") == "ab").IsTrue();

    /// <summary>Verifies links follow only known schemes, and show the address when empty.</summary>
    /// <param name="markup">The markup.</param>
    /// <param name="address">The address followed, or empty for no link.</param>
    /// <param name="words">The words shown.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("[url=http://host/a]x[/url]", "http://host/a", "x")]
    [Arguments("[url]https://host/b[/url]", "https://host/b", "https://host/b")]
    [Arguments("[email]a@example.com[/email]", "mailto:a@example.com", "a@example.com")]
    [Arguments("[mail=mailto:b@example.com]b[/mail]", "mailto:b@example.com", "b")]
    [Arguments("[url=ftp://host/]x[/url]", "", "x")]
    [Arguments("[url=http://host/]x[/url]", "http://host/", "x")]
    [Arguments("[url=http://host/c][/url]", "http://host/c", "http://host/c")]
    public async Task LinkTags_FollowKnownSchemes(string markup, string address, string words)
    {
        var drawn = string.Empty;
        var followed = string.Empty;
        _ = Holds();

        await Assert.That(followed).IsEqualTo(address);
        await Assert.That(drawn).IsEqualTo(words);

        bool Holds()
        {
            followed = Link(markup) ?? string.Empty;
            drawn = Text(markup);
            return true;
        }
    }

    /// <summary>Verifies nodes are flattened to their words only when the stack has no room.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryAddAsText_AddsWordsOnlyWithoutRoom()
    {
        var attributes = new Dictionary<string, string>(StringComparer.Ordinal);
        var bold = new BbCodeNode("b", null, attributes, "[b]");
        bold.Children.Add(new("deep"));
        var nested = new Span();
        var flat = new Span();
        var left = !BbCodeRenderer.TryAddAsText(nested.Inlines, [bold], true) && nested.Inlines.Count == 0;
        var taken = BbCodeRenderer.TryAddAsText(flat.Inlines, [bold], false);
        await Assert.That(left && taken && flat.Inlines.Count == 1 && flat.Inlines.FirstInline is Run { Text: "deep" }).IsTrue();
    }

    /// <summary>Verifies pictures take their address, size and caption from either form of the tag.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ImageTags_ReadAddressSizeAndCaption()
    {
        const double Width = 20D;
        const string packed = $"pack://application:,,,/{LibraryName.Value};component/Controls/Gauges/RedCross.png";
        var shown = All<LibraryImage>($"[img]{packed}[/img]");
        var remote = All<LibraryImage>("[img]http://host/a.png[/img]");
        var sized = All<LibraryImage>("[img=http://host/a.png,width=20,alt=named]ignored[/img]");
        await Assert.That(shown.Count).IsEqualTo(1);
        await Assert.That(shown[0].Source is not null).IsTrue();
        await Assert.That(remote.Count).IsEqualTo(1);
        await Assert.That(remote[0].Source).IsNull();
        await Assert.That(sized.Count).IsEqualTo(1);
        await Assert.That(Math.Abs(sized[0].Width - Width) < double.Epsilon).IsTrue();
        await Assert.That(Text("[img=http://host/a.png,width=20,alt=named]ignored[/img]").Contains("named", StringComparison.Ordinal)).IsTrue();
        await Assert.That(Text("[img=http://host/a.png]caption[/img]").Contains("caption", StringComparison.Ordinal)).IsTrue();
        await Assert.That(Text("[img=http://host/a.png][/img]").Length).IsEqualTo(0);
        await Assert.That(Text("[image title=heading]http://host/a.png[/image]").Contains("heading", StringComparison.Ordinal)).IsTrue();
        await Assert.That(Text("[img src=http://host/a.png][/img]").Length).IsEqualTo(0);
    }

    /// <summary>Verifies quotes, spoilers, blurred text and code.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BlockTags_WrapTheirContent()
    {
        var named = All<SystemExpander>("[spoiler=End]x[/spoiler]");
        var unnamed = All<SystemExpander>("[hide]x[/hide]");
        var blurred = All<SystemText>("[blur=Red]x[/blur]");
        var code = All<SystemText>("[code=cs]var x;[/code]");
        var plain = All<SystemText>("[pre]var y;[/pre]");
        await Assert.That(Text("[quote=Ann]x[/quote]").Contains("Ann wrote:", StringComparison.Ordinal)).IsTrue();
        await Assert.That(Text("[q]x[/q]").Contains("wrote", StringComparison.Ordinal)).IsFalse();
        await Assert.That(named.Count).IsEqualTo(1);
        await Assert.That(Equals(named[0].Header, "End")).IsTrue();
        await Assert.That(named[0].IsExpanded).IsFalse();
        await Assert.That(unnamed.Count).IsEqualTo(1);
        await Assert.That(Equals(unnamed[0].Header, "Spoiler")).IsTrue();
        await Assert.That(blurred.Exists(static block => block.Effect is BlurEffect && block.Foreground is SolidColorBrush brush && brush.Color == Colors.Red)).IsTrue();
        await Assert.That(All<SystemText>("[blur]x[/blur]").Exists(static block => block.Effect is BlurEffect)).IsTrue();
        await Assert.That(code.Exists(static block => Equals(block.ToolTip, "Language: cs") && block.Text == "var x;")).IsTrue();
        await Assert.That(plain.Exists(static block => block.ToolTip is null && block.Text == "var y;")).IsTrue();
    }

    /// <summary>Verifies each kind of list numbers or bullets its items.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ListTags_MarkTheirItems() =>
        await Assert.That(Text("[list][*]a[*]b[/list]") == "\u2022 a\u2022 b"
            && Text("[ol][li]a[/li][li]b[/li][/ol]") == "1. a2. b"
            && Text("[list=a][*]c[/list]") == "a. c"
            && Text("[ul][li]d[/li][/ul]") == "\u2022 d").IsTrue();

    /// <summary>Verifies both table forms lay their cells out in rows and columns.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TableTags_LayOutCells()
    {
        var table = All<SystemGrid>("[table][tr][th]h[/th][td]d[/td][/tr][tr][td]e[/td][/tr][/table]");
        var pipes = All<SystemGrid>("[pipes]|a|b|\n|c|d|[/pipes]");
        await Assert.That(table.Count == 1 && table[0].ColumnDefinitions.Count == 1 + 1 && table[0].RowDefinitions.Count == 1 + 1 && table[0].Children.Count == 1 + 1 + 1
            && All<SystemText>("[table][tr][th]h[/th][/tr][/table]").Exists(static block => block.FontWeight == FontWeights.SemiBold)
            && pipes.Count == 1 && pipes[0].ColumnDefinitions.Count == 1 + 1 && pipes[0].RowDefinitions.Count == 1 + 1).IsTrue();
    }

    /// <summary>Verifies the alignment tags.</summary>
    /// <param name="markup">The markup.</param>
    /// <param name="alignment">The expected alignment.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("[center]x[/center]", TextAlignment.Center)]
    [Arguments("[right]x[/right]", TextAlignment.Right)]
    [Arguments("[justify]x[/justify]", TextAlignment.Justify)]
    [Arguments("[left]x[/left]", TextAlignment.Left)]
    [Arguments("[align=RIGHT]x[/align]", TextAlignment.Right)]
    [Arguments("[align]x[/align]", TextAlignment.Left)]
    public async Task AlignmentTags_AlignTheirText(string markup, TextAlignment alignment) =>
        await Assert.That(All<SystemText>(markup).Exists(block => block.TextAlignment == alignment)).IsTrue();

    /// <summary>Verifies the heading levels and their limits.</summary>
    /// <param name="markup">The markup.</param>
    /// <param name="size">The expected font size.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("[h1]x[/h1]", 32D)]
    [Arguments("[h3]x[/h3]", 26D)]
    [Arguments("[header=4]x[/header]", 23D)]
    [Arguments("[heading]x[/heading]", 29D)]
    [Arguments("[heading=0]x[/heading]", 29D)]
    [Arguments("[heading=99]x[/heading]", 17D)]
    [Arguments("[heading=-4]x[/heading]", 32D)]
    public async Task HeadingTags_SizeTheirText(string markup, double size) =>
        await Assert.That(All<SystemText>(markup).Exists(block => block.FontWeight == FontWeights.SemiBold && Math.Abs(block.FontSize - size) < double.Epsilon)).IsTrue();

    /// <summary>Verifies paragraphs, ratings and media links.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OtherTags_DrawTheirContent() =>
        await Assert.That(All<SystemText>("[p]x[/p]").Exists(static block => block.Margin.Bottom > 0D)
            && Text("[rating]3[/rating]") == "\u2605\u2605\u2605\u2606\u2606 3/5"
            && Text("[rate max=20]15[/rate]") == "\u2605\u2605\u2605\u2605\u2605\u2605\u2605\u2605\u2605\u2605 10/10"
            && Link("[youtube]abc[/youtube]") == "https://www.youtube.com/watch?v=abc"
            && Link("[gvideo=def][/gvideo]") == "https://video.google.com/videoplay?docid=def"
            && Text("[video]not an address[/video]") == "not an address").IsTrue();

    /// <summary>A node with a name the renderer has no format for keeps its text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_KeepsTheTextOfAnUnknownNode()
    {
        string[] names = ["x", "xx", "xxx", "xxxx", "xxxxx", "xxxxxx", "stroke", "strung", "strokx", "strikx", "bz", "iz", "uz", "sz", "ez",
            "emm", "inz", "dez", "dxl", "suz", "sux", "sxb", "zub", "xxxxxxxx", "strikes", "dek", "sap", "dub"];
        Dictionary<string, string> attributes = [with(StringComparer.Ordinal)];
        var root = new BbCodeNode("root", null, attributes, "[root]");
        List<string> all = [.. names];
        for (var letter = ' '; letter <= '~'; letter++)
        {
            all.Add($"{letter}");
            all.Add($"{letter}zz");
            all.Add($"s{letter}z");
            all.Add($"su{letter}");
            all.Add($"str{letter}ng");
        }

        foreach (var name in all)
        {
            var node = new BbCodeNode(name, null, attributes, $"[{name}]");
            node.Children.Add(new("text"));
            root.Children.Add(node);
        }

        var span = new BbCodeRenderer(new BBCodeBlock(), ControlResourceLimits.Default).Render(root);
        await Assert.That(span.Inlines.Count >= names.Length).IsTrue();
    }

    /// <summary>Draws markup and lists every element of a type in it.</summary>
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="markup">The markup.</param>
    /// <returns>The elements in drawing order.</returns>
    private static List<T> All<T>(string markup)
        where T : DependencyObject
    {
        List<T> found = [];
        Collect(new BBCodeBlock { BBCode = markup }, found);
        return found;
    }

    /// <summary>Walks the elements under one.</summary>
    /// <typeparam name="T">The element type wanted.</typeparam>
    /// <param name="element">The element.</param>
    /// <param name="found">The elements found.</param>
    private static void Collect<T>(DependencyObject element, List<T> found)
        where T : DependencyObject
    {
        if (element is T wanted)
        {
            found.Add(wanted);
        }

        foreach (var child in LogicalTreeHelper.GetChildren(element))
        {
            if (child is DependencyObject next)
            {
                Collect(next, found);
            }
        }
    }

    /// <summary>Gets the words drawn, without the space after a list marker being lost.</summary>
    /// <param name="markup">The markup.</param>
    /// <returns>The text of every run, in drawing order.</returns>
    private static string Text(string markup)
    {
        StringBuilder text = new();
        Append(new BBCodeBlock { BBCode = markup }, text);
        return text.ToString();
    }

    /// <summary>Appends the words under an element.</summary>
    /// <param name="element">The element.</param>
    /// <param name="text">The words so far.</param>
    private static void Append(DependencyObject element, StringBuilder text)
    {
        if (element is Run run)
        {
            _ = text.Append(run.Text);
            return;
        }

        var walked = false;
        foreach (var child in LogicalTreeHelper.GetChildren(element))
        {
            if (child is not DependencyObject next)
            {
                continue;
            }

            walked = true;
            Append(next, text);
        }

        // A block given plain text holds no elements for it.
        if (walked || element is not SystemText block)
        {
            return;
        }

        _ = text.Append(block.Text);
    }

    /// <summary>Draws markup holding one styled span and checks it.</summary>
    /// <param name="markup">The markup.</param>
    /// <param name="styled">The check.</param>
    /// <returns>True when a span passes and holds the text.</returns>
    private static bool Span(string markup, Predicate<Span> styled) =>
        All<Span>(markup).Exists(span => span is not Hyperlink && styled(span)) && Text(markup) == "x";

    /// <summary>Gets the address of the only link.</summary>
    /// <param name="markup">The markup.</param>
    /// <returns>The address, or null when there is no link.</returns>
    private static string? Link(string markup)
    {
        var links = All<Hyperlink>(markup);
        return links.Count == 1 ? links[0].NavigateUri.OriginalString : null;
    }
}
