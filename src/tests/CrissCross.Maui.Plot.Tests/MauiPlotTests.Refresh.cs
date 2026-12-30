// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Tests of how the plot control queues its redraws.</summary>
public sealed partial class MauiPlotTests
{
    /// <summary>The number of requests made while the UI thread is busy.</summary>
    private const int Requests = 1000;

    /// <summary>Verifies requests made while a redraw waits queue nothing, and one made after it queues again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Refresh_WhileTheUiThreadIsBusy_QueuesOneRedraw()
    {
        using MauiPlot plot = new();
        PlotTestApp.Drain();
        PlotTestApp.SetDispatch(true, true);
        for (var i = 0; i < Requests; i++)
        {
            plot.Refresh();
        }

        var waiting = PlotTestApp.PendingCount;
        PlotTestApp.Drain();
        plot.Refresh();
        var (whileWaiting, afterwards) = new WaitingAndPendingCount(waiting, PlotTestApp.PendingCount);

        using (Assert.Multiple())
        {
            await Assert.That(whileWaiting).IsEqualTo(1);
            await Assert.That(afterwards).IsEqualTo(1);
        }
    }

    /// <summary>Verifies a redraw the dispatcher refuses does not stop later ones.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Refresh_AfterTheDispatcherRefused_QueuesAgain()
    {
        using MauiPlot plot = new();
        PlotTestApp.Drain();
        PlotTestApp.SetDispatch(true, false);
        plot.Refresh();
        PlotTestApp.SetDispatch(true, true);
        plot.Refresh();

        await Assert.That(PlotTestApp.PendingCount).IsEqualTo(1);
    }
}
