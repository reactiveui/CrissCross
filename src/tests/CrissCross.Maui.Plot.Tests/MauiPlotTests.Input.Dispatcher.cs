// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot;
using Microsoft.Maui.Controls;
using SkiaSharp;
using SkiaSharp.Views.Maui;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Maui.Plot;
#else
using CrissCross.Maui.Plot;
#endif

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Checks how a plot takes touch, mouse and gesture input, and what its menu does.</summary>
public sealed partial class MauiPlotTests
{
    /// <summary>The middle of the plot.</summary>
    private const int Middle = 150;

    /// <summary>How far a drag moves.</summary>
    private const int Distance = 60;

    /// <summary>The largest rounding error allowed, in pixels.</summary>
    private const float ToleranceForMauiPlotInput = 0.01F;

    /// <summary>Checks a mouse drag moves the plot by the same distance as the pointer, and later events are asked for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MouseDrag_MovesThePlot()
    {
        using var plot = CreatePlot();
        var before = plot.Plot.GetPixel(Coordinates.Origin);
        bool[] handled =
        [
            Send(plot, SKTouchAction.Pressed, SKMouseButton.Left, Middle),
            Send(plot, SKTouchAction.Moved, SKMouseButton.Left, Middle + Distance),
            Send(plot, SKTouchAction.Released, SKMouseButton.Left, Middle + Distance),
        ];
        _ = Send(plot, SKTouchAction.Moved, SKMouseButton.Unknown, Middle);
        Draw(plot);
        var (moved, areHandled) = new MouseDragMovesThePlotObservation(plot.Plot.GetPixel(Coordinates.Origin).X - before.X, Array.TrueForAll(handled, static isHandled => isHandled));

        await Assert.That(Math.Abs(moved - Distance)).IsLessThan(ToleranceForMauiPlotInput);
        await Assert.That(areHandled).IsTrue();
    }

    /// <summary>Checks a cancelled drag lets go of the plot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CancelledDrag_LetsGo()
    {
        using var plot = CreatePlot();
        _ = Send(plot, SKTouchAction.Pressed, SKMouseButton.Left, Middle);
        _ = Send(plot, SKTouchAction.Cancelled, SKMouseButton.Unknown, Middle);
        var before = plot.Plot.Axes.GetLimits();
        _ = Send(plot, SKTouchAction.Moved, SKMouseButton.Unknown, Middle + Distance);
        var isStill = plot.Plot.Axes.GetLimits() == before;

        await Assert.That(isStill).IsTrue();
    }

    /// <summary>Checks the other buttons and the wheel zoom the plot or put it back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OtherButtons_ZoomAndReset()
    {
        using var plot = CreatePlot();
        var start = plot.Plot.Axes.GetLimits().HorizontalSpan;
        SendWheel(plot, 1);
        var zoomedIn = plot.Plot.Axes.GetLimits().HorizontalSpan;
        SendWheel(plot, -1);
        SendWheel(plot, -1);
        var zoomedOut = plot.Plot.Axes.GetLimits().HorizontalSpan;
        _ = Send(plot, SKTouchAction.Pressed, SKMouseButton.Right, Middle);
        _ = Send(plot, SKTouchAction.Moved, SKMouseButton.Right, Middle + Distance);
        _ = Send(plot, SKTouchAction.Released, SKMouseButton.Right, Middle + Distance);
        var dragged = plot.Plot.Axes.GetLimits().HorizontalSpan;
        _ = Send(plot, SKTouchAction.Pressed, SKMouseButton.Middle, Middle);
        _ = Send(plot, SKTouchAction.Released, SKMouseButton.Middle, Middle);
        _ = Send(plot, SKTouchAction.Pressed, SKMouseButton.Unknown, Middle);
        _ = Send(plot, SKTouchAction.Released, SKMouseButton.Unknown, Middle);
        _ = Send(plot, SKTouchAction.Entered, SKMouseButton.Unknown, Middle);
        var spans = new OtherButtonsZoomAndResetObservation(start, zoomedIn, zoomedOut, dragged, plot.Plot.Axes.GetLimits().HorizontalSpan);

        await Assert.That(spans.ZoomedIn).IsLessThan(spans.Start);
        await Assert.That(spans.ZoomedOut).IsGreaterThan(spans.Start);
        await Assert.That(spans.Dragged).IsLessThan(spans.ZoomedOut);
        await Assert.That(Math.Abs(spans.Reset - spans.Start)).IsLessThan(ToleranceForMauiPlotInput);
    }

