// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using CrissCross.ControlRules;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Controls.BBCode;
using LibraryImage = CrissCross.Reactive.WPF.UI.Controls.Image;
using LibraryTextBlock = CrissCross.Reactive.WPF.UI.Controls.TextBlock;
#else
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Controls.BBCode;
using LibraryImage = CrissCross.WPF.UI.Controls.Image;
using LibraryTextBlock = CrissCross.WPF.UI.Controls.TextBlock;
#endif
using TextBlock = CrissCross.
#if REACTIVELIST_REACTIVE
    Reactive.
#endif
    WPF.UI.Controls.TextBlock;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks how the BBCode renderer reads tag attributes and lays out lists and tables.</summary>
public sealed class BbCodeRenderHelpersPropertyTests
{
    /// <summary>The largest picture side the renderer allows.</summary>
    private const double LargestSide = 4096D;

    /// <summary>Verifies legacy attributes are split at the first equals sign and others are ignored.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddLegacyImageAttributes_SplitsAtTheFirstEquals()
    {
        var node = new BbCodeNode("img", null, new Dictionary<string, string>(StringComparer.Ordinal), "[img]");

        CrissCross.ControlRules.BbCodeImageAttributes.Add(node.Attributes, [" width = 10", "loose", "alt=a=b"], false);

        await Assert.That(node.Attributes.Count).IsEqualTo(1 + 1);
        await Assert.That(node.Attributes["width"]).IsEqualTo("10");
        await Assert.That(node.Attributes["alt"]).IsEqualTo("a=b");
    }

    /// <summary>Verifies a color name paints text, and anything else leaves it alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyColor_PaintsOnlyWithAColor()
    {
        var span = new Span();
        var block = new LibraryTextBlock();
        foreach (var value in new[] { null, " ", "no such color" })
        {
            BbCodeRenderHelpers.ApplyColor(span, value);
            BbCodeRenderHelpers.ApplyForeground(block, value);
        }

        var untouched = IsUnset(span, TextElement.ForegroundProperty)
            && IsUnset(block, System.Windows.Controls.TextBlock.ForegroundProperty);
        BbCodeRenderHelpers.ApplyColor(span, "Red");
        BbCodeRenderHelpers.ApplyForeground(block, "#FF0000");
        await Assert.That(untouched
            && span.Foreground is SolidColorBrush first && first.Color == Colors.Red
            && block.Foreground is SolidColorBrush second && second.Color == Colors.Red).IsTrue();
    }

    /// <summary>Verifies the style attributes of a node reach the text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyStyle_SetsSizeColorAndFont()
    {
        var attributes = new Dictionary<string, string>(StringComparer.Ordinal)
        { ["size"] = "large", ["color"] = "Blue", ["font"] = "Consolas" };
        var span = new Span();
        BbCodeRenderHelpers.ApplyStyle(span, new("style", null, attributes, "[style]"));
        const double Large = 22D;
        var plain = new Span();
        BbCodeRenderHelpers.ApplyFont(plain, " ");
        await Assert.That(Math.Abs(span.FontSize - Large) < double.Epsilon
            && span.FontFamily.Source == "Consolas"
            && span.Foreground is SolidColorBrush brush && brush.Color == Colors.Blue
            && IsUnset(plain, TextElement.FontFamilyProperty)).IsTrue();
    }

    /// <summary>Verifies each way of writing a size, and that unusable sizes change nothing.</summary>
    /// <param name="value">The attribute text.</param>
    /// <param name="size">The expected size, or zero when the text is unusable.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("small", 11D)]
    [Arguments(" LARGE ", 22D)]
    [Arguments("x-large", 28D)]
    [Arguments("150%", 21D)]
    [Arguments("12", 12D)]
    [Arguments("200", 200D)]
    [Arguments("201", 0D)]
    [Arguments("0", 0D)]
    [Arguments("big", 0D)]
    [Arguments("  ", 0D)]
    [Arguments(null, 0D)]
    public async Task ApplySize_ReadsEachForm(string? value, double size)
    {
        var span = new Span();
        BbCodeRenderHelpers.ApplySize(span, value);
        await Assert.That(size > 0D ? Math.Abs(span.FontSize - size) < double.Epsilon : IsUnset(span, TextElement.FontSizeProperty)).IsTrue();
    }

