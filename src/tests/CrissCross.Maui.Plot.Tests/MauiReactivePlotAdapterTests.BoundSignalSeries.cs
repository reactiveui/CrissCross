// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Tests that a signal series bound to a chart shows the same points as any other bound series.</summary>
public sealed partial class MauiReactivePlotAdapterTests
{
    /// <summary>Checks a data logger paused on its chart item draws no more points.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Apply_APausedDataLoggerDrawsNoMorePoints()
    {
        using var chart = new LiveChartViewModel(null);
        using var adapter = new MauiReactivePlotAdapterFactory(chart).Create(new(PlotGenerators.Series, 0), PlotType.DataLogger);
        adapter.Apply(new(adapter.Key, PlotType.DataLogger, ReactivePlotUpdateKind.Append, Next, Next, PlotXAxisKind.Numeric, 0));
        chart.PlotLinesCollectionUI[0].ChartSettings.IsPaused = true;
        adapter.Apply(new(adapter.Key, PlotType.DataLogger, ReactivePlotUpdateKind.Append, Drawn, Drawn, PlotXAxisKind.Numeric, 0));
        var shown = OwnPoints(chart);

        await Assert.That(shown).IsEquivalentTo(Next);
    }

    /// <summary>Checks a signal adapter draws nothing for an update whose X and Y lists differ in length.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Apply_ASignalUpdateWithUnequalListsDrawsNothing()
    {
        using var chart = new LiveChartViewModel(null);
        using var adapter = new MauiReactivePlotAdapterFactory(chart).Create(new(PlotGenerators.Series, 0), PlotType.Signal);
        adapter.Apply(new(adapter.Key, PlotType.Signal, ReactivePlotUpdateKind.Append, Drawn, Next, PlotXAxisKind.Numeric, 0));
        var shown = OwnPoints(chart);

        await Assert.That(shown).IsEmpty();
    }
}
