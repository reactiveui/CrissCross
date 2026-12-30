// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Headless;
using Avalonia.Threading;
using BenchmarkDotNet.Attributes;

namespace CrissCross.Avalonia.Plot.Benchmarks;

/// <summary>Measures many redraw requests that arrive before the UI thread gets to them.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("RefreshBenchmark")]
public class RefreshBenchmark
{
    /// <summary>The number of requests in one operation.</summary>
    private const int Requests = 1000;

    /// <summary>The plot control being asked to redraw.</summary>
    private AvaPlot? _plot;

    /// <summary>Starts the headless UI thread and creates the control.</summary>
    [GlobalSetup]
    public void Setup()
    {
        _ = AppBuilder.Configure<Application>().UseHeadless(new()).SetupWithoutStarting();
        _plot = new();
        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>Asks for many redraws, then lets the UI thread run what was queued.</summary>
    [Benchmark]
    public void ManyRefreshesBeforeTheUiThreadRuns()
    {
        for (var i = 0; i < Requests; i++)
        {
            _plot!.Refresh();
        }

        Dispatcher.UIThread.RunJobs();
    }
}