    /// <summary>Verifies the shorthand and the named forms of a picture size, limited to the largest side.</summary>
    /// <param name="value">The tag value.</param>
    /// <param name="width">The expected width, or zero for none.</param>
    /// <param name="height">The expected height, or zero for none.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("20x30", 20D, 30D)]
    [Arguments("40", 40D, 0D)]
    [Arguments("99999x1", LargestSide, 1D)]
    [Arguments("-1x0", 0D, 0D)]
    [Arguments("wide", 0D, 0D)]
    [Arguments(null, 0D, 0D)]
    public async Task ApplyImageSize_ReadsTheDimensions(string? value, double width, double height)
    {
        var image = new LibraryImage();
        var node = new BbCodeNode("img", value, new Dictionary<string, string>(StringComparer.Ordinal), "[img]");
        BbCodeRenderHelpers.ApplyImageSize(image, node);
        await Assert.That(Side(image.Width, width) && Side(image.Height, height)).IsTrue();
    }

    /// <summary>Verifies every list style marks its items.</summary>
    /// <param name="style">The list style.</param>
    /// <param name="number">The item number.</param>
    /// <param name="marker">The expected marker.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("1", 3, "3.")]
    [Arguments("a", 27, "a.")]
    [Arguments("A", 2, "B.")]
    [Arguments("i", 14, "xiv.")]
    [Arguments("I", 39, "XXXIX.")]
    [Arguments("I", 4000, "4000.")]
    [Arguments("circle", 1, "\u25CB")]
    [Arguments("square", 1, "\u25AA")]
    [Arguments("disc", 1, "\u2022")]
    [Arguments("i", 4000, "4000.")]
    [Arguments("i", 4, "iv.")]
    [Arguments("I", 4, "IV.")]
    [Arguments("1", 4000, "4000.")]
    [Arguments("circle", 4000, "\u25CB")]
    [Arguments("disc", 4000, "\u2022")]
    public async Task CreateListMarker_FollowsTheStyle(string style, int number, string marker) =>
        await Assert.That(BbCodeRenderHelpers.CreateListMarker(style, number)).IsEqualTo(marker);

    /// <summary>Verifies only a picture packed with an application is opened here.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryCreateBitmap_OpensOnlyPackedPictures()
    {
        const string root = $"pack://application:,,,/{LibraryName.Value};component/Controls/Gauges/";
        await Assert.That(BbCodeRenderHelpers.TryCreateBitmap($"{root}RedCross.png", out var found)
            && found is not null
            && !BbCodeRenderHelpers.TryCreateBitmap($"{root}Absent.png", out var missing)
            && missing is null
            && !BbCodeRenderHelpers.TryCreateBitmap("http://host/a.png", out _)).IsTrue();
    }

    /// <summary>Verifies loose content and both item forms become list items.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExtractListItems_GroupsContentAroundTheMarkers()
    {
        var list = Node("list");
        var item = Node("li");
        item.Children.Add(new("third"));
        list.Children.Add(new("first"));
        list.Children.Add(Node("*"));
        list.Children.Add(new("second"));
        list.Children.Add(item);
        list.Children.Add(new("fourth"));

        var items = BbCodeRenderHelpers.ExtractListItems(list);

        await Assert.That(string.Join(',', items.ConvertAll(static parts => parts[0].GetText()))).IsEqualTo("first,second,third,fourth");
    }

    /// <summary>Verifies only rows and their cells make a table.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetRows_KeepsRowsAndCells()
    {
        var table = Node("table");
        var row = Node("tr");
        row.Children.Add(Node("th"));
        row.Children.Add(Node("td"));
        row.Children.Add(Node("cell"));
        row.Children.Add(new("between"));
        table.Children.Add(row);
        table.Children.Add(new("between"));
        table.Children.Add(Node(nameof(row)));

        var rows = BbCodeRenderHelpers.GetRows(table);

        await Assert.That(rows.Count).IsEqualTo(1 + 1);
        await Assert.That(rows[0].Count).IsEqualTo(1 + 1 + 1);
        await Assert.That(rows[1].Count).IsEqualTo(0);
    }

