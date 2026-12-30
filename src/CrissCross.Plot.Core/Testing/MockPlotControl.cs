// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using CrissCross.Plot.Interactivity;
using CrissCross.Plot.Interactivity.UserActions;

namespace CrissCross.Plot.Testing;

/// <summary>A plot control that renders in-memory and has functionality useful for testing interactivity.</summary>
[System.Diagnostics.DebuggerDisplay("MockPlotControl: {Width}")]
public class MockPlotControl : IPlotControl
{
    /// <summary>The divisor used to calculate the center point of the control.</summary>
    private const float HalfDimensionDivisor = 2;

    /// <summary>What the control holds.</summary>
    private MockPlotControlState _state;

    /// <summary>Initializes a new instance of the <see cref="MockPlotControl"/> class, which <see cref="Create"/> then connects.</summary>
    private MockPlotControl()
    {
    }

    /// <summary>Gets or sets the mock control width in pixels.</summary>
    public int Width { get; set; } = 400;

    /// <summary>Gets or sets the mock control height in pixels.</summary>
    public int Height { get; set; } = 300;

    /// <summary>Gets the center point of the mock control in pixels.</summary>
    public Pixel Center => new((float)Width / HalfDimensionDivisor, (float)Height / HalfDimensionDivisor);

    /// <summary>Gets the plot displayed by this control.</summary>
    public Plot Plot => _state.Plot;

    /// <summary>Gets or sets the multiplot managed by this control.</summary>
    public IMultiplot Multiplot { get; set; } = null!;

    /// <summary>Gets the graphics context; this mock does not use hardware acceleration.</summary>
    public GRContext? GRContext => null;

    /// <summary>Gets the processor that handles simulated user input.</summary>
    public UserInputProcessor UserInputProcessor { get; private set; } = null!;

    /// <summary>Gets or sets the optional menu used by this mock control.</summary>
    public IPlotMenu? Menu { get; set; }

    /// <summary>Gets or sets the simulated display scale.</summary>
    public float DisplayScale { get; set; } = 1;

    /// <summary>Gets the number of times this control has been refreshed.</summary>
    public int RefreshCount => _state.RefreshCount;

    /// <summary>Gets the number of context-menu requests made by this control.</summary>
    public int ContextMenuLaunchCount => _state.ContextMenuLaunchCount;

    /// <summary>Makes a control with its own plot, drawn once so that dragging in pixels works at once.</summary>
    /// <returns>The control.</returns>
    public static MockPlotControl Create()
    {
        MockPlotControl control = new();
        control._state = new(new() { PlotControl = control }, 0, 0);
        control.Multiplot = new Multiplot(control.Plot);
        control.UserInputProcessor = new(control) { IsEnabled = true };
        control.Refresh();
        return control;
    }

    /// <summary>Returns the simulated display scale.</summary>
    /// <returns>The current <see cref="DisplayScale"/> value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public float DetectDisplayScale() => DisplayScale;

    /// <summary>Runs every step of a drawing with the current mock dimensions, without painting a picture that nobody can see.</summary>
    public void Refresh()
    {
        _state = _state with { RefreshCount = RefreshCount + 1 };
        using var canvas = new SKNoDrawCanvas(Width, Height);
        Multiplot.Render(canvas, new(0, Width, Height, 0));
    }

    /// <summary>Disposes the current plot and creates a new plot associated with this control.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Reset() => Reset(new() { PlotControl = this });

    /// <summary>Loads the specified plot into this control, disposing the previous plot.</summary>
    /// <param name="plot">The plot to load.</param>
    public void Reset(Plot plot)
    {
        var oldPlot = Plot;
        _state = _state with { Plot = plot };
        Plot.PlotControl = this;
        oldPlot.Dispose();
        Multiplot.Reset(plot);
    }

    /// <summary>Records a request to show the context menu at the specified position.</summary>
    /// <param name="position">The position where the menu should be shown.</param>
    public void ShowContextMenu(Pixel position) => _state = _state with { ContextMenuLaunchCount = ContextMenuLaunchCount + 1 };

    /// <summary>Simulates a scroll-wheel-up action at the specified pixel.</summary>
    /// <param name="pixel">The pixel position of the pointer.</param>
    public void ScrollWheelUp(Pixel pixel)
    {
        IUserAction action = new MouseWheelUp(pixel);
        UserInputProcessor.Process(action);
    }

    /// <summary>Simulates a scroll-wheel-down action at the specified pixel.</summary>
    /// <param name="pixel">The pixel position of the pointer.</param>
    public void ScrollWheelDown(Pixel pixel)
    {
        IUserAction action = new MouseWheelDown(pixel);
        UserInputProcessor.Process(action);
    }

    /// <summary>Simulates pressing the Shift key.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void PressShift() => PressKey(StandardKeys.Shift);

    /// <summary>Simulates releasing the Shift key.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ReleaseShift() => ReleaseKey(StandardKeys.Shift);

    /// <summary>Simulates pressing the Control key.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void PressCtrl() => PressKey(StandardKeys.Control);

    /// <summary>Simulates releasing the Control key.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ReleaseCtrl() => ReleaseKey(StandardKeys.Control);

    /// <summary>Simulates pressing the Alt key.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void PressAlt() => PressKey(StandardKeys.Alt);

    /// <summary>Simulates releasing the Alt key.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ReleaseAlt() => ReleaseKey(StandardKeys.Alt);

