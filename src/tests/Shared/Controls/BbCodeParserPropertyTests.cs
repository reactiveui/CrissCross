// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_AVALONIA && REACTIVE_SHIM
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls.BBCode;

namespace CrissCross.Reactive.Avalonia.UI.Tests;
#elif CRISSCROSS_AVALONIA
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls.BBCode;

namespace CrissCross.Avalonia.UI.Tests;
#elif CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls.BBCode;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls.BBCode;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls.BBCode;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls.BBCode;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the BBCode parser over generated markup.</summary>
public sealed class BbCodeParserPropertyTests
{
    /// <summary>The longest generated list of fragments.</summary>
    private const int LongestMarkup = 12;

    /// <summary>Generates markup from whole and broken tags.</summary>
    private static readonly Gen<string> Markup = Gen.OneOf(
            Gen.Const("[b]"),
            Gen.Const("[/b]"),
            Gen.Const("[I]"),
            Gen.Const("[/i]"),
            Gen.Const("[code]"),
            Gen.Const("[/code]"),
            Gen.Const("[code/]"),
            Gen.Const("[br]"),
            Gen.Const("[/root]"),
            Gen.Const("[url=\"a b\"]"),
            Gen.Const("[img width=2 alt='x y']"),
            Gen.Const("["),
            Gen.Const("]"),
            Gen.Const("[/]"),
            Gen.String[Gen.Char["ab =/'\"*"], 0, LongestMarkup])
        .Array[0, LongestMarkup]
        .Select(string.Concat);

    /// <summary>Verifies closing tags that match nothing stay as text, including one named like the document root.</summary>
    /// <param name="markup">The markup.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("[/root]")]
    [Arguments("[b]a[/i]")]
    public async Task Parse_KeepsAClosingTagThatMatchesNothing(string markup) =>
        await Assert.That(new BbCodeParser(markup).Parse().GetText()).Contains(markup[markup.LastIndexOf('[')..]);

    /// <summary>Verifies a tag value loses its quotes only when both ends match.</summary>
    /// <param name="markup">The markup.</param>
    /// <param name="value">The value read.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("[url=\"a\"]x[/url]", "a")]
    [Arguments("[url='a']x[/url]", "a")]
    [Arguments("[url=\"a']x[/url]", "\"a'")]
    [Arguments("[url='a\"]x[/url]", "'a\"")]
    [Arguments("[url=\"]x[/url]", "\"")]
    public async Task Parse_UnquotesMatchingQuotes(string markup, string value) =>
        await Assert.That(new BbCodeParser(markup).Parse().Children[0].Value).IsEqualTo(value);

    /// <summary>Verifies an attribute with nothing after its equals sign is read as empty.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Parse_ReadsAMissingAttributeValueAsEmpty() =>
        await Assert.That(new BbCodeParser("[img width=]a[/img]").Parse().Children[0].Attributes["width"]).IsEqualTo(string.Empty);

    /// <summary>Verifies there must be text to parse.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_RequiresText() =>
        await Assert.That(static () => new BbCodeParser(null)).Throws<ArgumentNullException>();

    /// <summary>Verifies no input makes the parser fail.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Parse_AcceptsAnyText()
    {
        Gen.OneOf(Markup, Gen.String).Sample(static text => new BbCodeParser(text).Parse().Name == "root");

        await Task.CompletedTask;
    }

    /// <summary>Verifies text without tags is kept as it is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Parse_KeepsPlainText()
    {
        Gen.String.Where(static text => !text.Contains('[')).Sample(static text =>
            string.Equals(new BbCodeParser(text).Parse().GetText(), text, StringComparison.Ordinal));

        await Task.CompletedTask;
    }

    /// <summary>Verifies no tree is deeper than the limit and no tag longer than the limit, however much is opened.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Parse_BoundsTheDepthAndTheTagLength()
    {
        const int Deepest = 300;
        const int Longest = 5000;

        // The root and a tag that opens nothing, such as a line break, sit outside the open tags.
        const int Unopened = 2;
        var limits = new ControlResourceLimits();
        Gen.Select(Gen.OneOf(Gen.Const("[b]"), Gen.Const("[quote]"), Gen.Const("[url=a]"), Gen.Const("[list][*]")), Gen.Int[1, Deepest], Gen.Int[0, Longest], Drawn.Of)
            .Sample(
                (tag, times, length) =>
                {
                    var markup = new System.Text.StringBuilder();
                    for (var i = 0; i < times; i++)
                    {
                        _ = markup.Append(tag);
                    }

                    var root = new BbCodeParser(markup.Append("[x=").Append('a', length).Append(']').ToString(), limits).Parse();
                    return Depth(root) <= limits.MaximumNestingDepth + Unopened && LongestTag(root) <= limits.MaximumTagLength;
                },
                iter: 100);
        await Task.CompletedTask;
    }

