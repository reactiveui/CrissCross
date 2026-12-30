// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Controls;
#if REACTIVE_SHIM
using GridView = CrissCross.Reactive.WinUI.UI.Controls.GridView;
using GridViewColumn = CrissCross.Reactive.WinUI.UI.Controls.GridViewColumn;
using GridViewColumnHeader = CrissCross.Reactive.WinUI.UI.Controls.GridViewColumnHeader;
using GridViewRowPresenter = CrissCross.Reactive.WinUI.UI.Controls.GridViewRowPresenter;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using GridView = CrissCross.WinUI.UI.Controls.GridView;
using GridViewColumn = CrissCross.WinUI.UI.Controls.GridViewColumn;
using GridViewColumnHeader = CrissCross.WinUI.UI.Controls.GridViewColumnHeader;
using GridViewRowPresenter = CrissCross.WinUI.UI.Controls.GridViewRowPresenter;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>GridViewColumn</c>.</summary>
public sealed partial class GridViewColumnPropertyTests
{
    /// <summary>A presenter shows the columns of its view, in the order the view holds them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ColumnsAndActualWidthAndColumn_FollowTheView() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Int[0, 5],
            static (_, count) =>
            {
                var view = new GridView();
                for (var index = 0; index < count; index++)
                {
                    view.Columns.Add(new());
                }

                var presenter = new GridViewRowPresenter { View = view };
                var header = new GridViewColumnHeader();
                var empty = new GridViewRowPresenter();
                var fresh = view.Columns.Count == count && header.Column is null && empty.Columns is null;
                foreach (var column in view.Columns)
                {
                    fresh = fresh && column.ActualWidth == 0D;
                }

                return fresh && ReferenceEquals(presenter.Columns, view.Columns);
            })).IsTrue();
}