    /// <summary>Checks a pan gesture moves the plot by its own distance, and one that ends at once does not move it.</summary>
    /// <param name="hasMoved">Whether the gesture moves.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task PanGesture_MovesByItsDistance(bool hasMoved)
    {
        using var plot = CreatePlot();
        Pan(plot, GestureStatus.Started, 0);
        Pan(plot, GestureStatus.Running, Distance);
        Pan(plot, GestureStatus.Completed, 0);
        Draw(plot);
        var before = plot.Plot.GetPixel(Coordinates.Origin);
        Pan(plot, GestureStatus.Started, 0);
        if (hasMoved)
        {
            Pan(plot, GestureStatus.Running, Distance);
        }

        Pan(plot, GestureStatus.Canceled, 0);
        Pan(plot, (GestureStatus)(-1), 0);
        Draw(plot);
        var after = plot.Plot.GetPixel(Coordinates.Origin);
        var moved = new PanGestureMovesByItsDistanceXAndY(after.X - before.X, after.Y - before.Y);

        await Assert.That(Math.Abs(moved.X - (hasMoved ? Distance : 0))).IsLessThan(ToleranceForMauiPlotInput);
        await Assert.That(Math.Abs(moved.Y)).IsLessThan(ToleranceForMauiPlotInput);
    }

    /// <summary>Checks a pinch zooms around its own center, and only while input is on.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PinchGesture_ZoomsAroundItsCenter()
    {
        const double Half = 0.5;
        const double Scale = 2;
        using var plot = CreatePlot();
        Pixel center = new(Middle, Middle);
        var pinch = new PinchGestureUpdatedEventArgs(GestureStatus.Running, Scale, new(Half, Half));
        var before = plot.Plot.GetCoordinates(center);
        var span = plot.Plot.Axes.GetLimits().HorizontalSpan;
        plot.UserInputProcessor.ProcessPinchUpdated(plot, new(GestureStatus.Started), Size, Size);
        plot.UserInputProcessor.Disable();
        plot.UserInputProcessor.ProcessPinchUpdated(plot, pinch, Size, Size);
        var isStill = Math.Abs(plot.Plot.Axes.GetLimits().HorizontalSpan - span) < ToleranceForMauiPlotInput;
        plot.UserInputProcessor.Enable();
        plot.UserInputProcessor.ProcessPinchUpdated(plot, pinch, Size, Size);
        Draw(plot);
        var after = plot.Plot.GetCoordinates(center);
        var observed = new IsStillMovedAndRatio(isStill, Math.Abs(after.X - before.X) + Math.Abs(after.Y - before.Y), span / plot.Plot.Axes.GetLimits().HorizontalSpan);

        await Assert.That(observed.IsStill).IsTrue();
        await Assert.That(observed.Moved).IsLessThan(ToleranceForMauiPlotInput);
        await Assert.That(Math.Abs(observed.Ratio - Scale)).IsLessThan(ToleranceForMauiPlotInput);
    }

    /// <summary>Checks the menu can be changed, and each item runs its action with the plot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Menu_RunsTheChosenAction()
    {
        using var plot = CreatePlot();
        var menu = (MauiPlotMenu)plot.Menu!;
        var defaults = menu.ContextMenuItems.Count;
        List<object?> received = [];
        menu.Clear();
        plot.ShowContextMenu(new(Middle, Middle));
        var isEmptyMenuShown = FlyoutBase.GetContextFlyout(plot) is not null;
        menu.AddSeparator();
        menu.Add("Export", received.Add);
        plot.ShowContextMenu(new(Middle, Middle));
        var flyout = (MenuFlyout)FlyoutBase.GetContextFlyout(plot);
        ((IMenuItemController)flyout[1]).Activate();
        menu.Reset();
        var observed = new MenuRunsTheChosenActionDefaultsObservation(
            defaults,
            isEmptyMenuShown,
            flyout[0] is MenuFlyoutSeparator,
            flyout[1].Text,
            ReferenceEquals(received[0], plot.Plot),
            menu.ContextMenuItems.Count);

        await Assert.That(observed.IsEmptyMenuShown).IsFalse();
        await Assert.That(observed.HasSeparator).IsTrue();
        await Assert.That(observed.Text).IsEqualTo("Export");
        await Assert.That(observed.GotPlot).IsTrue();
        await Assert.That(observed.AfterReset).IsEqualTo(observed.Defaults);
    }

