// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The behaviour that the row presenters share.</summary>
internal static class GridViewCells
{
    /// <summary>Observes the new view of a row and builds its cells.</summary>
    /// <param name="row">The row.</param>
    internal static void Restart(IGridViewRowHost row)
    {
        StopObserving(row);
        StartObserving(row);
        Rebuild(row);
    }

    /// <summary>Observes the columns again when a row returns to the tree.</summary>
    /// <param name="row">The row.</param>
    internal static void Resume(IGridViewRowHost row)
    {
        if (row.CellsState.ObservedCollection is not null || row.Columns is null)
        {
            return;
        }

        StartObserving(row);
        Rebuild(row);
    }

    /// <summary>Removes the cells of a row and builds them again.</summary>
    /// <param name="row">The row.</param>
    internal static void Rebuild(IGridViewRowHost row)
    {
        var children = row.Children;
        foreach (var child in children)
        {
            row.ReleaseCell(child);
        }

        children.Clear();

        if (row.Columns is { } columns)
        {
            foreach (var column in columns)
            {
                children.Add(row.CreateCell(column));
            }
        }

        row.AddExtraChildren();
        row.InvalidateMeasure();
    }

    /// <summary>Measures one cell for each column.</summary>
    /// <param name="row">The row.</param>
    /// <param name="availableSize">The available size.</param>
    /// <returns>The sum of the column widths and the height of the tallest cell.</returns>
    internal static Size Measure(IGridViewRowHost row, Size availableSize)
    {
        if (row.Columns is not { } columns)
        {
            return default;
        }

        var width = 0D;
        var height = 0D;
        var children = row.Children;
        row.CellsState = row.CellsState with { IsMeasuring = true };
        for (var i = 0; i < columns.Count && i < children.Count; i++)
        {
            var column = columns[i];
            var cell = children[i];
            if (double.IsFinite(column.Width))
            {
                cell.Measure(new(column.ActualWidth, availableSize.Height));
            }
            else
            {
                cell.Measure(new(column.MaxWidth, availableSize.Height));
                column.IncludeContentWidth(cell.DesiredSize.Width);
            }

            width += column.ActualWidth;
            height = Math.Max(height, cell.DesiredSize.Height);
        }

        row.CellsState = row.CellsState with { IsMeasuring = false };
        return new(width, height);
    }

    /// <summary>Arranges one cell for each column.</summary>
    /// <param name="row">The row.</param>
    /// <param name="finalSize">The size of the row.</param>
    /// <param name="offset">Where the first cell starts.</param>
    /// <returns>The right edge of the last cell.</returns>
    internal static double Arrange(IGridViewRowHost row, Size finalSize, double offset)
    {
        if (row.Columns is not { } columns)
        {
            return offset;
        }

        var children = row.Children;
        for (var i = 0; i < columns.Count && i < children.Count; i++)
        {
            var width = columns[i].ActualWidth;
            children[i].Arrange(new(offset, 0D, width, finalSize.Height));
            offset += width;
        }

        return offset;
    }

    /// <summary>Lays the row out again after a column changes width.</summary>
    /// <param name="row">The row.</param>
    internal static void FollowColumnWidth(IGridViewRowHost row)
    {
        // The running measure pass already uses the new width.
        if (row.CellsState.IsMeasuring)
        {
            return;
        }

        row.InvalidateMeasure();
        row.InvalidateArrange();
    }

    /// <summary>Removes every subscription of a row.</summary>
    /// <param name="row">The row.</param>
    internal static void StopObserving(IGridViewRowHost row)
    {
        var state = row.CellsState;
        state.ObservedView?.HeaderSettingsChanged -= row.OnHeaderSettingsChanged;
        state.ObservedCollection?.CollectionChanged -= row.OnCollectionChanged;
        foreach (var column in state.ObservedColumns ?? [])
        {
            column.ActualWidthChanged -= row.OnColumnWidthChanged;
            column.ContentChanged -= row.OnColumnContentChanged;
        }

        row.CellsState = state with { ObservedView = null, ObservedCollection = null, ObservedColumns = null };
    }

    /// <summary>Subscribes a row to its view and columns.</summary>
    /// <param name="row">The row.</param>
    private static void StartObserving(IGridViewRowHost row)
    {
        if (row.Columns is not { } columns)
        {
            return;
        }

        var observed = new GridViewColumn[columns.Count];
        for (var i = 0; i < observed.Length; i++)
        {
            var column = columns[i];
            column.ActualWidthChanged += row.OnColumnWidthChanged;
            column.ContentChanged += row.OnColumnContentChanged;
            observed[i] = column;
        }

        row.CellsState = row.CellsState with { ObservedView = row.View, ObservedCollection = columns, ObservedColumns = observed };
        row.View!.HeaderSettingsChanged += row.OnHeaderSettingsChanged;
        columns.CollectionChanged += row.OnCollectionChanged;
    }
}
