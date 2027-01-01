// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CsCheck;
using Microsoft.Maui.Controls;
using SkiaSharp.Views.Maui;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="PlotControl"/>.</summary>
public sealed partial class MauiPlotPropertyTests
{
    /// <summary>The largest number of events.</summary>
    private const int EventCount = 8;

    /// <summary>The largest scale of a parent view.</summary>
    private const double LargestScale = 4;

    /// <summary>The largest wheel movement.</summary>
    private const int WheelStep = 120;

    /// <summary>Checks mouse input moves a desktop plot, and input that means nothing is left alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DesktopTouch_IsHandledWhenItMeansSomething()
    {
        var touch = Gen.Select(
            Gen.Enum<SKTouchAction>(),
            Gen.Enum<SKMouseButton>(),
            Gen.Int[0, PlotGenerators.Size],
            Gen.Int[0, PlotGenerators.Size],
            Gen.OneOf(-WheelStep, 0, WheelStep),
            Drawn.Of);

        touch.Array[1, EventCount].Sample(
            static events =>
            {
                using var plot = new PlotControl(DeviceIdiom.Desktop);
                PlotGenerators.Draw(plot);
                foreach (var (action, button, x, y, wheel) in events)
                {
                    SKTouchEventArgs args = new(1, action, button, SKTouchDeviceType.Mouse, new(x, y), true, wheel);
                    ((ISKCanvasView)plot).OnTouch(args);
                    var isUsed = action is SKTouchAction.Pressed or SKTouchAction.Moved or SKTouchAction.Released
                        or SKTouchAction.WheelChanged or SKTouchAction.Cancelled;
                    if (args.Handled != isUsed)
                    {
                        return false;
                    }
                }

                return plot.EnableTouchEvents;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1);
    }

    /// <summary>Checks a touch device adds its gestures once, and a desktop adds none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnHandlerChanged_AddsGesturesForTouchDevicesOnly() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Int[1, EventCount], Drawn.Of).Sample(
            static (isDesktop, changes) =>
            {
                using var plot = new PlotControl(isDesktop ?DeviceIdiom.Desktop : DeviceIdiom.Phone);
                for (var i = 0; i < changes; i++)
                {
                    plot.Handler = new StubViewHandler();
                }

                var gestures = plot.GestureRecognizers.Count;
                return isDesktop ? gestures == 0 : gestures > 0 && !plot.EnableTouchEvents;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks the display scale follows the parent view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DetectDisplayScale_FollowsTheParent() =>
        await Assert.That(static () => Gen.Double[1, LargestScale].Sample(
            static scale =>
            {
                using var plot = new PlotControl();
                var alone = plot.DetectDisplayScale();
                ContentView parent = new() { Scale = scale, Content = plot };
                return PlotGenerators.IsNear(alone, 1) && PlotGenerators.IsNear(plot.DetectDisplayScale(), (float)parent.Scale);
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks a replaced plot belongs to the control, and a disposed control takes no more.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Reset_TakesTheNewPlot()
    {
        var done = Observe();

        static bool Observe()
        {
            Gen.Bool.Array[1, EventCount].Sample(
                static keeps =>
                {
                    using var plot = new PlotControl();
                    foreach (var isSame in keeps)
                    {
                        var next = isSame ? plot.Plot : new CrissCross.Plot.Plot();
                        plot.Reset(next);
                        if (!ReferenceEquals(plot.Plot, next) || !ReferenceEquals(next.PlotControl, plot))
                        {
                            return false;
                        }
                    }

                    var previous = plot.Plot;
                    plot.Reset();
                    return !ReferenceEquals(previous, plot.Plot) && plot.Multiplot is not null && plot.GRContext is null;
                },
                iter: PlotGenerators.ChartIterations,
                threads: 1);

            var disposed = new PlotControl();
            disposed.Dispose();
            disposed.Dispose();
            try
            {
                disposed.Reset();
            }
            catch (ObjectDisposedException)
            {
                return true;
            }

            return false;
        }

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks a refresh is posted when the caller is not on the thread of the view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Refresh_PostsWhenNeeded()
    {
        using var plot = new PlotControl();
        PlotTestApp.Drain();
        plot.Refresh();
        var direct = PlotTestApp.PendingCount;
        PlotTestApp.SetDispatch(true, true);
        plot.Refresh();
        var posted = new DirectAndQueued(direct, PlotTestApp.PendingCount);

        await Assert.That(posted.Direct).IsEqualTo(0);
        await Assert.That(posted.Queued).IsEqualTo(1);
    }

    /// <summary>Checks the menu can be replaced or switched off, and disposing only the unmanaged part keeps the plot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Menu_CanBeReplacedAndSwitchedOff() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Int[0, PlotGenerators.Size], Gen.Int[0, PlotGenerators.Size], Drawn.Of).Sample(
            static (isOff, x, y) =>
            {
                using var plot = new PlotControl(DeviceIdiom.Desktop);
                PlotGenerators.Draw(plot);
                var first = plot.Menu;
                var own = isOff ? null : new MauiPlotMenu(plot);
                plot.Menu = own;
                plot.ShowContextMenu(new(x, y));
                plot.SetCursor(Cursor.Arrow);
                plot.DisplayScale = 1;
                var model = plot.Plot;
                return first is MauiPlotMenu && ReferenceEquals(plot.Menu, own) && ReferenceEquals(plot.Plot, model) && plot.UserInputProcessor is not null;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();
}
