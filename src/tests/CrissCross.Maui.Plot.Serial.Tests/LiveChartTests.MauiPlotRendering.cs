// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Controls;
#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Maui.Plot;
#else
using CrissCross.Maui.Plot;
#endif

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Exercises actual CrissCross.Plot rendering through the public Maui binding surface.</summary>
public sealed partial class LiveChartTests
{
    /// <summary>Verifies a scatter replacement completes without a second UI dispatch leaving empty data.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartPumpedMainThreadTestExecutor>]
    public async Task Bind_ScatterReplacement_IsCompleteBeforeDeferredUiWork()
    {
        var count = Observe();

        static int Observe()
        {
            using var vm = new LiveChartViewModel(new Grid());
            var key = new PlotSeriesKey("scatter", 0);
            using var updates = new Signal<ReactivePlotUpdate>();
            using var connection = new ReactivePlotBinder().Bind(
                vm,
                [ReactivePlotSource.FromUpdates(key, PlotType.Scatter, updates)],
                new() { UiScheduler = ImmediateScheduler.Instance });
            updates.OnNext(new(key, PlotType.Scatter, ReactivePlotUpdateKind.Replace, [1D], [SecondValueForMauiPlotRendering], PlotXAxisKind.Numeric, 1));
            updates.OnNext(new(key, PlotType.Scatter, ReactivePlotUpdateKind.Replace, [ResetX, NextResetX], [FifthValue, SixthValue], PlotXAxisKind.Numeric, ResetSequence));
            foreach (var plottable in vm.MauiPlot1vm!.Plot.PlottableList)
            {
                if (plottable is CrissCross.Plot.Plottables.Scatter scatter)
                {
                    return scatter.Data.GetScatterPoints().Count;
                }
            }

            return 0;
        }
        await Assert.That(count).IsEqualTo(ClearSequence);
    }
}
