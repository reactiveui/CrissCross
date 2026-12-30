// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if PLOT_AVALONIA
using Avalonia.Threading;
using Grid = Avalonia.Controls.Grid;
#else
using Grid = System.Windows.Controls.Grid;
#endif

#if PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot.Tests;
#else
namespace CrissCross.WPF.Plot.Tests;
#endif

/// <summary>Compares what the binder hands to its adapters with plain models of retention, batching and checking.</summary>
[TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
public sealed partial class ReactivePlotBinderPropertyTests
{
    /// <summary>The number of random runs that each build a chart.</summary>
    private const int ChartIterations = 25;

    /// <summary>Checks both ways of binding to a chart draw one series for each source, on that chart.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Bind_ToAChart_DrawsOneSeriesForEachSource() =>
        await Assert.That(static () => Gen.Select(Gen.Int[1, LargestBatch], Gen.Bool, Drawn.Of).Sample(
            static (series, hasOptions) =>
            {
                using var chart = new LiveChartViewModel(new Grid());
                var sources = new IReactivePlotSource[series];
                for (var i = 0; i < series; i++)
                {
                    PlotSeriesKey key = new($"{Name}{i}", 0);
                    ReactivePlotUpdate update = new(key, PlotType.Signal, ReactivePlotUpdateKind.Append, [1], [1], PlotXAxisKind.Numeric, 0);
                    sources[i] = ReactivePlotSource.FromUpdates(key, PlotType.Signal, Sequences.Stream([update]));
                }

                using var connection = BindToChart(new ReactivePlotBinder(), chart, sources, hasOptions);
                var drawn = chart.PlotLinesCollectionUI.Count == series;
#if PLOT_AVALONIA

                    // A queued redraw holds its plot until the UI thread runs it.
                Dispatcher.UIThread.RunJobs();
#endif
                return drawn;
            },
            iter: ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Binds sources to a chart through the interface.</summary>
    /// <param name="binder">The binder.</param>
    /// <param name="chart">The chart.</param>
    /// <param name="sources">The sources.</param>
    /// <param name="hasOptions">Whether to pass options.</param>
    /// <returns>The connection.</returns>
    internal static IReactivePlotConnection BindToChart(IReactivePlotBinder binder, LiveChartViewModel chart, IReactivePlotSource[] sources, bool hasOptions) =>
        hasOptions
            ? binder.Bind(chart, sources, new ReactivePlotBindingOptions { UiScheduler = ImmediateScheduler.Instance })
            : binder.Bind(chart, sources);
}
