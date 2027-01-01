// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using CrissCross.Plot;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>How the live chart control turns WPF mouse events into the pointer rules of <see cref="ChartPointerRules"/>.</summary>
public partial class LiveChart
{
    /// <summary>Checks whether a press adds a coordinate marker, which Ctrl plus the left button does.</summary>
    /// <param name="leftButton">The state of the left mouse button.</param>
    /// <param name="modifiers">The modifier keys that are down.</param>
    /// <returns><see langword="true"/> if the press adds a marker; otherwise it may start a drag.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool AddsCoordinateMarker(MouseButtonState leftButton, ModifierKeys modifiers) =>
        leftButton == MouseButtonState.Pressed && (modifiers & ModifierKeys.Control) == ModifierKeys.Control;

    /// <summary>Updates the coordinate tooltip, then moves a dragged axis line or updates the mouse cursor.</summary>
    /// <param name="position">The pointer position in plot pixels.</param>
    private void MovePointer(Pixel position)
    {
        ViewModel!.WpfPlot1vm!.SetCurrentValue(FrameworkElement.ToolTipProperty, ChartPointerRules.HoverText(ViewModel, position));
        if (DraggedPlottable is null)
        {
            Mouse.OverrideCursor = ChartPointerRules.DragCursor(ViewModel.GetLineUnderMouse(position.X, position.Y)).GetCursor();
            return;
        }

        ChartPointerRules.Drag(ViewModel, DraggedPlottable, position);
    }

    /// <summary>Ends an axis line drag, restores mouse input if the plot is unlocked and redraws the plot.</summary>
    /// <param name="sender">The chart grid.</param>
    /// <param name="e">The mouse state and position.</param>
    private void MainChartGrid_MouseUp(object sender, MouseEventArgs e)
    {
        DraggedPlottable = null;
        ChartPointerRules.Release(ViewModel!, _state.Locked);
    }

    /// <summary>Adds a coordinate marker on Ctrl plus left button; otherwise, starts to drag an axis line under the pointer.</summary>
    /// <param name="sender">The chart grid.</param>
    /// <param name="e">The mouse state and position.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void MainChartGrid_MouseDown(object sender, MouseEventArgs e) =>
        DraggedPlottable = ChartPointerRules.Press(ViewModel, GetAdjustedMousePosition(e), AddsCoordinateMarker(e.LeftButton, Keyboard.Modifiers))
            ?? DraggedPlottable;

    /// <summary>Follows the pointer over the chart.</summary>
    /// <param name="sender">The chart grid.</param>
    /// <param name="e">The mouse state and position.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void MainChartGrid_MouseMove(object sender, MouseEventArgs e) => MovePointer(GetAdjustedMousePosition(e));

    /// <summary>Gets the DPI-adjusted mouse position.</summary>
    /// <param name="e">The mouse event arguments.</param>
    /// <returns>The adjusted position.</returns>
    private Pixel GetAdjustedMousePosition(MouseEventArgs e)
    {
        var position = e.GetPosition(MainChartGrid);
        var dpiInfo = VisualTreeHelper.GetDpi(MainChartGrid);
        return new(position.X * dpiInfo.DpiScaleX, position.Y * dpiInfo.DpiScaleY);
    }
}
