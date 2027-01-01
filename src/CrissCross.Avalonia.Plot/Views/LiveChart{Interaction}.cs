// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.Input;
using CrissCross.Plot;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#else
namespace CrissCross.Avalonia.Plot;
#endif

/// <summary>How the live chart control turns Avalonia pointer events into the pointer rules of <see cref="ChartPointerRules"/>.</summary>
public partial class LiveChart
{
    /// <summary>Adds a coordinate marker on Ctrl and left click. Any other press starts dragging the axis line under the pointer.</summary>
    /// <param name="sender">The element that raised the event.</param>
    /// <param name="e">The pointer data.</param>
    private void MainChartGrid_MouseDown(object? sender, PointerEventArgs e)
    {
        var addsMarker = e.GetCurrentPoint(MainChartGrid).Properties.IsLeftButtonPressed
            && (e.KeyModifiers & KeyModifiers.Control) != 0;
        _plottableBeingDragged = ChartPointerRules.Press(ViewModel, GetAdjustedMousePosition(e), addsMarker) ?? _plottableBeingDragged;
    }

    /// <summary>Ends an axis line drag, enables user input again if the plot is unlocked, and refreshes the plot.</summary>
    /// <param name="sender">The element that raised the event.</param>
    /// <param name="e">The pointer data.</param>
    private void MainChartGrid_MouseUp(object? sender, PointerEventArgs e)
    {
        _plottableBeingDragged = null;
        ChartPointerRules.Release(ViewModel!, _state.Locked);
    }

    /// <summary>Updates the coordinate tooltip. It moves a dragged axis line, or else updates the mouse cursor.</summary>
    /// <param name="sender">The element that raised the event.</param>
    /// <param name="e">The pointer data.</param>
    private void MainChartGrid_MouseMove(object? sender, PointerEventArgs e)
    {
        var position = GetAdjustedMousePosition(e);
        ToolTip.SetTip(ViewModel!.AvaPlot1vm!, ChartPointerRules.HoverText(ViewModel, position));
        if (_plottableBeingDragged is null)
        {
            MainChartGrid.Cursor = ChartPointerRules.DragCursor(ViewModel.GetLineUnderMouse(position.X, position.Y)).GetCursor();
            return;
        }

        ChartPointerRules.Drag(ViewModel, _plottableBeingDragged, position);
    }

    /// <summary>Gets the DPI-adjusted mouse position.</summary>
    /// <param name="e">The mouse event arguments.</param>
    /// <returns>The adjusted position.</returns>
    private Pixel GetAdjustedMousePosition(PointerEventArgs e)
    {
        var position = e.GetPosition(MainChartGrid);
        var scaling = TopLevel.GetTopLevel(MainChartGrid)!.RenderScaling;
        return new(position.X * scaling, position.Y * scaling);
    }
}
