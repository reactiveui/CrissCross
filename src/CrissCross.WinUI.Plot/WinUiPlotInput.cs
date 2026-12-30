// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Input;
using Windows.System;
using PlotCursor = CrissCross.Plot.Cursor;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#else
namespace CrissCross.WinUI.Plot;
#endif

/// <summary>Turns WinUI pointer, key, scale and cursor values into the ones the plot understands.</summary>
internal static class WinUiPlotInput
{
    /// <summary>Gets the display scale to use for a rasterization scale that may not be known yet.</summary>
    /// <param name="rasterizationScale">The scale of the window, or <see langword="null"/> before the control is in one.</param>
    /// <returns>The scale, or 1 when it is not known or is not a positive number a <see cref="float"/> can hold.</returns>
    internal static float DisplayScaleOf(double? rasterizationScale)
    {
        // A scale too small or too large for a float becomes zero or infinity, which is no more usable than none.
        var scale = (float)(rasterizationScale ?? 0);
        return scale is > 0 and < float.PositiveInfinity ? scale : 1;
    }

    /// <summary>Gets a position in device pixels from one in layout units.</summary>
    /// <param name="x">The horizontal position, in layout units.</param>
    /// <param name="y">The vertical position, in layout units.</param>
    /// <param name="displayScale">The number of device pixels for each layout unit.</param>
    /// <returns>The position in device pixels.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Pixel ToPixel(double x, double y, float displayScale) => new((float)(x * displayScale), (float)(y * displayScale));

    /// <summary>Gets the plot key for a WinUI key. Either key of a modifier pair gives the one modifier.</summary>
    /// <param name="key">The WinUI key.</param>
    /// <returns>The plot key.</returns>
    internal static Interactivity.Key ToPlotKey(VirtualKey key) =>
        key switch
        {
            VirtualKey.Control or VirtualKey.LeftControl or VirtualKey.RightControl => Interactivity.StandardKeys.Control,
            VirtualKey.Menu or VirtualKey.LeftMenu or VirtualKey.RightMenu => Interactivity.StandardKeys.Alt,
            VirtualKey.Shift or VirtualKey.LeftShift or VirtualKey.RightShift => Interactivity.StandardKeys.Shift,
            _ => new(key.ToString()),
        };

    /// <summary>Gets the action for a pointer button going down.</summary>
    /// <param name="kind">What changed about the pointer.</param>
    /// <param name="pixel">The position, in device pixels.</param>
    /// <returns>The action.</returns>
    internal static Interactivity.IUserAction ToPressedAction(PointerUpdateKind kind, Pixel pixel) =>
        kind switch
        {
            PointerUpdateKind.LeftButtonPressed => new Interactivity.UserActions.LeftMouseDown(pixel),
            PointerUpdateKind.MiddleButtonPressed => new Interactivity.UserActions.MiddleMouseDown(pixel),
            PointerUpdateKind.RightButtonPressed => new Interactivity.UserActions.RightMouseDown(pixel),
            _ => new Interactivity.UserActions.Unknown(kind.ToString(), "pressed"),
        };

    /// <summary>Gets the action for a pointer button going up.</summary>
    /// <param name="kind">What changed about the pointer.</param>
    /// <param name="pixel">The position, in device pixels.</param>
    /// <returns>The action.</returns>
    internal static Interactivity.IUserAction ToReleasedAction(PointerUpdateKind kind, Pixel pixel) =>
        kind switch
        {
            PointerUpdateKind.LeftButtonReleased => new Interactivity.UserActions.LeftMouseUp(pixel),
            PointerUpdateKind.MiddleButtonReleased => new Interactivity.UserActions.MiddleMouseUp(pixel),
            PointerUpdateKind.RightButtonReleased => new Interactivity.UserActions.RightMouseUp(pixel),
            _ => new Interactivity.UserActions.Unknown(kind.ToString(), "released"),
        };

    /// <summary>Gets the system cursor shape for a plot cursor.</summary>
    /// <param name="cursor">The plot cursor.</param>
    /// <returns>The shape.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The cursor is not one the plot defines.</exception>
    internal static InputSystemCursorShape ToCursorShape(PlotCursor cursor) =>
        cursor switch
        {
            PlotCursor.Arrow => InputSystemCursorShape.Arrow,
            PlotCursor.No => InputSystemCursorShape.UniversalNo,
            PlotCursor.Wait => InputSystemCursorShape.Wait,
            PlotCursor.Hand => InputSystemCursorShape.Hand,
            PlotCursor.Cross => InputSystemCursorShape.Cross,
            PlotCursor.SizeAll => InputSystemCursorShape.SizeAll,
            PlotCursor.SizeNorthSouth => InputSystemCursorShape.SizeNorthSouth,
            PlotCursor.SizeWestEast => InputSystemCursorShape.SizeWestEast,
            _ => throw new ArgumentOutOfRangeException(nameof(cursor), cursor, "Unknown plot cursor."),
        };
}
