// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Tests of how the plot control queues its redraws.</summary>
public sealed partial class AvaPlotTests
{
    /// <summary>The number of requests made while the UI thread is busy.</summary>
    private const int Requests = 1000;

    /// <summary>The side of the window.</summary>
    private const int Side = 300;

    /// <summary>Verifies requests made while a redraw waits queue nothing, and one made after it queues again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Refresh_WhileTheUiThreadIsBusy_QueuesOneRedraw()
    {
        AvaPlot plot = new();
        Dispatcher.UIThread.RunJobs();
        plot.Refresh();

        // Queuing an operation allocates, so no allocation means nothing was queued.
        var start = GC.GetAllocatedBytesForCurrentThread();
        for (var i = 0; i < Requests; i++)
        {
            plot.Refresh();
        }

        var waiting = GC.GetAllocatedBytesForCurrentThread() - start;
        Dispatcher.UIThread.RunJobs();
        start = GC.GetAllocatedBytesForCurrentThread();
        plot.Refresh();
        var later = GC.GetAllocatedBytesForCurrentThread() - start;
        Dispatcher.UIThread.RunJobs();
        var (whileWaiting, afterwards) = new WaitingAndLater(waiting, later);

        using (Assert.Multiple())
        {
            await Assert.That(whileWaiting).IsEqualTo(0L);
            await Assert.That(afterwards).IsGreaterThan(0L);
        }
    }

    /// <summary>Verifies a redraw that the dispatcher drops is forgotten, so that a later request queues one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Follow_ForgetsARedrawThatIsDropped()
    {
        DispatcherOperation? queued = null;
        var taken = false;
        PendingRedraw redraw = null!;
        redraw = new(static () => { }, run =>
        {
            queued = Dispatcher.UIThread.InvokeAsync(run, DispatcherPriority.Background);
            taken = AvaPlot.Follow(queued, redraw);
            return taken;
        });
        redraw.Request();
        var isWaiting = redraw.IsQueued;
        _ = queued!.Abort();
        var (accepted, waiting, dropped) = new FollowForgetsARedrawThatIsDroppedObservation(taken, isWaiting, !redraw.IsQueued);

        using (Assert.Multiple())
        {
            await Assert.That(accepted).IsTrue();
            await Assert.That(waiting).IsTrue();
            await Assert.That(dropped).IsTrue();
        }
    }

    /// <summary>Verifies a plot asked to redraw before it is in a window is drawn once it is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Refresh_BeforeThePlotIsShown_StillDrawsWhenItIs()
    {
        AvaPlot plot = new();
        plot.Refresh();
        Dispatcher.UIThread.RunJobs();
        Window window = new() { Content = plot, Width = Side, Height = Side };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        var drawn = plot.Plot.RenderManager.LastRender.FigureRect.Size.Width;
        window.Close();

        await Assert.That(drawn).IsEqualTo((float)Side);
    }
}
