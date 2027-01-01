// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.System;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#else
namespace CrissCross.WinUI.Plot;
#endif

/// <content>How the live chart control turns WinUI pointer events into the pointer rules of <see cref="ChartPointerRules"/>.</content>
public partial class LiveChart
{
    /// <summary>Tells whether a press adds a coordinate marker: the left button with Control held.</summary>
    /// <param name="isLeftButtonPressed">Whether the left button is down.</param>
    /// <param name="modifiers">The modifier keys held.</param>
    /// <returns>Whether the press adds a marker.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool AddsCoordinateMarker(bool isLeftButtonPressed, VirtualKeyModifiers modifiers) =>
        isLeftButtonPressed && (modifiers & VirtualKeyModifiers.Control) != 0;

    /// <summary>Follows the pointer: shows the values under it, and moves the axis line being dragged.</summary>
    /// <param name="position">The pointer position, in device pixels.</param>
    internal void MovePointer(Pixel position)
    {
        var plot = ViewModel!.WinUiPlot1vm!;
        ToolTipService.SetToolTip(plot, ChartPointerRules.HoverText(ViewModel, position));
        if (DraggedPlottable is null)
        {
            plot.SetCursor(ChartPointerRules.DragCursor(ViewModel.GetLineUnderMouse(position.X, position.Y)));
            return;
        }

        ChartPointerRules.Drag(ViewModel, DraggedPlottable, position);
    }

    /// <summary>Lets go of the axis line being dragged.</summary>
    internal void ReleasePointer()
    {
        DraggedPlottable = null;
        ChartPointerRules.Release(ViewModel!, _state.Locked);
    }

    /// <summary>Adds a coordinate marker or picks up an axis line.</summary>
    /// <param name="position">The pointer position, in device pixels.</param>
    /// <param name="isLeftButtonPressed">Whether the left button is down.</param>
    /// <param name="modifiers">The modifier keys held.</param>
    internal void PressPointer(Pixel position, bool isLeftButtonPressed, VirtualKeyModifiers modifiers) =>
        DraggedPlottable = ChartPointerRules.Press(ViewModel, position, AddsCoordinateMarker(isLeftButtonPressed, modifiers)) ?? DraggedPlottable;

    /// <summary>Passes a press over the chart to <see cref="PressPointer(Pixel, bool, VirtualKeyModifiers)"/>.</summary>
    /// <param name="sender">The grid that holds the plot.</param>
    /// <param name="e">The pointer event.</param>
    [ExcludeFromCodeCoverage]
    private void OnChartPointerPressed(object sender, PointerRoutedEventArgs e)
    {
        var plot = ViewModel!.WinUiPlot1vm!;
        PressPointer(plot.ToPixel(e), e.GetCurrentPoint(plot).Properties.IsLeftButtonPressed, e.KeyModifiers);
    }

    /// <summary>Passes a move over the chart to <see cref="MovePointer"/>.</summary>
    /// <param name="sender">The grid that holds the plot.</param>
    /// <param name="e">The pointer event.</param>
    [ExcludeFromCodeCoverage]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void OnChartPointerMoved(object sender, PointerRoutedEventArgs e) => MovePointer(ViewModel!.WinUiPlot1vm!.ToPixel(e));

    /// <summary>Passes a release over the chart to <see cref="ReleasePointer"/>.</summary>
    /// <param name="sender">The grid that holds the plot.</param>
    /// <param name="e">The pointer event.</param>
    [ExcludeFromCodeCoverage]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void OnChartPointerReleased(object sender, PointerRoutedEventArgs e) => ReleasePointer();
}
