// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Documents;
using Windows.UI.Text;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using HyperlinkButton = Microsoft.UI.Xaml.Controls.HyperlinkButton;
using Panel = Microsoft.UI.Xaml.Controls.Panel;
using RichTextBlock = Microsoft.UI.Xaml.Controls.RichTextBlock;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using HyperlinkButton = Microsoft.UI.Xaml.Controls.HyperlinkButton;
using Panel = Microsoft.UI.Xaml.Controls.Panel;
using RichTextBlock = Microsoft.UI.Xaml.Controls.RichTextBlock;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what <see cref="BBCodeBlock"/> shows for each name of a tag.</summary>
public sealed partial class BBCodeBlockPropertyTests
{
    /// <summary>Every name that the renderer knows.</summary>
    private const string KnownNames =
        "b strong i em u ins s strike del sup sub color font size style br noparse url link email mail * li row tr td th "
        + "hr line img image quote q spoiler spoil hide blur code c pre nfo ul ol list table pipes left center right justify "
        + "align p paragraph h1 h2 h3 h4 h5 h6 header heading rate rating youtube gvideo video bbvideo";

    /// <summary>The characters that a name is changed with to make one that only looks like it.</summary>
    private const string NameCharacters = "abcdefghijklmnopqrstuvwxyz0123456789";

    /// <summary>The number of tests that the look-alike names are shared between.</summary>
    private const int NamePartCount = 8;

    /// <summary>Each name of a formatting tag gives the same look.</summary>
    /// <param name="tag">The tag.</param>
    /// <param name="bold">Whether the text is bold.</param>
    /// <param name="italic">Whether the text is italic.</param>
    /// <param name="decorations">The lines on the text.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("b", true, false, TextDecorations.None)]
    [Arguments("strong", true, false, TextDecorations.None)]
    [Arguments("i", false, true, TextDecorations.None)]
    [Arguments("em", false, true, TextDecorations.None)]
    [Arguments("u", false, false, TextDecorations.Underline)]
    [Arguments("ins", false, false, TextDecorations.Underline)]
    [Arguments("s", false, false, TextDecorations.Strikethrough)]
    [Arguments("strike", false, false, TextDecorations.Strikethrough)]
    [Arguments("del", false, false, TextDecorations.Strikethrough)]
    public async Task BBCode_FormattingNames_GiveTheSameLook(string tag, bool bold, bool italic, TextDecorations decorations)
    {
        var span = (Span)Content($"[{tag}]text[/{tag}]")[0];

        await Assert.That(span.FontWeight.Weight == FontWeights.Bold.Weight).IsEqualTo(bold);
        await Assert.That(span.FontStyle == FontStyle.Italic).IsEqualTo(italic);
        await Assert.That(span.TextDecorations).IsEqualTo(decorations);
    }

    /// <summary>Each name of a block tag builds its element.</summary>
    /// <param name="markup">The markup.</param>
    /// <param name="element">The name of the type of the element.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("[hr]", "Rectangle")]
    [Arguments("[line]", "Rectangle")]
    [Arguments("[img]file:///a.png[/img]", "StackPanel")]
    [Arguments("[image]file:///a.png[/image]", "StackPanel")]
    [Arguments("[quote]t[/quote]", "Border")]
    [Arguments("[q]t[/q]", "Border")]
    [Arguments("[spoiler]t[/spoiler]", "Expander")]
    [Arguments("[spoil]t[/spoil]", "Expander")]
    [Arguments("[hide]t[/hide]", "Expander")]
    [Arguments("[blur]t[/blur]", "Grid")]
    [Arguments("[code]t[/code]", "Border")]
    [Arguments("[c]t[/c]", "Border")]
    [Arguments("[pre]t[/pre]", "Border")]
    [Arguments("[nfo]t[/nfo]", "Border")]
    [Arguments("[ul][li]t[/li][/ul]", "StackPanel")]
    [Arguments("[ol][li]t[/li][/ol]", "StackPanel")]
    [Arguments("[list][li]t[/li][/list]", "StackPanel")]
    [Arguments("[table][tr][td]t[/td][/tr][/table]", "Grid")]
    [Arguments("[pipes]a|b[/pipes]", "Grid")]
    [Arguments("[left]t[/left]", "RichTextBlock")]
    [Arguments("[center]t[/center]", "RichTextBlock")]
    [Arguments("[right]t[/right]", "RichTextBlock")]
    [Arguments("[justify]t[/justify]", "RichTextBlock")]
    [Arguments("[align=center]t[/align]", "RichTextBlock")]
    [Arguments("[p]t[/p]", "RichTextBlock")]
    [Arguments("[paragraph]t[/paragraph]", "RichTextBlock")]
    [Arguments("[h1]t[/h1]", "RichTextBlock")]
    [Arguments("[h2]t[/h2]", "RichTextBlock")]
    [Arguments("[h3]t[/h3]", "RichTextBlock")]
    [Arguments("[h4]t[/h4]", "RichTextBlock")]
    [Arguments("[h5]t[/h5]", "RichTextBlock")]
    [Arguments("[h6]t[/h6]", "RichTextBlock")]
    [Arguments("[header]t[/header]", "RichTextBlock")]
    [Arguments("[heading]t[/heading]", "RichTextBlock")]
    [Arguments("[rate]3[/rate]", "TextBlock")]
    [Arguments("[rating]3[/rating]", "TextBlock")]
    [Arguments("[youtube]abc[/youtube]", "Border")]
    [Arguments("[gvideo]abc[/gvideo]", "Border")]
    [Arguments("[video]abc[/video]", "Border")]
    [Arguments("[bbvideo]abc[/bbvideo]", "Border")]
    public async Task BBCode_BlockNames_BuildTheirElement(string markup, string element) =>
        await Assert.That(((InlineUIContainer)Content(markup)[0]).Child.GetType().Name).IsEqualTo(element);

