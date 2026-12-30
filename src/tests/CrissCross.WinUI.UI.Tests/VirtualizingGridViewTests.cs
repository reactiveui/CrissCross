// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the cell size of <see cref="VirtualizingGridView"/>.</summary>
public sealed partial class VirtualizingGridViewTests
{
    /// <summary>The largest length of a row.</summary>
    private const int MaximumLength = 2_000;

    /// <summary>The smallest length of an item.</summary>
    private const int MinimumItemWidth = 25;

    /// <summary>The largest length of an item.</summary>
    private const int MaximumItemWidth = 300;

    /// <summary>The distance allowed for the slack against rounding errors.</summary>
    private const double Tolerance = 0.02;

    /// <summary>A cell holds an item of 100 and its part of the space, and the margin places the first item.</summary>
    /// <param name="mode">The spacing mode.</param>
    /// <param name="stretch">Whether items fill the row.</param>
    /// <param name="rowWidth">The length of the row.</param>
    /// <param name="maximum">The largest length of an item.</param>
    /// <param name="slot">The expected length of a cell.</param>
    /// <param name="margin">The expected margin of the panel.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(SpacingMode.None, false, 340D, double.PositiveInfinity, 100D, 0D)]
    [Arguments(SpacingMode.Uniform, false, 340D, double.PositiveInfinity, 110D, 5D)]
    [Arguments(SpacingMode.BetweenItemsOnly, false, 340D, double.PositiveInfinity, 120D, -10D)]
    [Arguments(SpacingMode.StartAndEndOnly, false, 340D, double.PositiveInfinity, 100D, 20D)]
    [Arguments(SpacingMode.Uniform, true, 330D, double.PositiveInfinity, 110D, 0D)]
    [Arguments(SpacingMode.Uniform, true, 340D, 105D, 111.25D, 3.125D)]
    public async Task GetSlot_SharesTheRow(SpacingMode mode, bool stretch, double rowWidth, double maximum, double slot, double margin)
    {
        const double itemWidth = 100D;

        var actual = VirtualizingGridView.GetSlot(mode, stretch, rowWidth, itemWidth, maximum);

        await Assert.That(actual.Slot).IsEqualTo(slot).Within(Tolerance);
        await Assert.That(actual.Margin).IsEqualTo(margin).Within(Tolerance);
    }

    /// <summary>The panel fits exactly as many cells as items fit into the row, so the spacing never moves an item to another row.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task GetSlot_KeepsTheNumberOfItemsInARow()
    {
        var inputs = Gen.Select(
            Gen.Enum<SpacingMode>(),
            Gen.Bool,
            Gen.Int[MaximumItemWidth, MaximumLength],
            Gen.Int[MinimumItemWidth, MaximumItemWidth],
            Drawn.Of);

        await Assert.That(() => inputs.Sample(
            static (mode, stretch, rowWidth, itemWidth) =>
            {
                var (slot, margin) = VirtualizingGridView.GetSlot(mode, stretch, rowWidth, itemWidth, double.PositiveInfinity);
                return (int)Math.Floor((rowWidth - margin - margin) / slot) == WrapMetrics.GetItemsPerRow(rowWidth, itemWidth, 1);
            },
            threads: 1)).ThrowsNothing();
    }

    /// <summary>The cells follow the orientation and the items, also after the items are replaced.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task GridView_ArrangesItsCells()
    {
        const double size = 200D;
        const int itemCount = 30;
        var seen = string.Empty;
        List<string> items = [];
        for (var index = 0; index < itemCount; index++)
        {
            items.Add($"item {index}");
        }

        var view = new VirtualizingGridView { Width = size, Height = size, ItemsSource = items };
        await TestWindow.Show(view, async () =>
        {
            _ = await TestWindow.WaitUntil(() => view.ItemsPanelRoot is ItemsWrapGrid { ItemWidth: > 0D });
            var panel = (ItemsWrapGrid)view.ItemsPanelRoot;
            var rows = panel.Orientation;
            view.StretchItems = true;
            view.SpacingMode = SpacingMode.None;
            view.Orientation = Orientation.Horizontal;
            view.UpdateLayout();
            var columns = panel.Orientation;
            var scrolls = ScrollViewer.GetHorizontalScrollMode(view);
            view.Orientation = Orientation.Vertical;
            view.ItemTemplate = (DataTemplate)XamlReader.Load("<DataTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"><TextBlock Text=\"x\" /></DataTemplate>");
            view.ItemsSource = new List<string>(items);
            view.UpdateLayout();
            _ = await TestWindow.WaitUntil(() => view.ContainerFromIndex(0) is not null);
            seen = $"{rows} {columns} {scrolls} {view.SpacingMode} {view.StretchItems}";
        });

        await Assert.That(seen).IsEqualTo("Horizontal Vertical Auto None True");
    }
}