    /// <summary>Checks the zoom items change the view, autoscale puts it back, and saving needs a window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DefaultItems_ChangeTheView()
    {
        using var plot = CreatePlot();
        var menu = (MauiPlotMenu)plot.Menu!;
        double Run(Action<CrissCross.Plot.Plot> action)
        {
            action(plot.Plot);
            return plot.Plot.Axes.GetLimits().HorizontalSpan;
        }

        var spans = new DefaultItemsChangeTheViewObservation(Run(menu.SaveImageDialog), Run(menu.ZoomIn), Run(menu.ZoomOut), Run(menu.Autoscale));

        await Assert.That(spans.In).IsLessThan(spans.Start);
        await Assert.That(spans.Out).IsGreaterThan(spans.In);
        await Assert.That(Math.Abs(spans.Reset - spans.Start)).IsLessThan(ToleranceForMauiPlotInput);
    }

    /// <summary>Checks a picture is saved at the size of the plot, and a failure gives a message.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SaveImage_ReportsWhatHappened()
    {
        var root = Directory.CreateTempSubdirectory("maui-plot-");
        try
        {
            var folder = Path.Combine(root.FullName, "Pictures");
            using var plot = CreatePlot();
            var first = MauiPlotMenu.SaveImage(plot.Plot, folder, PictureName);
            var second = MauiPlotMenu.SaveImage(plot.Plot, Path.Combine(folder, PictureName), PictureName);
            var (saved, failed, unknown) = new SaveImageReportsWhatHappenedObservation(first, second, MauiPlotMenu.SaveImage(plot.Plot, folder, "chart.unknown"));

            var path = Path.Combine(folder, PictureName);
            using var picture = SKBitmap.Decode(path);
            await Assert.That(saved).IsEqualTo(new("Success", $"Image saved to {path}"));
            await Assert.That(picture.Width).IsEqualTo(Size);
            await Assert.That(picture.Height).IsEqualTo(Size);
            await Assert.That(failed.Title).IsEqualTo("Error");
            await Assert.That(unknown.Title).IsEqualTo("Error");
        }
        finally
        {
            root.Delete(true);
        }
    }

    /// <summary>Checks a wheel event that does not turn the wheel leaves the plot as it is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Wheel_ThatDoesNotTurn_LeavesThePlot()
    {
        using var plot = CreatePlot();
        var before = plot.Plot.Axes.GetLimits();

        SendWheel(plot, 0);

        await Assert.That(plot.Plot.Axes.GetLimits()).IsEqualTo(before);
    }

    /// <summary>Sends a pan gesture.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="status">The state of the gesture.</param>
    /// <param name="total">The distance since it started.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Pan(MauiPlot plot, GestureStatus status, double total) =>
        plot.UserInputProcessor.ProcessPanUpdated(plot, new(status, 0, total, 0));

    /// <summary>Sends a touch or mouse event.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="action">What happened.</param>
    /// <param name="button">The mouse button.</param>
    /// <param name="x">The horizontal position.</param>
    /// <returns>Whether the plot asks for the events that follow.</returns>
    private static bool Send(MauiPlot plot, SKTouchAction action, SKMouseButton button, float x)
    {
        var e = new SKTouchEventArgs(0, action, button, SKTouchDeviceType.Mouse, new(x, Middle), action is not SKTouchAction.Released);
        plot.UserInputProcessor.ProcessTouch(e);
        return e.Handled;
    }

    /// <summary>Turns the mouse wheel.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="delta">The direction.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void SendWheel(MauiPlot plot, int delta) =>
        plot.UserInputProcessor.ProcessTouch(new(0, SKTouchAction.WheelChanged, SKMouseButton.Unknown, SKTouchDeviceType.Mouse, new(Middle, Middle), false, delta));
}
