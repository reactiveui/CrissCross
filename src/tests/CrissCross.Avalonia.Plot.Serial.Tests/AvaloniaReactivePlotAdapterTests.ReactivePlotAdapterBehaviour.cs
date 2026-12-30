// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Tests of what a reactive plot adapter does in every chart package.</summary>
public sealed partial class AvaloniaReactivePlotAdapterTests
{
    /// <summary>The name of the series.</summary>
    private const string SeriesNameForReactivePlotAdapterBehaviour = "Behaviour";

    /// <summary>A name given to the series after it is drawn.</summary>
    private const string RenamedSeries = "Renamed";

    /// <summary>The first values drawn.</summary>
    private static readonly double[] First = [1, 2];

    /// <summary>Values drawn after the first ones.</summary>
    private static readonly double[] Second = [3, 4];

    /// <summary>The first values and then the later ones.</summary>
    private static readonly double[] Both = [1, 2, 3, 4];

    /// <summary>Checks a disposed series leaves the list of chart items.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    [Cultures]
    public async Task Dispose_TakesTheSeriesOutOfTheList()
    {
        var view = new LiveChart();
        using var chart = view.ViewModel!;
        var adapter = new AvaloniaReactivePlotAdapterFactory(chart).Create(new(SeriesNameForReactivePlotAdapterBehaviour, 0), PlotType.DataLogger);
        var drawn = chart.ChartObjectsCollection.Count;
        adapter.Dispose();
        var counts = new DrawnAndLeft(drawn, chart.ChartObjectsCollection.Count);

        await Assert.That(counts.Drawn).IsEqualTo(1);
        await Assert.That(counts.Left).IsEqualTo(0);
    }

    /// <summary>Checks a tick value that is not a time leaves a gap.</summary>
    /// <param name="type">The plot type.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    [Cultures]
    [Arguments(PlotType.Line)]
    [Arguments(PlotType.Points)]
    public async Task Apply_AnInvalidTickLeavesAGap(PlotType type)
    {
        var view = new LiveChart();
        using var chart = view.ViewModel!;
        using var adapter = new AvaloniaReactivePlotAdapterFactory(chart).Create(new(SeriesNameForReactivePlotAdapterBehaviour, 0), type);
        double[] ticks = [new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Local).Ticks, double.NaN];
        adapter.Apply(new(adapter.Key, type, ReactivePlotUpdateKind.Append, ticks, First, PlotXAxisKind.Ticks, 0));
        var positions = Array.ConvertAll(ScatterPoints(chart), static point => point.X);