    /// <summary>A tag whose name only looks like a known one is shown as written, on its own and around a block.</summary>
    /// <param name="part">Which share of the names to check.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    /// <remarks>
    /// There are thousands of such names and each builds WinUI text elements, so they are shared between several tests.
    /// One test that holds them all passes the time limit of the application thread on a busy four-core machine.
    /// </remarks>
    [Test]
    [Arguments(0)]
    [Arguments(1)]
    [Arguments(2)]
    [Arguments(3)]
    [Arguments(4)]
    [Arguments(5)]
    [Arguments(6)]
    [Arguments(7)]
    public async Task BBCode_NamesLikeKnownOnes_AreShownAsWritten(int part)
    {
        List<string> wrong = [];
        var block = new BBCodeBlock();
        List<string> names = [.. NamesLikeKnownOnes()];
        names.Sort(StringComparer.Ordinal);
        for (var index = part; index < names.Count; index += NamePartCount)
        {
            var other = names[index];
            var alone = $"[{other}]t[/{other}]";
            block.BBCode = alone;
            var plain = TextOf(((Span)block.Inlines[0]).Inlines);
            block.BBCode = $"[p][{other}][hr][/{other}][/p]";
            var around = TextOf((Panel)((InlineUIContainer)((Span)block.Inlines[0]).Inlines[0]).Child);
            if (plain != alone || around != $"[{other}][/{other}]")
            {
                wrong.Add($"{other}: {plain} {around}");
            }
        }

        await Assert.That(string.Join('\n', wrong)).IsEqualTo(string.Empty);
    }

    /// <summary>A link or a list part inside a paragraph keeps the block it holds.</summary>
    /// <param name="markup">The tag around the rule.</param>
    /// <param name="element">The type of the element that holds or is the rule.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("[url=https://example.com][hr][/url]", typeof(HyperlinkButton))]
    [Arguments("[link=https://example.com][hr][/link]", typeof(HyperlinkButton))]
    [Arguments("[email=a@example.com][hr][/email]", typeof(HyperlinkButton))]
    [Arguments("[mail=a@example.com][hr][/mail]", typeof(HyperlinkButton))]
    [Arguments("[*][hr][/*]", typeof(Microsoft.UI.Xaml.Shapes.Rectangle))]
    [Arguments("[li][hr][/li]", typeof(Microsoft.UI.Xaml.Shapes.Rectangle))]
    [Arguments("[row][hr][/row]", typeof(Microsoft.UI.Xaml.Shapes.Rectangle))]
    [Arguments("[tr][hr][/tr]", typeof(Microsoft.UI.Xaml.Shapes.Rectangle))]
    [Arguments("[td][hr][/td]", typeof(Microsoft.UI.Xaml.Shapes.Rectangle))]
    [Arguments("[th][hr][/th]", typeof(Microsoft.UI.Xaml.Shapes.Rectangle))]
    public async Task BBCode_TagsAroundABlockInAParagraph_KeepTheBlock(string markup, Type element)
    {
        var panel = (Panel)((InlineUIContainer)Content($"[p]{markup}[/p]")[0]).Child;
        var found = 0;
        foreach (var child in panel.Children)
        {
            found += child.GetType() == element ? 1 : 0;
        }

        await Assert.That(found).IsEqualTo(1);
    }

    /// <summary>A link without any text shows its address.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BBCode_LinkWithoutText_ShowsItsAddress()
    {
        var link = (Hyperlink)Content("[url=https://example.com/page][/url]")[0];

        await Assert.That(TextOf(link.Inlines)).IsEqualTo("https://example.com/page");
    }

    /// <summary>Makes every name that differs from a known one in one character and is not known itself.</summary>
    /// <returns>The names.</returns>
    private static HashSet<string> NamesLikeKnownOnes()
    {
        HashSet<string> known = [with(StringComparer.Ordinal), .. KnownNames.Split(' ')];
        HashSet<string> others = [with(StringComparer.Ordinal)];
        foreach (var name in known)
        {
            for (var index = 0; index < name.Length; index++)
            {
                foreach (var replacement in NameCharacters)
                {
                    _ = others.Add($"{name[..index]}{replacement}{name[(index + 1)..]}");
                }
            }
        }

        others.ExceptWith(known);
        return others;
    }

    /// <summary>Gets what a block shows for markup.</summary>
    /// <param name="markup">The markup.</param>
    /// <returns>The inlines.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static InlineCollection Content(string markup) => ((Span)new BBCodeBlock { BBCode = markup }.Inlines[0]).Inlines;

    /// <summary>Joins the text of inlines.</summary>
    /// <param name="inlines">The inlines.</param>
    /// <returns>The text.</returns>
    private static string TextOf(InlineCollection inlines)
    {
        StringBuilder text = new();
        foreach (var inline in inlines)
        {
            _ = text.Append(inline switch
            {
                Run run => run.Text,
                Span span => TextOf(span.Inlines),
                _ => string.Empty,
            });
        }

        return text.ToString();
    }

    /// <summary>Joins the text of the text elements of a stack.</summary>
    /// <param name="panel">The stack.</param>
    /// <returns>The text.</returns>
    private static string TextOf(Panel panel)
    {
        StringBuilder text = new();
        foreach (var child in panel.Children)
        {
            if (child is RichTextBlock rich)
            {
                _ = text.Append(TextOf(((Paragraph)rich.Blocks[0]).Inlines));
            }
        }

        return text.ToString();
    }
}
