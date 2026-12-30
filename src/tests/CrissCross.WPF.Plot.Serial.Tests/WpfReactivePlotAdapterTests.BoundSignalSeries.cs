// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Shared.Tests;
using CsCheck;
#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Tests that a signal series bound to a chart shows the same points as any other bound series.</summary>
public sealed partial class WpfReactivePlotAdapterTests
{
    /// <summary>The name of the series.</summary>
    private const string SeriesNameForBoundSignalSeries = "Series";

    /// <summary>The number of random update streams each property draws.</summary>
    private const int Iterations = 80;

    /// <summary>The point limit used by the tests.</summary>
    private const int Limit = 3;

    /// <summary>The largest point limit the property sends.</summary>
    private const int MostPoints = 5;

    /// <summary>The most points the property sends in one update.</summary>
    private const int Batch = 3;

    /// <summary>The most updates the property sends.</summary>
    private const int Steps = 10;

    /// <summary>The points drawn before a limit arrives.</summary>
    private static readonly double[] Drawn = [1, 2, 3, 4, 5];

    /// <summary>The point that brings the limit with it.</summary>
    private static readonly double[] Next = [6];

    /// <summary>The newest points, up to the limit.</summary>
    private static readonly double[] Newest = [4, 5, 6];

    /// <summary>The oldest points, up to the limit.</summary>
    private static readonly double[] Oldest = [1, 2, 3];

    /// <summary>The points that a replace removes.</summary>
    private static readonly double[] Replaced = [10, 11];

    /// <summary>The points that a replace brings, which are earlier than those it removes.</summary>
    private static readonly double[] Replacement = [1, 2];

    /// <summary>Checks a replace of points already drawn leaves only the new points.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Replace_AfterTheFirstPointsAreDrawnShowsOnlyTheNewPoints()
    {
        var shown = Show(
            PlotType.Signal,
            ReactivePlotOverflowStrategy.KeepLatest,
            isQueued: false,
            new ReplaceAfterTheFirstPointsAreDrawnShowsOnlyTheNewPointsKindValuesAndMaxPointsSecond(ReactivePlotUpdateKind.Append, Replaced, null),
            new ReplaceAfterTheFirstPointsAreDrawnShowsOnlyTheNewPointsKindValuesAndMaxPointsSecond(ReactivePlotUpdateKind.Replace, Replacement, null));

        await Assert.That(shown).IsEquivalentTo(Replacement);
    }

    /// <summary>Checks a replace leaves only the new points, even while earlier points are still waiting to be drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Replace_ShowsOnlyTheNewPoints()
    {
        var shown = Show(
            PlotType.Signal,
            ReactivePlotOverflowStrategy.KeepLatest,
            isQueued: true,
            new ReplaceAfterTheFirstPointsAreDrawnShowsOnlyTheNewPointsKindValuesAndMaxPointsSecond(ReactivePlotUpdateKind.Append, Replaced, null),
            new ReplaceAfterTheFirstPointsAreDrawnShowsOnlyTheNewPointsKindValuesAndMaxPointsSecond(ReactivePlotUpdateKind.Replace, Replacement, null));

        await Assert.That(shown).IsEquivalentTo(Replacement);
    }

    /// <summary>Checks a limit that first arrives after the first update trims the chart to the newest points.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ALaterLimit_TrimsToTheNewestPoints()
    {
        var shown = Show(
            PlotType.Signal,
            ReactivePlotOverflowStrategy.KeepLatest,
            isQueued: false,
            new ReplaceAfterTheFirstPointsAreDrawnShowsOnlyTheNewPointsKindValuesAndMaxPointsSecond(ReactivePlotUpdateKind.Append, Drawn, null),
            new ReplaceAfterTheFirstPointsAreDrawnShowsOnlyTheNewPointsKindValuesAndMaxPointsSecond(ReactivePlotUpdateKind.Append, Next, Limit));

        await Assert.That(shown).IsEquivalentTo(Newest);
    }