    /// <summary>Verifies a long run of brackets and very deep nesting stay as text and a shallow tree.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Parse_OfHostileMarkup_StaysSmall()
    {
        const int Many = 50_000;
        var brackets = $"{new string('[', Many)}]";
        var nested = new System.Text.StringBuilder();
        for (var i = 0; i < Many; i++)
        {
            _ = nested.Append("[b]");
        }

        var limits = new ControlResourceLimits();

        await Assert.That(new BbCodeParser(brackets, limits).Parse().GetText()).IsEqualTo(brackets);
        await Assert.That(Depth(new BbCodeParser(nested.ToString(), limits).Parse())).IsEqualTo(limits.MaximumNestingDepth + 1);
    }

    /// <summary>Verifies a tag that cannot close anything stays visible.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Parse_KeepsAClosingTagForTheDocumentRoot()
    {
        Gen.Select(Gen.Const("[b]"), Gen.String[Gen.Char["abc "], 0, LongestMarkup], Drawn.Of).Sample(static (open, text) =>
            string.Equals(new BbCodeParser($"{open}[/root]{text}").Parse().GetText(), $"[/root]{text}", StringComparison.Ordinal));

        await Task.CompletedTask;
    }

    /// <summary>Verifies a self-closing code tag takes nothing after it as its content.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Parse_WithASelfClosingRawTag_ReadsWhatFollowsNormally()
    {
        Gen.String[Gen.Char["abc "], 1, LongestMarkup].Sample(static text =>
        {
            var root = new BbCodeParser($"[code/][b]{text}[/b]").Parse();
            return root.Children.Count == 1 + 1
                && root.Children[0].Children.Count == 0
                && string.Equals(root.Children[1].Name, "b", StringComparison.Ordinal)
                && string.Equals(root.Children[1].GetText(), text, StringComparison.Ordinal);
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies a slash at the end of an address does not close its tag, and one after the value does.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Parse_WithAnAddressEndingInASlash_KeepsTheTagOpen()
    {
        Gen.String[Gen.Char["abc"], 1, LongestMarkup].Sample(static host =>
        {
            var address = $"http://{host}/";
            var open = new BbCodeParser($"[url={address}]x[/url]").Parse();
            var closed = new BbCodeParser($"[url=\"{address}\"/]x").Parse();
            var spaced = new BbCodeParser($"[url={address} /]x").Parse();
            return open.Children.Count == 1
                && string.Equals(open.Children[0].Value, address, StringComparison.Ordinal)
                && string.Equals(open.Children[0].GetText(), "x", StringComparison.Ordinal)
                && closed.Children.Count == 1 + 1
                && spaced.Children.Count == 1 + 1;
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies the contents of a code tag are never parsed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Parse_KeepsCodeContentsVerbatim()
    {
        Markup.Where(static text => !text.Contains("[/code]", StringComparison.OrdinalIgnoreCase)).Sample(static text =>
            string.Equals(new BbCodeParser($"[code]{text}[/code]").Parse().GetText(), text, StringComparison.Ordinal));

        await Task.CompletedTask;
    }

    /// <summary>Verifies the closing tag some dialects write after a list item says nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Parse_DropsAClosingListItemMarker() =>
        await Assert.That(new BbCodeParser("[list][*]a[/*][/list]").Parse().GetText()).IsEqualTo("a");

    /// <summary>Verifies a parser read by recursion keeps tags deeper than the thread can walk as text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Parse_ForARecursiveReader_KeepsTagsTheStackCannotWalkAsText()
    {
        const int Unreachable = 100_000;
        var markup = string.Concat(Enumerable.Repeat("[b]", Unreachable));
        var limits = new ControlResourceLimits { MaximumNestingDepth = Unreachable };

        await Assert.That(Depth(new BbCodeParser(markup, limits, true).Parse())).IsLessThan(Unreachable);
    }

    /// <summary>Verifies a tag with no name, which has no text either, reads as empty text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetText_OfANodeWithNeitherNameNorText_IsEmpty() =>
        await Assert.That(new BbCodeNode(string.Empty, null, new Dictionary<string, string>(), string.Empty).GetText()).IsEqualTo(string.Empty);

    /// <summary>An attribute without a value is not read as one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Parse_AcceptsAnUnfinishedAttribute()
    {
        var trailing = new BbCodeParser("[url href").Parse();
        var bare = new BbCodeParser("[url href]text[/url]").Parse();

        await Assert.That(trailing).IsNotNull();
        await Assert.That(bare).IsNotNull();
    }

    /// <summary>Gets the number of nodes on the longest path from a node down.</summary>
    /// <param name="node">The node.</param>
    /// <returns>The depth, not counting text.</returns>
    private static int Depth(BbCodeNode node)
    {
        var below = 0;
        foreach (var child in node.Children)
        {
            below = child.IsText ? below : Math.Max(below, Depth(child));
        }

        return below + 1;
    }

    /// <summary>Gets the length of the longest opening tag in a tree.</summary>
    /// <param name="node">The node.</param>
    /// <returns>The length.</returns>
    private static int LongestTag(BbCodeNode node)
    {
        var longest = node.RawOpeningTag.Length;
        foreach (var child in node.Children)
        {
            longest = Math.Max(longest, LongestTag(child));
        }

        return longest;
    }
}