    /// <summary>Verifies which text reads as an address, in any letter case.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LooksLikeAddress_AcceptsKnownStarts()
    {
        var starts = Gen.OneOf(Gen.Const("http:"), Gen.Const("HTTPS:"), Gen.Const("Pack:"), Gen.Const("/"));
        Gen.Select(starts, Gen.String, Drawn.Of).Sample(static (start, rest) => BbCodeRenderHelpers.LooksLikeAddress(start + rest));

        await Assert.That(BbCodeRenderHelpers.LooksLikeAddress("ftp://host")).IsFalse();
    }

    /// <summary>Verifies which addresses a link may follow.</summary>
    /// <param name="value">The address text.</param>
    /// <param name="allowed">Whether it may be followed.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("http://host/", true)]
    [Arguments("https://host/", true)]
    [Arguments("mailto:a@example.com", true)]
    [Arguments("cmd://open", true)]
    [Arguments("ftp://host/", false)]
    [Arguments("relative/path", false)]
    public async Task TryCreateAllowedUri_AcceptsOnlyKnownSchemes(string value, bool allowed)
    {
        await Assert.That(BbCodeTags.TryCreateAllowedUri(value, out var uri)).IsEqualTo(allowed);
        await Assert.That(uri is not null).IsEqualTo(allowed);
    }

    /// <summary>Any list style and any color text is accepted.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ListMarkersAndForeground_AcceptAnyText()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            const int Beyond = 5000;
            string[] styles = [null!, string.Empty, "1", "2", "a", "b", "A", "B", "i", "j", "I", "J", "circle", "cirxle", "square", "squarx", "ii", "other"];
            foreach (var style in styles)
            {
                if (BbCodeRenderHelpers.CreateListMarker(style, 1).Length == 0 || BbCodeRenderHelpers.CreateListMarker(style, Beyond).Length == 0)
                {
                    return false;
                }
            }

            var block = new TextBlock();
            BbCodeRenderHelpers.ApplyForeground(block, "no such color");
            BbCodeRenderHelpers.ApplyForeground(block, "Red");
            return true;
        }
    }

    /// <summary>Every list style text gives a marker, however long the list is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateListMarker_GivesAMarkerForAnUnknownStyle()
    {
        const int Beyond = 5000;
        string[] styles = ["0", "z", "Z", "zzzzzz", "xxxxxxxx"];
        var markers = 0;
        foreach (var style in styles)
        {
            markers += BbCodeRenderHelpers.CreateListMarker(style, Beyond).Length;
        }

        await Assert.That(markers).IsEqualTo(styles.Length);
    }

    /// <summary>A color that cannot be converted is not a brush.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryCreateBrush_RefusesWhatCannotBeConverted()
    {
        var made = BbCodeRenderHelpers.TryCreateBrush("odd", static _ => throw new NotSupportedException(), out Brush? brush);

        await Assert.That(made).IsFalse();
        await Assert.That(brush).IsNull();
    }

    /// <summary>A list item holding only spaces is no item.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExtractListItems_DropsAnItemOfSpaces() =>
        await Assert.That(BbCodeRenderHelpers.ExtractListItems(new BbCodeParser("[list][*] [*]a[/list]").Parse().Children[0]).Count).IsEqualTo(1);

    /// <summary>Creates a tag without attributes.</summary>
    /// <param name="name">The tag name.</param>
    /// <returns>The node.</returns>
    private static BbCodeNode Node(string name) =>
        new(name, null, new Dictionary<string, string>(StringComparer.Ordinal), $"[{name}]");

    /// <summary>Determines whether nothing set a property.</summary>
    /// <param name="owner">The object.</param>
    /// <param name="property">The property.</param>
    /// <returns>True when it has no value of its own.</returns>
    private static bool IsUnset(DependencyObject owner, DependencyProperty property) =>
        owner.ReadLocalValue(property) == DependencyProperty.UnsetValue;

    /// <summary>Compares a side of a picture.</summary>
    /// <param name="actual">The side set.</param>
    /// <param name="expected">The expected side, or zero for none.</param>
    /// <returns>True when they agree.</returns>
    private static bool Side(double actual, double expected) =>
        expected > 0D ? Math.Abs(actual - expected) < double.Epsilon : double.IsNaN(actual);
}