    /// <summary>Checks a limit that first arrives after the first update keeps the oldest points on the chart when the newest are dropped.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ALaterLimit_DroppingTheNewestKeepsTheOldestPointsOnTheChart()
    {
        var shown = Show(
            PlotType.Signal,
            ReactivePlotOverflowStrategy.DropNewest,
            isQueued: false,
            new ReplaceAfterTheFirstPointsAreDrawnShowsOnlyTheNewPointsKindValuesAndMaxPointsSecond(ReactivePlotUpdateKind.Append, Drawn, null),
            new ReplaceAfterTheFirstPointsAreDrawnShowsOnlyTheNewPointsKindValuesAndMaxPointsSecond(ReactivePlotUpdateKind.Append, Next, Limit));

        await Assert.That(shown).IsEquivalentTo(Oldest);
    }

    /// <summary>Checks a replace leaves only the new points of a data logger, even while earlier ones wait to be drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ADataLogger_ReplaceShowsOnlyTheNewPoints()
    {
        var shown = Show(
            PlotType.DataLogger,
            ReactivePlotOverflowStrategy.KeepLatest,
            isQueued: true,
            new ReplaceAfterTheFirstPointsAreDrawnShowsOnlyTheNewPointsKindValuesAndMaxPointsSecond(ReactivePlotUpdateKind.Append, Replaced, null),
            new ReplaceAfterTheFirstPointsAreDrawnShowsOnlyTheNewPointsKindValuesAndMaxPointsSecond(ReactivePlotUpdateKind.Replace, Replacement, null));

        await Assert.That(shown).IsEquivalentTo(Replacement);
    }

    /// <summary>Checks a limit that first arrives after the first update trims a data logger to the newest points.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ADataLogger_ALaterLimitTrimsToTheNewestPoints()
    {
        var shown = Show(
            PlotType.DataLogger,
            ReactivePlotOverflowStrategy.KeepLatest,
            isQueued: false,
            new ReplaceAfterTheFirstPointsAreDrawnShowsOnlyTheNewPointsKindValuesAndMaxPointsSecond(ReactivePlotUpdateKind.Append, Drawn, null),
            new ReplaceAfterTheFirstPointsAreDrawnShowsOnlyTheNewPointsKindValuesAndMaxPointsSecond(ReactivePlotUpdateKind.Append, Next, Limit));

        await Assert.That(shown).IsEquivalentTo(Newest);
    }

    /// <summary>Checks a data logger that drops the newest points keeps the oldest on its chart.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ADataLogger_ALaterLimitDroppingTheNewestKeepsTheOldestPoints()
    {
        var shown = Show(
            PlotType.DataLogger,
            ReactivePlotOverflowStrategy.DropNewest,
            isQueued: false,
            new ReplaceAfterTheFirstPointsAreDrawnShowsOnlyTheNewPointsKindValuesAndMaxPointsSecond(ReactivePlotUpdateKind.Append, Drawn, null),
            new ReplaceAfterTheFirstPointsAreDrawnShowsOnlyTheNewPointsKindValuesAndMaxPointsSecond(ReactivePlotUpdateKind.Append, Next, Limit));

        await Assert.That(shown).IsEquivalentTo(Oldest);
    }

    /// <summary>Checks a data logger paused on its chart item draws no more points.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Apply_APausedDataLoggerDrawsNoMorePoints()
    {
        using var chart = new LiveChartViewModel(new System.Windows.Controls.Grid());
        using var adapter = new WpfReactivePlotAdapterFactory(chart).Create(new(SeriesNameForBoundSignalSeries, 0), PlotType.DataLogger);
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
        using var chart = new LiveChartViewModel(new System.Windows.Controls.Grid());
        using var adapter = new WpfReactivePlotAdapterFactory(chart).Create(new(SeriesNameForBoundSignalSeries, 0), PlotType.Signal);
        adapter.Apply(new(adapter.Key, PlotType.Signal, ReactivePlotUpdateKind.Append, Drawn, Next, PlotXAxisKind.Numeric, 0));

        var shown = OwnPoints(chart);

        await Assert.That(shown).IsEmpty();
    }

