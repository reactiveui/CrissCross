// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using GridView = CrissCross.Reactive.WinUI.UI.Controls.GridView;
using GridViewColumn = CrissCross.Reactive.WinUI.UI.Controls.GridViewColumn;
using GridViewRowPresenter = CrissCross.Reactive.WinUI.UI.Controls.GridViewRowPresenter;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using GridView = CrissCross.WinUI.UI.Controls.GridView;
using GridViewColumn = CrissCross.WinUI.UI.Controls.GridViewColumn;
using GridViewRowPresenter = CrissCross.WinUI.UI.Controls.GridViewRowPresenter;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how <c>GridViewRowPresenter</c> follows changes of its view.</summary>
public sealed partial class GridViewRowPresenterPropertyTests
{
    /// <summary>Columns and their headers rebuild the cells, and header settings leave them alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task View_Changes_RebuildOnlyForColumns()
    {
        var view = new GridView();
        var column = new GridViewColumn();
        view.Columns.Add(column);
        var row = new GridViewRowPresenter { View = view, Content = "item" };

        view.Columns.Add(new());
        var added = row.Children.Count;
        var cell = row.Children[0];
        view.ColumnHeaderTemplate = new();
        var keptForHeader = ReferenceEquals(cell, row.Children[0]);
        column.Header = "changed";

        await Assert.That(added).IsEqualTo(view.Columns.Count);
        await Assert.That(keptForHeader).IsTrue();
        await Assert.That(row.Children[0]).IsNotSameReferenceAs(cell);
    }
}