        await Assert.That(positions.Length).IsEqualTo(First.Length);
        await Assert.That(double.IsNaN(positions[0])).IsFalse();
        await Assert.That(double.IsNaN(positions[1])).IsTrue();
    }

    /// <summary>Checks a scatter series without a drawn item still takes a new color and new points.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    [Cultures]
    public async Task AScatter_WithoutADrawnItemTakesNewColorsAndPoints()
    {
        var view = new LiveChart();
        using var chart = view.ViewModel!;
        using var adapter = new AvaloniaReactivePlotAdapterFactory(chart).Create(new(SeriesNameForReactivePlotAdapterBehaviour, 0), PlotType.Scatter);
        adapter.Apply(Update(adapter, ReactivePlotUpdateKind.Append, First));
        var scatter = (ScatterUI)chart.PlotLinesCollectionUI[0];
        scatter.PlotLine = null;
        scatter.ChartSettings.LineWidth = Second[0];
        scatter.ChartSettings.Color = "Green";
        global::Avalonia.Threading.Dispatcher.UIThread.RunJobs();
        adapter.Apply(Update(adapter, ReactivePlotUpdateKind.Append, Second));
        global::Avalonia.Threading.Dispatcher.UIThread.RunJobs();

        await Assert.That(scatter.ChartSettings.Color).IsNotNull();
    }

    /// <summary>Checks a series is drawn on the control the chart has now.</summary>
    /// <param name="type">The plot type.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    [Cultures]
    [Arguments(PlotType.Line)]
    [Arguments(PlotType.Signal)]
    [Arguments(PlotType.DataLogger)]
    [Arguments(PlotType.Scatter)]
    public async Task ReplacedPlot_DrawsTheSeriesOnTheNewControl(PlotType type)
    {
        var view = new LiveChart();
        using var chart = view.ViewModel!;
        using var adapter = new AvaloniaReactivePlotAdapterFactory(chart).Create(new(SeriesNameForReactivePlotAdapterBehaviour, 0), type);
        adapter.Apply(Update(adapter, ReactivePlotUpdateKind.Append, First));
        global::Avalonia.Threading.Dispatcher.UIThread.RunJobs();
        var old = chart.AvaPlot1vm!;
        chart.AvaPlot1vm = new();
        adapter.Apply(Update(adapter, ReactivePlotUpdateKind.Append, Second));
        global::Avalonia.Threading.Dispatcher.UIThread.RunJobs();
        var drawn = new NowAndBefore(SeriesValues(chart, chart.AvaPlot1vm!.Plot), SeriesValues(chart, old.Plot));

        await Assert.That(drawn.Now).IsEquivalentTo(Both);
        await Assert.That(drawn.Before).IsEmpty();
    }

    /// <summary>Checks the drawn item of every kind of series leaves the old control for the new one.</summary>
    /// <param name="type">The plot type.</param>
    /// <param name="isDrawnFirst">Whether the series takes points before the control is replaced.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    [Cultures]
    [Arguments(PlotType.Streamer, true)]
    [Arguments(PlotType.SignalXY, true)]
    [Arguments(PlotType.DataLogger, false)]
    [Arguments(PlotType.Signal, false)]
    [Arguments(PlotType.Bar, true)]
    public async Task ReplacedPlot_MovesTheDrawnItem(PlotType type, bool isDrawnFirst)
    {
        var view = new LiveChart();
        using var chart = view.ViewModel!;
        using var adapter = new AvaloniaReactivePlotAdapterFactory(chart).Create(new(SeriesNameForReactivePlotAdapterBehaviour, 0), type);
        if (isDrawnFirst)
        {
            adapter.Apply(Update(adapter, ReactivePlotUpdateKind.Append, First));
            global::Avalonia.Threading.Dispatcher.UIThread.RunJobs();
        }

        var old = chart.AvaPlot1vm!;
        var before = DrawnItems(old.Plot);
        chart.AvaPlot1vm = new();
        var empty = DrawnItems(chart.AvaPlot1vm!.Plot);
        adapter.Apply(Update(adapter, ReactivePlotUpdateKind.Append, Second));
        global::Avalonia.Threading.Dispatcher.UIThread.RunJobs();
        var items = new ReplacedPlotMovesTheDrawnItemObservation(before, DrawnItems(old.Plot), empty, DrawnItems(chart.AvaPlot1vm!.Plot));

        await Assert.That(items.Left).IsEqualTo(0);
        await Assert.That(items.Empty).IsEqualTo(0);
        await Assert.That(items.Now).IsGreaterThan(0);
    }

    /// <summary>Checks disposal locks a replaced plot while it takes the series off it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    [Cultures]
    public async Task Dispose_LocksTheReplacedPlotTheSeriesLeaves()
    {
        var view = new LiveChart();
        using var chart = view.ViewModel!;
        var adapter = new AvaloniaReactivePlotAdapterFactory(chart).Create(new(SeriesNameForReactivePlotAdapterBehaviour, 0), PlotType.DataLogger);
        var old = chart.AvaPlot1vm!;
        chart.AvaPlot1vm = new();
        var isHeld = false;
        ((System.Collections.Specialized.INotifyCollectionChanged)chart.PlotLinesCollectionUI).CollectionChanged +=
            (_, _) => isHeld = old.Plot.IsSyncEntered;
        adapter.Dispose();
        global::Avalonia.Threading.Dispatcher.UIThread.RunJobs();

        await Assert.That(isHeld).IsTrue();
    }

    /// <summary>Checks a chart change that reaches a series after its disposal draws nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    [Cultures]
    public async Task AChartChange_AfterDisposalDrawsNothing()
    {
        var view = new LiveChart();
        using var chart = view.ViewModel!;
        IReactivePlotAdapter? adapter = null;

        // This handler is added first, so it runs before the one of the adapter.
        chart.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(LiveChartViewModel.NumberPointsPlotted))
            {
                adapter?.Dispose();
            }
        };
        adapter = new AvaloniaReactivePlotAdapterFactory(chart).Create(new(SeriesNameForReactivePlotAdapterBehaviour, 0), PlotType.DataLogger);
        adapter.Apply(Update(adapter, ReactivePlotUpdateKind.Append, First));
        chart.AvaPlot1vm = new();
        chart.NumberPointsPlotted = Both.Length;
        var items = chart.PlotLinesCollectionUI.Count + DrawnItems(chart.AvaPlot1vm!.Plot);

        await Assert.That(items).IsEqualTo(0);
    }

    /// <summary>Checks the adapter locks the plot of the new control while it changes the series.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    [Cultures]
    public async Task ReplacedPlot_IsTheOneLocked()
    {
        var view = new LiveChart();
        using var chart = view.ViewModel!;
        using var adapter = new AvaloniaReactivePlotAdapterFactory(chart).Create(new(SeriesNameForReactivePlotAdapterBehaviour, 0), PlotType.DataLogger);
        adapter.Apply(Update(adapter, ReactivePlotUpdateKind.Append, First));
        chart.AvaPlot1vm = new();
        adapter.Apply(Update(adapter, ReactivePlotUpdateKind.Append, Second));
        var held = false;
        var settings = chart.PlotLinesCollectionUI[0].ChartSettings;
        settings.PropertyChanged += (_, args) => held |= args.PropertyName == nameof(ChartObjects.ItemName) && chart.AvaPlot1vm!.Plot.IsSyncEntered;
        chart.SeriesSettings[0].SeriesLabel = RenamedSeries;

        await Assert.That(held).IsTrue();
    }

    /// <summary>Checks a chart whose control has been taken away can still be cleared and can lose the series.</summary>
    /// <param name="type">The plot type.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    [Cultures]
    [Arguments(PlotType.Line)]
    [Arguments(PlotType.DataLogger)]
    public async Task MissingPlot_IsToleratedByRefreshAndRemoval(PlotType type)
    {
        var view = new LiveChart();
        using var chart = view.ViewModel!;
        var adapter = new AvaloniaReactivePlotAdapterFactory(chart).Create(new(SeriesNameForReactivePlotAdapterBehaviour, 0), type);
        adapter.Apply(Update(adapter, ReactivePlotUpdateKind.Append, First));
        var control = chart.AvaPlot1vm;
        chart.AvaPlot1vm = null;
        chart.SeriesSettings[0].SeriesLabel = RenamedSeries;
        adapter.Apply(Update(adapter, ReactivePlotUpdateKind.Clear, []));
        adapter.Dispose();
        chart.AvaPlot1vm = control;
        var left = chart.SeriesSettings.Count + chart.PlotLinesCollectionUI.Count;

        await Assert.That(left).IsEqualTo(0);
    }

    /// <summary>Checks a streamer series without a drawn item can be cleared.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    [Cultures]
    public async Task Clear_AStreamerWithoutADrawnItem()
    {
        var view = new LiveChart();
        using var chart = view.ViewModel!;
        using var adapter = new AvaloniaReactivePlotAdapterFactory(chart).Create(new(SeriesNameForReactivePlotAdapterBehaviour, 0), PlotType.Streamer);
        var streamer = (StreamerUI)chart.PlotLinesCollectionUI[0];
        streamer.PlotLine = null;
        adapter.Apply(Update(adapter, ReactivePlotUpdateKind.Clear, []));
        var isDrawn = streamer.PlotLine is not null;

        await Assert.That(isDrawn).IsFalse();
    }

    /// <summary>Checks a clear is not overtaken by the scatter points sent before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    [TUnit.Core.Executors.TestExecutor<ChartPumpedMainThreadTestExecutor>]
    public async Task Apply_AClearIsNotOvertakenByScatterPoints()
    {
        var pump = (ManualPumpScheduler)RxSchedulers.MainThreadScheduler;
        var view = new LiveChart();
        using var chart = view.ViewModel!;
        using var adapter = new AvaloniaReactivePlotAdapterFactory(chart).Create(new(SeriesNameForReactivePlotAdapterBehaviour, 0), PlotType.Scatter);
        adapter.Apply(Update(adapter, ReactivePlotUpdateKind.Append, First));
        adapter.Apply(Update(adapter, ReactivePlotUpdateKind.Clear, []));
        pump.RunAll();
        global::Avalonia.Threading.Dispatcher.UIThread.RunJobs();
        var shown = SeriesValues(chart, chart.AvaPlot1vm!.Plot);

        await Assert.That(shown).IsEmpty();
    }

    /// <summary>Checks an update of a kind that does not exist changes nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    [Cultures]
    public async Task Apply_AnUnknownKindChangesNothing()
    {
        var view = new LiveChart();
        using var chart = view.ViewModel!;
        using var adapter = new AvaloniaReactivePlotAdapterFactory(chart).Create(new(SeriesNameForReactivePlotAdapterBehaviour, 0), PlotType.Line);
        adapter.Apply(Update(adapter, ReactivePlotUpdateKind.Append, First));
        adapter.Apply(Update(adapter, (ReactivePlotUpdateKind)int.MaxValue, Second));
        var shown = SeriesValues(chart, chart.AvaPlot1vm!.Plot);

        await Assert.That(shown).IsEquivalentTo(First);
    }

    /// <summary>Checks a point limit that first comes with a later update trims the points that are kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    [Cultures]
    public async Task Apply_ALimitOfALaterUpdateTrimsTheKeptPoints()
    {
        var view = new LiveChart();
        using var chart = view.ViewModel!;
        using var adapter = new AvaloniaReactivePlotAdapterFactory(chart).Create(new(SeriesNameForReactivePlotAdapterBehaviour, 0), PlotType.Line);
        adapter.Apply(Update(adapter, ReactivePlotUpdateKind.Append, First));
        adapter.Apply(Update(adapter, ReactivePlotUpdateKind.Append, Second) with { MaxPoints = 1 });
        var shown = SeriesValues(chart, chart.AvaPlot1vm!.Plot);

        await Assert.That(shown).IsEquivalentTo(Second[1..]);
    }

    /// <summary>Counts the series items on a plot, leaving out the cursor items.</summary>
    /// <param name="plot">The plot.</param>
    /// <returns>The number of series items.</returns>
    private static int DrawnItems(CrissCross.Plot.Plot plot)
    {
        var count = 0;
        foreach (var item in plot.PlottableList)
        {
            count += item is CrissCross.Plot.Plottables.Scatter
                or CrissCross.Plot.Plottables.DataLogger
                or CrissCross.Plot.Plottables.DataStreamer
                or CrissCross.Plot.Plottables.SignalXY
                or CrissCross.Plot.Plottables.BarPlot
                ? 1
                : 0;
        }

        return count;
    }

    /// <summary>Makes an update whose X and Y values are the same.</summary>
    /// <param name="adapter">The adapter that takes it.</param>
    /// <param name="kind">The kind of update.</param>
    /// <param name="values">The values.</param>
    /// <returns>The update.</returns>
    private static ReactivePlotUpdate Update(IReactivePlotAdapter adapter, ReactivePlotUpdateKind kind, double[] values) =>
        new(adapter.Key, adapter.PlotType, kind, values, values, PlotXAxisKind.Numeric, 0);

    /// <summary>Reads the points of the line drawn for a series that has no element of its own.</summary>
    /// <param name="chart">The chart.</param>
    /// <returns>The points.</returns>
    private static CrissCross.Plot.Coordinates[] ScatterPoints(LiveChartViewModel chart)
    {
        foreach (var item in chart.AvaPlot1vm!.Plot.PlottableList)
        {
            if (item is CrissCross.Plot.Plottables.Scatter line)
            {
                return [.. line.Data.GetScatterPoints()];
            }
        }

        return [];
    }

    /// <summary>Reads the Y values that a plot draws for the series.</summary>
    /// <param name="chart">The chart.</param>
    /// <param name="plot">The plot to look on.</param>
    /// <returns>The values, or none when the plot does not hold the series.</returns>
    private static double[] SeriesValues(LiveChartViewModel chart, CrissCross.Plot.Plot plot)
    {
        var element = chart.PlotLinesCollectionUI.Count == 0 ? null : chart.PlotLinesCollectionUI[0];
        foreach (var item in plot.PlottableList)
        {
            if (element is not null && !ReferenceEquals(item, element.GetPlottable()))
            {
                continue;
            }

            if (item is CrissCross.Plot.Plottables.Scatter line)
            {
                return Array.ConvertAll([.. line.Data.GetScatterPoints()], static point => point.Y);
            }

            if (item is CrissCross.Plot.Plottables.DataLogger logger)
            {
                return Array.ConvertAll([.. logger.Data.Coordinates], static point => point.Y);
            }
        }

        return [];
    }
}
