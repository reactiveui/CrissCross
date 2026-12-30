// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The steps of dragging a column header to another place.</summary>
internal static class GridViewHeaderDrag
{
    /// <summary>Lifts a header from its place, unless the user is resizing it or it has no column.</summary>
    /// <param name="header">The header.</param>
    /// <returns>Whether the header was lifted.</returns>
    internal static bool Lift(GridViewColumnHeader header)
    {
        if (header.IsResizing || header.Column is null)
        {
            return false;
        }

        header.Role = GridViewColumnHeaderRole.Floating;
        header.RenderTransform = new TranslateTransform();
        Canvas.SetZIndex(header, 1);
        return true;
    }

    /// <summary>Moves a lifted header to the side.</summary>
    /// <param name="header">The header.</param>
    /// <param name="translation">How far the header has moved since it was lifted.</param>
    /// <returns>Whether the header is lifted.</returns>
    internal static bool Slide(GridViewColumnHeader header, double translation)
    {
        if (header is not { Role: GridViewColumnHeaderRole.Floating, RenderTransform: TranslateTransform transform })
        {
            return false;
        }

        transform.X = translation;
        return true;
    }

    /// <summary>Puts a lifted header down.</summary>
    /// <param name="header">The header.</param>
    /// <returns>The column of the header, or <see langword="null"/> when the header was not lifted.</returns>
    internal static GridViewColumn? PutDown(GridViewColumnHeader header)
    {
        if (header is not { Role: GridViewColumnHeaderRole.Floating, Column: { } column })
        {
            return null;
        }

        header.Role = GridViewColumnHeaderRole.Normal;
        header.RenderTransform = null;
        Canvas.SetZIndex(header, 0);
        return column;
    }

    /// <summary>Moves a column to the gap where its header was put down.</summary>
    /// <param name="columns">The columns, if the view still has them.</param>
    /// <param name="column">The column of the header.</param>
    /// <param name="gapIndex">The gap, from zero to the number of columns.</param>
    internal static void MoveColumn(GridViewColumnCollection? columns, GridViewColumn column, int gapIndex)
    {
        var source = columns?.IndexOf(column) ?? -1;
        var target = GridViewLayout.GetTargetIndex(source, gapIndex);
        if (source < 0 || source == target)
        {
            return;
        }

        columns!.Move(source, target);
    }
}
