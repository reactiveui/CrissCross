// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
using ToolTipService = Microsoft.UI.Xaml.Controls.ToolTipService;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using GridView = CrissCross.Reactive.WinUI.UI.Controls.GridView;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using GridView = CrissCross.WinUI.UI.Controls.GridView;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks dragging the headers of a <see cref="GridViewHeaderRowPresenter"/>.</summary>
public sealed class GridViewHeaderRowPresenterTests
{
    /// <summary>The header of the first column.</summary>
    private const string FirstHeader = "first";

    /// <summary>The width of a column.</summary>
    private const double ColumnWidth = 100D;

    /// <summary>A lifted header moves its column to where it is put down, and one without a column stays.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Headers_AreLiftedMovedAndPutDown()
    {
        var seen = string.Empty;
        var own = new GridViewColumnHeader { Content = "own" };
        var view = new GridView { AllowsColumnReorder = true, ColumnHeaderContainerStyle = new(typeof(GridViewColumnHeader)) };
        view.Columns.Add(new() { Header = FirstHeader, Width = ColumnWidth });
        view.Columns.Add(new() { Header = own, Width = ColumnWidth });
        var presenter = new GridViewHeaderRowPresenter { View = view };
        await TestWindow.Show(presenter, async () =>
        {
            _ = await TestWindow.WaitUntil(() => own.ActualWidth > 0D);
            var header = HeaderOf(presenter);
            var column = header.Column;
            var loose = new GridViewColumnHeader();
            var refused = $"{GridViewHeaderDrag.Lift(loose)} {GridViewHeaderDrag.Slide(loose, 0D)} {GridViewHeaderDrag.PutDown(loose) is not null}";
            var lifted = GridViewHeaderDrag.Lift(header) && header.Role == GridViewColumnHeaderRole.Floating;
            var moved = GridViewHeaderDrag.Slide(header, ColumnWidth) && Math.Abs(((TranslateTransform)header.RenderTransform).X - ColumnWidth) < 1D;
            var dropped = ReferenceEquals(GridViewHeaderDrag.PutDown(header), column) && header.Role == GridViewColumnHeaderRole.Normal
                && header.RenderTransform is not TranslateTransform;
            GridViewHeaderDrag.MoveColumn(view.Columns, column!, view.Columns.Count);
            var order = ReferenceEquals(view.Columns[1], column);
            GridViewHeaderDrag.MoveColumn(view.Columns, column!, 1);
            var stays = ReferenceEquals(view.Columns[1], column);
            GridViewHeaderDrag.MoveColumn(null, column!, 0);
            _ = view.Columns.Remove(column!);
            GridViewHeaderDrag.MoveColumn(view.Columns, column!, 0);
            var removed = view.Columns.Count == 1;
            view.Columns.Clear();
            presenter.HorizontalOffset = ColumnWidth;
            view.ColumnHeaderContainerStyle = null;
            presenter.View = new();
            presenter.UpdateLayout();
            seen = $"{refused}|{lifted} {moved} {dropped} {order} {stays} {removed} {own.Column is null} {own.Content}";
        });

        await Assert.That(seen).IsEqualTo("False False False|True True True True True True True own");
    }

    /// <summary>A drag over the row moves the column of the header to the gap under the pointer.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Drag_MovesTheColumnToTheGapUnderThePointer()
    {
        var seen = string.Empty;
        var view = new GridView { AllowsColumnReorder = true };
        view.Columns.Add(new() { Header = FirstHeader, Width = ColumnWidth });
        view.Columns.Add(new() { Header = "second", Width = ColumnWidth });
        var presenter = new GridViewHeaderRowPresenter { View = view };
        await TestWindow.Show(presenter, async () =>
        {
            _ = await TestWindow.WaitUntil(() => HeaderOf(presenter).ActualWidth > 0D);
            var header = HeaderOf(presenter);
            var column = header.Column;
            var loose = new GridViewColumnHeader();
            var beyond = new Point(ColumnWidth + ColumnWidth, 0D);
            var refused = $"{GridViewHeaderRowPresenter.StartDrag(presenter, loose)} "
                + $"{GridViewHeaderRowPresenter.MoveDrag(presenter, loose, 0D, beyond)} {GridViewHeaderRowPresenter.EndDrag(presenter, loose)}";
            var started = GridViewHeaderRowPresenter.StartDrag(presenter, header);
            var moved = GridViewHeaderRowPresenter.MoveDrag(presenter, header, ColumnWidth, beyond);
            var ended = GridViewHeaderRowPresenter.EndDrag(presenter, header);
            seen = $"{refused}|{started} {moved} {ended} {view.Columns.IndexOf(column!)}";
        });

        await Assert.That(seen).IsEqualTo("False False False|True True True 1");
    }

    /// <summary>A column template beats the shared one, a header control stays, and the headers follow the columns.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Headers_FollowTheColumnsAndTheirTemplates()
    {
        var shared = new Microsoft.UI.Xaml.DataTemplate();
        var specific = new Microsoft.UI.Xaml.DataTemplate();
        var own = new GridViewColumnHeader { Content = "own" };
        var view = new GridView { ColumnHeaderTemplate = shared };
        view.Columns.Add(new() { Header = FirstHeader, HeaderTemplate = specific, Width = ColumnWidth });
        view.Columns.Add(new() { Header = "second", Width = ColumnWidth });
        view.Columns.Add(new() { Header = own, Width = ColumnWidth });
        var presenter = new GridViewHeaderRowPresenter { View = view };

        await TestWindow.Show(presenter, async () =>
        {
            var first = HeaderFor(presenter, view.Columns[0]);
            var second = HeaderFor(presenter, view.Columns[1]);

            await Assert.That(first.ContentTemplate).IsSameReferenceAs(specific);
            await Assert.That(second.ContentTemplate).IsSameReferenceAs(shared);

            view.Columns[1].HeaderTemplate = specific;
            view.Columns.Add(new() { Header = "fourth", Width = ColumnWidth });
            view.ColumnHeaderToolTip = "tip";
            presenter.UpdateLayout();

            await Assert.That(HeaderFor(presenter, view.Columns[1]).ContentTemplate).IsSameReferenceAs(specific);
            await Assert.That(HeaderFor(presenter, view.Columns[3]).Content).IsEqualTo("fourth");
            await Assert.That(HeaderFor(presenter, view.Columns[2])).IsSameReferenceAs(own);
            await Assert.That(ToolTipService.GetToolTip(own)).IsEqualTo("tip");
        });
    }

    /// <summary>Finds the header of a column.</summary>
    /// <param name="presenter">The header row.</param>
    /// <param name="column">The column.</param>
    /// <returns>The header.</returns>
    /// <exception cref="InvalidOperationException">The column has no header.</exception>
    private static GridViewColumnHeader HeaderFor(GridViewHeaderRowPresenter presenter, GridViewColumn column)
    {
        foreach (var child in presenter.Children)
        {
            if (child is GridViewColumnHeader header && ReferenceEquals(header.Column, column))
            {
                return header;
            }
        }

        throw new InvalidOperationException("The column has no header.");
    }

    /// <summary>Finds the header of the first column that has one.</summary>
    /// <param name="presenter">The header row.</param>
    /// <returns>The header.</returns>
    /// <exception cref="InvalidOperationException">The header row has no column header.</exception>
    private static GridViewColumnHeader HeaderOf(GridViewHeaderRowPresenter presenter)
    {
        foreach (var child in presenter.Children)
        {
            if (child is GridViewColumnHeader { Column: not null } header)
            {
                return header;
            }
        }

        throw new InvalidOperationException("The header row has no column header.");
    }
}
