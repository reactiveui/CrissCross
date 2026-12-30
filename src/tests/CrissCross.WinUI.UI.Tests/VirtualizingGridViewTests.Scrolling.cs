// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using GridView = CrissCross.Reactive.WinUI.UI.Controls.GridView;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using GridView = CrissCross.WinUI.UI.Controls.GridView;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the header row of a shown <see cref="VirtualizingGridView"/> with columns.</summary>
public sealed partial class VirtualizingGridViewTests
{
    /// <summary>The width of a column that is wider than the window.</summary>
    private const double WideColumn = 1200D;

    /// <summary>How far the grid is scrolled.</summary>
    private const double Scrolled = 100D;

    /// <summary>The number of items, enough for many columns of items.</summary>
    private const int Items = 80;

    /// <summary>The header row follows the horizontal scrolling, and passes on a click even without a listener.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HeaderRow_FollowsScrollingAndClicks()
    {
        var view = new GridView();
        view.Columns.Add(new() { Header = "wide", Width = WideColumn });
        var items = new string[Items];
        Array.Fill(items, "item");

        // The default style has no column view template, so the header row comes from the template of the application.
        var template = (ControlTemplate)XamlReader.Load(
            "<ControlTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" "
            + "xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\" "
            + $"xmlns:controls=\"using:{typeof(GridViewHeaderRowPresenter).Namespace}\" TargetType=\"ListViewBase\">"
            + "<Grid><Grid.RowDefinitions><RowDefinition Height=\"Auto\"/><RowDefinition/></Grid.RowDefinitions>"
            + "<controls:GridViewHeaderRowPresenter x:Name=\"PART_HeaderRow\"/>"
            + "<ScrollViewer x:Name=\"ScrollViewer\" Grid.Row=\"1\" "
            + "HorizontalScrollMode=\"{TemplateBinding ScrollViewer.HorizontalScrollMode}\" "
            + "HorizontalScrollBarVisibility=\"{TemplateBinding ScrollViewer.HorizontalScrollBarVisibility}\">"
            + "<ItemsPresenter/></ScrollViewer></Grid></ControlTemplate>");
        var grid = new VirtualizingGridView { Orientation = Orientation.Horizontal, GridViewTemplate = template, View = view, ItemsSource = items };
        var followed = false;
        var clicks = 0;
        await TestWindow.Show(grid, async () =>
        {
            var viewer = TestWindow.Find<ScrollViewer>(grid, nameof(ScrollViewer))!;
            var headers = TestWindow.Find<GridViewHeaderRowPresenter>(grid, "PART_HeaderRow")!;
            _ = await TestWindow.WaitUntil(() => viewer.ScrollableWidth >= Scrolled);
            _ = viewer.ChangeView(Scrolled, null, null, true);
            followed = await TestWindow.WaitUntil(() => headers.HorizontalOffset > 0D
                && Math.Abs(headers.HorizontalOffset - viewer.HorizontalOffset) < 1D);

            headers.OnHeaderClick(headers, new());
            grid.ColumnHeaderClick += (_, _) => clicks++;
            headers.OnHeaderClick(headers, new());
        });

        await Assert.That(followed).IsTrue();
        await Assert.That(clicks).IsEqualTo(1);
    }
}
