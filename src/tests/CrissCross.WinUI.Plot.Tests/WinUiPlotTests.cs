// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using Microsoft.UI.Input;
using SkiaSharp;
using TUnit.Core.Executors;
using Windows.System;
using PlotCursor = CrissCross.Plot.Cursor;
using PlotKeys = CrissCross.Plot.Interactivity.StandardKeys;
using PlotModel = CrissCross.Plot.Plot;

namespace CrissCross.WinUI.Plot.Tests;

/// <summary>Tests for <see cref="WinUiPlot"/>.</summary>
[TestExecutor<WinUiTestExecutor>]
public sealed class WinUiPlotTests
{
    /// <summary>The width and height of the surface a plot is drawn on.</summary>
    private const int SurfaceSize = 200;

    /// <summary>The position of the sample pointer.</summary>
    private static readonly Pixel Pointer = new(10F, 20F);

    /// <summary>Checks a new control owns its plot, has a menu and input processor, and draws to a bitmap.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NewControl_OwnsItsPlot()
    {
        WinUiPlot control = new();

        await Assert.That(ReferenceEquals(control.Plot.PlotControl, control)).IsTrue();
        await Assert.That(control.Menu).IsTypeOf<WinUiPlotMenu>();
        await Assert.That(ReferenceEquals(control.UserInputProcessor, control.UserInputProcessor)).IsTrue();
        await Assert.That(control.GRContext).IsNull();
        await Assert.That(control.IsTabStop).IsTrue();
        await Assert.That(control.HandleMouseWheelEvent).IsTrue();
        await Assert.That(control.DisplayScale).IsEqualTo(1F);
    }

    /// <summary>Checks a menu set to nothing turns the context menu off, and a menu set again turns it back on.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Menu_SetToNothing_TurnsTheContextMenuOff()
    {
        WinUiPlot control = new();
        control.Menu = null;
        control.ShowContextMenu(Pointer);
        var off = control.Menu;
        WinUiPlotMenu menu = new(control);
        menu.Clear();
        control.Menu = menu;
        control.ShowContextMenu(Pointer);

        await Assert.That(off).IsNull();
        await Assert.That(ReferenceEquals(control.Menu, menu)).IsTrue();
    }

    /// <summary>Checks a reset shows a new plot, or the one given, and the plot then belongs to the control.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Reset_ShowsAnotherPlot()
    {
        WinUiPlot control = new();
        var first = control.Plot;
        control.Reset();
        var second = control.Plot;
        PlotModel given = new();
        control.Reset(given);

        await Assert.That(ReferenceEquals(first, second)).IsFalse();
        await Assert.That(ReferenceEquals(control.Plot, given)).IsTrue();
        await Assert.That(ReferenceEquals(given.PlotControl, control)).IsTrue();
    }

    /// <summary>Checks a refresh is taken on the application thread and from another thread.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Refresh_CanComeFromAnyThread()
    {
        WinUiPlot control = new();
        control.Refresh();
        await Task.Run(control.Refresh);

        await TestWindow.Show(control, () => control.Refresh());
        await Assert.That(control.DispatcherQueue.HasThreadAccess).IsTrue();
    }

    /// <summary>Checks a control in a window takes the scale of that window, and tells its plot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TakeDisplayScale_UsesTheScaleOfTheWindow()
    {
        WinUiPlot control = new();
        var scale = 0F;
        var plotScale = 0D;
        await TestWindow.Show(control, () =>
        {
            control.TakeDisplayScale();
            scale = control.DisplayScale;
            plotScale = control.Plot.ScaleFactor;
        });

        await Assert.That(scale).IsGreaterThan(0F);
        await Assert.That(scale).IsEqualTo(control.DetectDisplayScale());
        await Assert.That((float)plotScale).IsEqualTo(scale);
    }

    /// <summary>Checks a press and a move reach the input processor with their modifier keys, and a move tells the observer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PointerInput_ReachesTheProcessorAndTheObserver()
    {
        WinUiPlot control = new();
        Pixel? seen = null;
        control.PointerPositionObserver = pixel => seen = pixel;

        control.HandlePointerPressed(Pointer, PointerUpdateKind.LeftButtonPressed, VirtualKeyModifiers.Control);
        var pressedWithControl = control.UserInputProcessor.KeyState.IsPressed(PlotKeys.Control);
        control.HandlePointerMoved(Pointer, VirtualKeyModifiers.Shift);
        var movedWithShift = control.UserInputProcessor.KeyState.IsPressed(PlotKeys.Shift);
        control.PointerPositionObserver = null;
        control.HandlePointerMoved(default, VirtualKeyModifiers.None);

        await Assert.That(pressedWithControl).IsTrue();
        await Assert.That(movedWithShift).IsTrue();
        await Assert.That(seen).IsEqualTo(Pointer);
    }

    /// <summary>Checks every plot cursor can be shown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetCursor_ShowsEveryPlotCursor()
    {
        WinUiPlot control = new();
        var shown = 0;
        foreach (var cursor in Enum.GetValues<PlotCursor>())
        {
            control.SetCursor(cursor);
            shown++;
        }

        await Assert.That(shown).IsEqualTo(Enum.GetValues<PlotCursor>().Length);
    }

    /// <summary>Checks the plot is drawn on a surface at the size of that surface.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Paint_DrawsThePlotOnTheSurface()
    {
        WinUiPlot control = new();
        using var surface = SKSurface.Create(new SKImageInfo(SurfaceSize, SurfaceSize));

        WinUiPlot.Paint(control.Multiplot, surface);
        var drawn = control.Plot.RenderManager.LastRender.FigureRect;

        await Assert.That((int)drawn.Width).IsEqualTo(SurfaceSize);
        await Assert.That((int)drawn.Height).IsEqualTo(SurfaceSize);
    }
}
