// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Threading;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Tests of how the plot controls queue redraws asked for from other threads.</summary>
public sealed partial class WpfPlotTests
{
    /// <summary>The number of requests made while the UI thread is busy.</summary>
    private const int Requests = 1000;

    /// <summary>Verifies requests made while a redraw waits queue nothing, and one made after it queues again.</summary>
    /// <param name="usesOpenGl">Whether the OpenGL control is tried.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Refresh_WhileTheUiThreadIsBusy_QueuesOneRedraw(bool usesOpenGl)
    {
        var plot = Create(usesOpenGl).Plot;
        var dispatcher = Dispatcher.CurrentDispatcher;
        var posted = 0;
        dispatcher.Hooks.OperationPosted += (_, _) => Interlocked.Increment(ref posted);
        RefreshElsewhere(plot, Requests);
        var waiting = Volatile.Read(ref posted);
        dispatcher.Invoke(static () => { }, DispatcherPriority.Background);
        _ = Interlocked.Exchange(ref posted, 0);
        RefreshElsewhere(plot, 1);

        var (whileWaiting, afterwards) = new RefreshWhileTheUiThreadIsBusyQueuesOneRedrawObservation(waiting, Volatile.Read(ref posted));

        using (Assert.Multiple())
        {
            await Assert.That(whileWaiting).IsEqualTo(1);
            await Assert.That(afterwards).IsEqualTo(1);
        }
    }

    /// <summary>Verifies a dispatcher that shuts down, before or after a redraw is queued, leaves none waiting.</summary>
    /// <param name="usesOpenGl">Whether the OpenGL control is tried.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Refresh_WhenTheDispatcherShutsDown_LeavesNothingWaiting(bool usesOpenGl)
    {
        var queuedFirst = Create(usesOpenGl);
        RefreshElsewhere(queuedFirst.Plot, 1);
        Dispatcher.CurrentDispatcher.InvokeShutdown();
        var shutDownFirst = queuedFirst.Redraw.IsQueued;
        RefreshElsewhere(queuedFirst.Plot, 1);

        var (abandoned, refused) = new ShutDownFirstAndIsQueued(shutDownFirst, queuedFirst.Redraw.IsQueued);

        using (Assert.Multiple())
        {
            await Assert.That(abandoned).IsFalse();
            await Assert.That(refused).IsFalse();
        }
    }

    /// <summary>Creates a plot control of one of the two kinds.</summary>
    /// <param name="usesOpenGl">Whether to create the OpenGL control.</param>
    /// <returns>The control.</returns>
    private static RefreshTarget Create(bool usesOpenGl)
    {
        if (usesOpenGl)
        {
            WpfPlotGL openGl = new();
            return new(openGl, openGl.Redraw);
        }

        WpfPlot software = new();
        return new(software, software.Redraw);
    }

    /// <summary>Asks for redraws from another thread while this one waits, so the queue cannot run.</summary>
    /// <param name="plot">The control.</param>
    /// <param name="times">The number of requests.</param>
    private static void RefreshElsewhere(IWpfPlot plot, int times)
    {
        Thread worker = new(() =>
        {
            for (var i = 0; i < times; i++)
            {
                plot.Refresh();
            }
        });
        worker.Start();
        worker.Join();
    }
}
