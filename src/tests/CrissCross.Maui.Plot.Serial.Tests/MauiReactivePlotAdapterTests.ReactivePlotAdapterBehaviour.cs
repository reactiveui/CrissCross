// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Tests of what a reactive plot adapter does in every chart package.</summary>
public sealed partial class MauiReactivePlotAdapterTests
{
    /// <summary>Checks a clear is not overtaken by the scatter points sent before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartPumpedMainThreadTestExecutor>]
    public async Task Apply_AClearIsNotOvertakenByScatterPoints()
    {
        var pump = (ManualPumpScheduler)RxSchedulers.MainThreadScheduler;
        using var chart = new LiveChartViewModel(null);
        using var adapter = new MauiReactivePlotAdapterFactory(chart).Create(new(SeriesName, 0), PlotType.Scatter);
        adapter.Apply(Update(adapter, ReactivePlotUpdateKind.Append, First));
        adapter.Apply(Update(adapter, ReactivePlotUpdateKind.Clear, []));
        pump.RunAll();
        PlotTestApp.Drain();
        var shown = SeriesValues(chart, chart.MauiPlot1vm!.Plot);

        await Assert.That(shown).IsEmpty();
    }
}
