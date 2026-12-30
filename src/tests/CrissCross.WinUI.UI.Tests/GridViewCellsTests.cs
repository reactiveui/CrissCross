// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Size = Windows.Foundation.Size;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using GridView = CrissCross.Reactive.WinUI.UI.Controls.GridView;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using GridView = CrissCross.WinUI.UI.Controls.GridView;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the cells that the grid view row presenters share.</summary>
public sealed class GridViewCellsTests
{
    /// <summary>The width offered to a row.</summary>
    private const double RowWidth = 500D;

    /// <summary>The height offered to a row.</summary>
    private const double RowHeight = 20D;

    /// <summary>Where the first cell starts.</summary>
    private const double Offset = 5D;

    /// <summary>A fixed column width.</summary>
    private const double ColumnWidth = 40D;

    /// <summary>The difference two sizes may have.</summary>
    private const double Tolerance = 0.001D;

    /// <summary>A row has one cell for each column, and follows the columns that are added.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Restart_MakesACellForEachColumn()
    {
        var view = new GridView();
        view.Columns.Add(new() { Header = "one" });
        var row = new GridViewHeaderRowPresenter { View = view };
        GridViewCells.Restart(row);
        var first = row.Children.Count;
        view.Columns.Add(new() { Header = "two" });
        await Assert.That((first >= 1 && row.Children.Count > first)).IsTrue();
    }

    /// <summary>A row that stopped observing ignores later columns, and resumes when asked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StopObservingAndResume_FollowTheColumns()
    {
        var view = new GridView();
        view.Columns.Add(new() { Header = "one" });
        var row = new GridViewHeaderRowPresenter { View = view };
        GridViewCells.Restart(row);
        var first = row.Children.Count;
        GridViewCells.StopObserving(row);
        view.Columns.Add(new() { Header = "two" });
        var ignored = row.Children.Count == first;
        GridViewCells.Resume(row);
        var resumed = row.Children.Count > first;
        GridViewCells.Resume(row);
        await Assert.That((ignored && resumed)).IsTrue();
    }

    /// <summary>A row without columns takes no room and arranges nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MeasureAndArrange_WithoutColumns_DoNothing()
    {
        var row = new GridViewHeaderRowPresenter();
        GridViewCells.Resume(row);
        await Assert.That((GridViewCells.Measure(row, new(RowWidth, RowHeight)) == default(Size)
                && Math.Abs(GridViewCells.Arrange(row, new(RowWidth, RowHeight), Offset) - Offset) < Tolerance
                && row.Children.Count == 0)).IsTrue();
    }

    /// <summary>The cells are measured and arranged one after the other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MeasureAndArrange_PlaceTheColumns()
    {
        var view = new GridView();
        view.Columns.Add(new() { Header = "one", Width = ColumnWidth });
        view.Columns.Add(new() { Header = "two" });
        var row = new GridViewHeaderRowPresenter { View = view };
        GridViewCells.Restart(row);
        var size = GridViewCells.Measure(row, new(RowWidth, RowHeight));
        var end = GridViewCells.Arrange(row, size, Offset);
        GridViewCells.FollowColumnWidth(row);
        GridViewCells.Rebuild(row);
        var expected = Offset + view.Columns[0].ActualWidth + view.Columns[1].ActualWidth;
        await Assert.That((Math.Abs(end - expected) < Tolerance)).IsTrue();
    }
}