    /// <summary>Checks a bound signal chart draws what a bound line chart draws, for any updates and limits, whether or not its points
    /// wait to be drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Bind_ASignalShowsTheSamePointsAsALine() => await Assert.That(DrawsWhatALineDraws(PlotType.Signal)).IsTrue();

    /// <summary>Checks a bound data logger chart draws what a bound line chart draws, for any updates and limits, whether or not its
    /// points wait to be drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Bind_ADataLoggerShowsTheSamePointsAsALine() => await Assert.That(DrawsWhatALineDraws(PlotType.DataLogger)).IsTrue();

    /// <summary>Draws random update streams on a chart of one kind and on a line chart and compares them.</summary>
    /// <param name="drawn">The kind of series compared with a line.</param>
    /// <returns>Whether every stream drew the same points.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static bool DrawsWhatALineDraws(PlotType drawn)
    {
        var limit = Weighted.Choose(
            Weighted.Of(1, Gen.Const((int?)null)),
            Weighted.Of(1, Gen.Int[1, MostPoints].Select(static value => (int?)value)));
        var kind = Gen.OneOf(
            Gen.Const(ReactivePlotUpdateKind.Append),
            Gen.Const(ReactivePlotUpdateKind.Append),
            Gen.Const(ReactivePlotUpdateKind.Append),
            Gen.Const(ReactivePlotUpdateKind.Replace),
            Gen.Const(ReactivePlotUpdateKind.Clear));
        var step = Gen.Select(kind, Gen.Int[1, Batch], limit, CrissCross.Drawn.Of);

        Gen.Select(step.Array[1, Steps], limit, Gen.Enum<ReactivePlotOverflowStrategy>(), Gen.Bool, Gen.Const(drawn), CrissCross.Drawn.Of).Sample(
            static (steps, visible, overflow, isQueued, type) =>
            {
                var updates = new ReplaceAfterTheFirstPointsAreDrawnShowsOnlyTheNewPointsKindValuesAndMaxPointsSecond[steps.Length];
                var next = 0;
                for (var i = 0; i < steps.Length; i++)
                {
                    var (stepKind, count, maximum) = steps[i];
                    var values = new double[count];
                    for (var j = 0; j < count; j++)
                    {
                        values[j] = next++;
                    }

                    updates[i] = new(stepKind, values, maximum);
                }

                var own = Draw(type, overflow, visible, isQueued, updates);
                var line = Draw(PlotType.Line, overflow, visible, false, updates);
                return own.AsSpan().SequenceEqual(line);
            },
            iter: Iterations,
            threads: 1);
        return true;
    }

    /// <summary>Binds one series to a chart, sends it updates and reads the points drawn.</summary>
    /// <param name="type">The kind of series, a signal or a line.</param>
    /// <param name="overflow">Which points a limit discards.</param>
    /// <param name="visible">The point limit of the binding.</param>
    /// <param name="isQueued">Whether the work of the chart waits until every update has been sent.</param>
    /// <param name="steps">The updates, whose values are also their X values.</param>
    /// <returns>The Y values drawn.</returns>
    private static double[] Draw(
        PlotType type,
        ReactivePlotOverflowStrategy overflow,
        int? visible,
        bool isQueued,
        ReplaceAfterTheFirstPointsAreDrawnShowsOnlyTheNewPointsKindValuesAndMaxPointsSecond[] steps)
    {
        var pump = new ManualPumpScheduler();
        var previous = RxSchedulers.TaskpoolScheduler;
        if (isQueued)
        {
            RxSchedulers.TaskpoolScheduler = pump;
        }

        try
        {
            using var chart = new LiveChartViewModel(new System.Windows.Controls.Grid());
            var key = new PlotSeriesKey(SeriesNameForBoundSignalSeries, 0);
            using var updates = new Signal<ReactivePlotUpdate>();
            var options = new ReactivePlotBindingOptions { UiScheduler = ImmediateScheduler.Instance, OverflowStrategy = overflow, MaxVisiblePoints = visible };
            var binder = new ReactivePlotBinder(new WpfReactivePlotAdapterFactory(chart));
            using var connection = binder.Bind([ReactivePlotSource.FromUpdates(key, type, updates)], options);
            foreach (var (kind, values, maxPoints) in steps)
            {
                updates.OnNext(new(key, type, kind, values, values, PlotXAxisKind.Numeric, 0, maxPoints));
            }

            pump.RunAll();
            return type == PlotType.Line ? LinePoints(chart) : OwnPoints(chart);
        }
        finally
        {
            RxSchedulers.TaskpoolScheduler = previous;
        }
    }

