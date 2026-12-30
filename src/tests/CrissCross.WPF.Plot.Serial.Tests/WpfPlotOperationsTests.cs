// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Threading;
using SkiaSharp;
using Multiplot = CrissCross.Plot.Multiplot;
using PlotModel = CrissCross.Plot.Plot;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Tests of <see cref="WpfPlotOperations"/>.</summary>
public sealed class WpfPlotOperationsTests
{
    /// <summary>The side of the painted surface.</summary>
    private const int Side = 120;

    /// <summary>Verifies painting draws the plot over the whole canvas.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Paint_DrawsOverTheWholeCanvas()
    {
        using var plot = new PlotModel();
        using var surface = SKSurface.Create(new SKImageInfo(Side, Side));
        Multiplot multiplot = new(plot);

        WpfPlotOperations.Paint(multiplot, surface.Canvas);

        await Assert.That(plot.LastRender.FigureRect.Width).IsEqualTo(Side);
        await Assert.That(plot.LastRender.FigureRect.Height).IsEqualTo(Side);
    }

    /// <summary>Verifies painting refuses a missing argument.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Paint_WithAMissingArgument_Throws()
    {
        using var plot = new PlotModel();
        using var surface = SKSurface.Create(new SKImageInfo(Side, Side));
        Multiplot multiplot = new(plot);

        await Assert.That(() => WpfPlotOperations.Paint(null!, surface.Canvas)).Throws<ArgumentNullException>();
        await Assert.That(() => WpfPlotOperations.Paint(multiplot, null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Verifies requests queue one redraw, which runs once on the dispatcher.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateRedraw_RunsOnceForSeveralRequests()
    {
        var count = 0;
        var redraw = WpfPlotOperations.CreateRedraw(Dispatcher.CurrentDispatcher, () => count++);
        redraw.Request();
        redraw.Request();
        Dispatcher.CurrentDispatcher.Invoke(static () => { }, DispatcherPriority.Background);

        await Assert.That(count).IsEqualTo(1);
    }

    /// <summary>Verifies a dispatcher that has shut down leaves no redraw waiting.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateRedraw_OnAShutDownDispatcher_LeavesNothingQueued()
    {
        var redraw = WpfPlotOperations.CreateRedraw(Dispatcher.CurrentDispatcher, static () => { });
        Dispatcher.CurrentDispatcher.InvokeShutdown();
        redraw.Request();

        await Assert.That(redraw.IsQueued).IsFalse();
    }
}
