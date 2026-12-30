// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Border = Microsoft.UI.Xaml.Controls.Border;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using ListView = CrissCross.Reactive.WinUI.UI.Controls.ListView;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using ListView = CrissCross.WinUI.UI.Controls.ListView;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the column view lists while they show no columns, so that their template has no header row.</summary>
public sealed partial class ListViewTests
{
    /// <summary>The width of an item that is wider than the window.</summary>
    private const double WideItem = 1200D;

    /// <summary>The width of an item of the grid.</summary>
    private const double GridItem = 200D;

    /// <summary>The number of grid items, enough for many columns.</summary>
    private const int GridItems = 80;

    /// <summary>How far the list is scrolled.</summary>
    private const double Scrolled = 100D;

    /// <summary>A <see cref="ListView"/> without columns scrolls sideways as usual.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ListView_WithoutColumns_ScrollsSideways()
    {
        var list = new ListView { ItemsSource = new[] { new Border { Width = WideItem, Height = Scrolled } } };
        ScrollViewer.SetHorizontalScrollMode(list, ScrollMode.Enabled);
        ScrollViewer.SetHorizontalScrollBarVisibility(list, ScrollBarVisibility.Auto);

        await Assert.That(await ScrollsSideways(list)).IsTrue();
    }

    /// <summary>A <see cref="VirtualizingGridView"/> without columns scrolls sideways as usual.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task VirtualizingGridView_WithoutColumns_ScrollsSideways()
    {
        var items = new Border[GridItems];
        for (var index = 0; index < items.Length; index++)
        {
            items[index] = new() { Width = GridItem, Height = Scrolled };
        }

        var grid = new VirtualizingGridView { Orientation = Orientation.Horizontal, ItemsSource = items };

        await Assert.That(await ScrollsSideways(grid)).IsTrue();
    }

    /// <summary>Shows a list and scrolls it.</summary>
    /// <param name="list">The list, whose content is wider than the window.</param>
    /// <returns>Whether the list moved.</returns>
    private static async Task<bool> ScrollsSideways(ListViewBase list)
    {
        var moved = false;
        await TestWindow.Show(list, async () =>
        {
            var viewer = TestWindow.Find<ScrollViewer>(list, nameof(ScrollViewer))!;
            _ = await TestWindow.WaitUntil(() => viewer.ScrollableWidth >= Scrolled);
            _ = viewer.ChangeView(Scrolled, null, null, true);
            moved = await TestWindow.WaitUntil(() => viewer.HorizontalOffset > 0D);
        });

        return moved;
    }
}