    /// <summary>Reads the points of a signal or data logger series of a chart, which holds points of its own.</summary>
    /// <param name="chart">The chart.</param>
    /// <returns>The Y values, none if the chart has no such series yet.</returns>
    private static double[] OwnPoints(LiveChartViewModel chart)
    {
        if (chart.PlotLinesCollectionUI.Count == 0)
        {
            return [];
        }

        var series = chart.PlotLinesCollectionUI[0];
        var logger = series is SignalUI signal ? signal.PlotLine : ((DataLoggerUI)series).PlotLine;
        return Array.ConvertAll([.. logger!.Data.Coordinates], static point => point.Y);
    }

    /// <summary>Reads the points of the line series of a chart.</summary>
    /// <param name="chart">The chart.</param>
    /// <returns>The Y values, none if the chart draws no line.</returns>
    private static double[] LinePoints(LiveChartViewModel chart) =>
        Array.Find([.. chart.WpfPlot1vm!.Plot.PlottableList], static item => item is CrissCross.Plot.Plottables.Scatter { IsVisible: true })
            is CrissCross.Plot.Plottables.Scatter line
            ? Array.ConvertAll([.. line.Data.GetScatterPoints()], static point => point.Y)
            : [];

    /// <summary>Binds one signal series to a chart, sends it updates and reads the points drawn.</summary>
    /// <param name="type">The kind of series.</param>
    /// <param name="overflow">Which points a limit discards.</param>
    /// <param name="isQueued">Whether the points wait to be drawn until every update has been sent.</param>
    /// <param name="steps">The updates, whose values are also their X values.</param>
    /// <returns>The Y values drawn.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static double[] Show(
        PlotType type,
        ReactivePlotOverflowStrategy overflow,
        bool isQueued,
        params ReplaceAfterTheFirstPointsAreDrawnShowsOnlyTheNewPointsKindValuesAndMaxPointsSecond[] steps)
    {
        var pump = new ManualPumpScheduler();
        if (isQueued)
        {
            RxSchedulers.TaskpoolScheduler = pump;
        }

        using var chart = new LiveChartViewModel(new System.Windows.Controls.Grid());
        var key = new PlotSeriesKey(SeriesNameForBoundSignalSeries, 0);
        using var updates = new Signal<ReactivePlotUpdate>();
        var options = new ReactivePlotBindingOptions { UiScheduler = ImmediateScheduler.Instance, OverflowStrategy = overflow };
        var binder = new ReactivePlotBinder(new WpfReactivePlotAdapterFactory(chart));
        using var connection = binder.Bind([ReactivePlotSource.FromUpdates(key, type, updates)], options);
        foreach (var (kind, values, maxPoints) in steps)
        {
            updates.OnNext(new(key, type, kind, values, values, PlotXAxisKind.Numeric, 0, maxPoints));
        }

        pump.RunAll();
        return OwnPoints(chart);
    }
}
