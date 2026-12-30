// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using GridView = CrissCross.Reactive.WinUI.UI.Controls.GridView;
using Subject = CrissCross.Reactive.WinUI.UI.Controls.ListView;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using GridView = CrissCross.WinUI.UI.Controls.GridView;
using Subject = CrissCross.WinUI.UI.Controls.ListView;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the header row of a shown <c>ListView</c> with columns.</summary>
public sealed partial class ListViewPropertyTests
{
    /// <summary>The width of a column that is wider than the window.</summary>
    private const double WideColumn = 1200D;

    /// <summary>How far the list is scrolled.</summary>
    private const double Scrolled = 100D;

    /// <summary>The header row follows the horizontal scrolling, and passes on a click even without a listener.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HeaderRow_FollowsScrollingAndClicks()
    {
        var view = new GridView();
        view.Columns.Add(new() { Header = "wide", Width = WideColumn });
        var list = new Subject { View = view, ItemsSource = new[] { "first", "second" } };
        ScrollViewer.SetHorizontalScrollMode(list, ScrollMode.Enabled);
        ScrollViewer.SetHorizontalScrollBarVisibility(list, ScrollBarVisibility.Auto);
        var followed = false;
        var clicks = 0;
        await TestWindow.Show(list, async () =>
        {
            var viewer = TestWindow.Find<ScrollViewer>(list, nameof(ScrollViewer))!;
            var headers = TestWindow.Find<GridViewHeaderRowPresenter>(list, "PART_HeaderRow")!;
            _ = await TestWindow.WaitUntil(() => viewer.ScrollableWidth >= Scrolled);
            _ = viewer.ChangeView(Scrolled, null, null, true);
            followed = await TestWindow.WaitUntil(() => headers.HorizontalOffset > 0D
                && Math.Abs(headers.HorizontalOffset - viewer.HorizontalOffset) < 1D);

            headers.OnHeaderClick(headers, new());
            list.ColumnHeaderClick += (_, _) => clicks++;
            headers.OnHeaderClick(headers, new());
        });

        await Assert.That(followed).IsTrue();
        await Assert.That(clicks).IsEqualTo(1);
    }
}