    /// <summary>Simulates tapping the right arrow key.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void TapRightArrow() => TapKey(StandardKeys.Right);

    /// <summary>Simulates tapping the left arrow key.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void TapLeftArrow() => TapKey(StandardKeys.Left);

    /// <summary>Simulates tapping the up arrow key.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void TapUpArrow() => TapKey(StandardKeys.Up);

    /// <summary>Simulates tapping the down arrow key.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void TapDownArrow() => TapKey(StandardKeys.Down);

    /// <summary>Simulates pressing the specified key.</summary>
    /// <param name="key">The key to press.</param>
    public void PressKey(Key key)
    {
        IUserAction action = new KeyDown(key);
        UserInputProcessor.Process(action);
    }

    /// <summary>Simulates releasing the specified key.</summary>
    /// <param name="key">The key to release.</param>
    public void ReleaseKey(Key key)
    {
        IUserAction action = new KeyUp(key);
        UserInputProcessor.Process(action);
    }

    /// <summary>Simulates tapping the specified key.</summary>
    /// <param name="key">The key to tap.</param>
    public void TapKey(Key key)
    {
        PressKey(key);
        ReleaseKey(key);
    }

    /// <summary>Simulates moving the pointer to the specified pixel.</summary>
    /// <param name="px">The pixel position to move to.</param>
    public void MoveMouse(Pixel px)
    {
        IUserAction action = new MouseMove(px);
        UserInputProcessor.Process(action);
    }

    /// <summary>Simulates pressing the left mouse button at the specified pixel.</summary>
    /// <param name="px">The pixel position of the pointer.</param>
    public void LeftMouseDown(Pixel px)
    {
        IUserAction action = new LeftMouseDown(px);
        UserInputProcessor.Process(action);
    }

    /// <summary>Simulates releasing the left mouse button at the specified pixel.</summary>
    /// <param name="px">The pixel position of the pointer.</param>
    public void LeftMouseUp(Pixel px)
    {
        IUserAction action = new LeftMouseUp(px);
        UserInputProcessor.Process(action);
    }

    /// <summary>Simulates a left click at the specified pixel.</summary>
    /// <param name="px">The pixel position of the pointer.</param>
    public void LeftClick(Pixel px)
    {
        LeftMouseDown(px);
        LeftMouseUp(px);
    }

    /// <summary>Simulates dragging from the first pixel to the second using the left mouse button.</summary>
    /// <param name="px1">The starting pixel position.</param>
    /// <param name="px2">The ending pixel position.</param>
    public void LeftClickDrag(Pixel px1, Pixel px2)
    {
        LeftMouseDown(px1);
        MoveMouse(px2);
        LeftMouseUp(px2);
    }

    /// <summary>Simulates pressing the right mouse button at the specified pixel.</summary>
    /// <param name="px">The pixel position of the pointer.</param>
    public void RightMouseDown(Pixel px)
    {
        IUserAction action = new RightMouseDown(px);
        UserInputProcessor.Process(action);
    }

    /// <summary>Simulates releasing the right mouse button at the specified pixel.</summary>
    /// <param name="px">The pixel position of the pointer.</param>
    public void RightMouseUp(Pixel px)
    {
        IUserAction action = new RightMouseUp(px);
        UserInputProcessor.Process(action);
    }

    /// <summary>Simulates a right click at the specified pixel.</summary>
    /// <param name="px">The pixel position of the pointer.</param>
    public void RightClick(Pixel px)
    {
        RightMouseDown(px);
        RightMouseUp(px);
    }

    /// <summary>Simulates dragging from the first pixel to the second using the right mouse button.</summary>
    /// <param name="px1">The starting pixel position.</param>
    /// <param name="px2">The ending pixel position.</param>
    public void RightClickDrag(Pixel px1, Pixel px2)
    {
        RightMouseDown(px1);
        MoveMouse(px2);
        RightMouseUp(px2);
    }

    /// <summary>Simulates pressing the middle mouse button at the specified pixel.</summary>
    /// <param name="px">The pixel position of the pointer.</param>
    public void MiddleMouseDown(Pixel px)
    {
        IUserAction action = new MiddleMouseDown(px);
        UserInputProcessor.Process(action);
    }

    /// <summary>Simulates releasing the middle mouse button at the specified pixel.</summary>
    /// <param name="px">The pixel position of the pointer.</param>
    public void MiddleMouseUp(Pixel px)
    {
        IUserAction action = new MiddleMouseUp(px);
        UserInputProcessor.Process(action);
    }

    /// <summary>Simulates a middle click at the specified pixel.</summary>
    /// <param name="px">The pixel position of the pointer.</param>
    public void MiddleClick(Pixel px)
    {
        MiddleMouseDown(px);
        MiddleMouseUp(px);
    }

    /// <summary>Simulates dragging from the first pixel to the second using the middle mouse button.</summary>
    /// <param name="px1">The starting pixel position.</param>
    /// <param name="px2">The ending pixel position.</param>
    public void MiddleClickDrag(Pixel px1, Pixel px2)
    {
        MiddleMouseDown(px1);
        MoveMouse(px2);
        MiddleMouseUp(px2);
    }

    /// <summary>Ignores cursor changes because the mock has no graphical cursor.</summary>
    /// <param name="cursor">The requested cursor.</param>
    public void SetCursor(Cursor cursor)
    {
    }
}
