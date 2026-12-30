// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="MauiReactivePlotAdapter"/>.</summary>
public sealed class MauiReactivePlotAdapterPropertyTests
{
    /// <summary>The largest number of series.</summary>
    private const int SeriesCount = 4;

    /// <summary>The largest number of values of an update.</summary>
    private const int Batch = 4;

    /// <summary>The largest number of steps.</summary>
    private const int Steps = 10;

    /// <summary>The largest point limit.</summary>
    private const int Limit = 3;

    /// <summary>The number of kinds of setting change.</summary>
    private const int Settings = 14;

    /// <summary>Gets a generator of the values of an update.</summary>
    private static Gen<double[]> Values { get; } = Gen.Int[0, Steps].Select(static value => (double)value).Array[1, Batch];

    /// <summary>Gets a generator of update kinds, mostly ones that add data.</summary>
    private static Gen<ReactivePlotUpdateKind> Kinds { get; } =
        Gen.OneOf(ReactivePlotUpdateKind.Append, ReactivePlotUpdateKind.Append, ReactivePlotUpdateKind.Replace, ReactivePlotUpdateKind.Clear);

    /// <summary>Checks a series drawn from a snapshot shows the kept points, up to its limit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SnapshotSeries_ShowTheKeptPoints()
    {
        var type = Gen.OneOf(PlotType.Line, PlotType.Area, PlotType.Points, PlotType.StepLine, PlotType.Scatter);
        var update = Gen.Select(Kinds, Values, static (kind, values) => new GeneratedUpdate(kind, values));

        Gen.Select(type, update.Array[1, Steps], Gen.Int[0, Limit], Drawn.Of).Sample(
            static (plotType, updates, limit) =>
            {
                using var chart = new LiveChartViewModel(null);
                using var adapter = new MauiReactivePlotAdapterFactory(chart).Create(new(PlotGenerators.Series, 0), plotType);
                int? maximum = limit == 0 ? null : limit;
                List<double> expected = [];
                foreach (var (kind, values) in updates)
                {
                    adapter.Apply(new(adapter.Key, plotType, kind, values, values, PlotXAxisKind.Numeric, 0));
                    if (kind != ReactivePlotUpdateKind.Append)
                    {
                        expected.Clear();
                    }

                    if (kind != ReactivePlotUpdateKind.Clear)
                    {
                        expected.AddRange(values);
                    }
                }

                chart.SeriesSettings[0].MaxPoints = maximum;
                expected.RemoveRange(0, Math.Max(0, expected.Count - (maximum ?? expected.Count)));
                var scatter = Array.Find(PlotGenerators.ItemsOf(chart.MauiPlot1vm!), static item => item is CrissCross.Plot.Plottables.Scatter { IsVisible: true });
                if (updates[^1].Kind == ReactivePlotUpdateKind.Clear)
                {
                    return true;
                }

                // A step line draws extra corner points, so only its source points are counted by their values.
                var drawn = PlotGenerators.PointsOf((CrissCross.Plot.Plottables.Scatter)scatter!);
                return plotType == PlotType.StepLine
                    ? drawn.Length >= expected.Count
                    : PlotGenerators.Matches(Array.ConvertAll(drawn, static point => point.Y), expected);
            },
            iter: PlotGenerators.ChartIterations * Batch,
            threads: 1);
    }

    /// <summary>Checks any mix of updates, setting changes and chart changes keeps the chart consistent.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnySequence_LeavesNothingBehindWhenDisposed()
    {
        var step = Gen.Select(Kinds, Values, Gen.Enum<PlotXAxisKind>(), Gen.Int[0, Settings - 1], Gen.Int[0, Limit], Drawn.Of);

        Gen.Select(Gen.Enum<PlotType>(), step.Array[1, Steps], Drawn.Of).Sample(
            static (plotType, steps) =>
            {
                using var chart = new LiveChartViewModel(null);
                var factory = new MauiReactivePlotAdapterFactory(chart);
                var adapter = factory.Create(new(PlotGenerators.Series, 0), plotType);
                var time = 0.0;
                foreach (var (kind, values, axisKind, change, number) in steps)
                {
                    Change(chart, chart.SeriesSettings[0], change, number);
                    var x = new double[values.Length];
                    for (var i = 0; i < x.Length; i++)
                    {
                        x[i] = ++time;
                    }

                    var update = factory.ConfigureUpdate(new(adapter.Key, plotType, kind, x, values, axisKind, 0));
                    adapter.Apply(update);
                    Change(chart, chart.SeriesSettings[0], change, number);
                }

                adapter.Dispose();
                adapter.Dispose();
                var isRejected = false;
                try
                {
                    adapter.Apply(new(adapter.Key, plotType, ReactivePlotUpdateKind.Append, [1], [1], PlotXAxisKind.Numeric, 0));
                }
                catch (ObjectDisposedException)
                {
                    isRejected = true;
                }

                return isRejected
                    && chart.SeriesSettings.Count == 0
                    && chart.PlotLinesCollectionUI.Count == 0
                    && chart.ChartObjectsCollection.Count == 0;
            },
            iter: PlotGenerators.ChartIterations * Steps,
            threads: 1);
    }

    /// <summary>Checks a setting change still reaches an element whose owner has taken its drawn item away.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ASettingChange_ReachesAnElementWithoutADrawnItem()
    {
        using var chart = new LiveChartViewModel(null);
        using var adapter = new MauiReactivePlotAdapterFactory(chart).Create(new(PlotGenerators.Series, 0), PlotType.Scatter);
        adapter.Apply(new(adapter.Key, PlotType.Scatter, ReactivePlotUpdateKind.Append, [1], [1], PlotXAxisKind.Numeric, 0));
        var scatter = (ScatterUI)chart.PlotLinesCollectionUI[0];
        scatter.PlotLine = null;
        chart.SeriesSettings[0].LineWidth = Limit;

        await Assert.That(scatter.ChartSettings.LineWidth).IsEqualTo(Limit);
    }

    /// <summary>Checks an unknown streamer view or plot type is rejected.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnknownValues_AreRejected() =>
        await Assert.That(static () => Gen.Int[Settings, int.MaxValue].Sample(
            static value =>
            {
                using var chart = new LiveChartViewModel(null);
                var factory = new MauiReactivePlotAdapterFactory(chart);
                var isTypeRejected = false;
                try
                {
                    _ = factory.Create(new(PlotGenerators.Series, 0), (PlotType)value);
                }
                catch (ArgumentOutOfRangeException)
                {
                    isTypeRejected = true;
                }

                using var adapter = factory.Create(new(PlotGenerators.Series, 0), PlotType.Streamer);
                adapter.Apply(new(adapter.Key, PlotType.Streamer, ReactivePlotUpdateKind.Append, [1], [1], PlotXAxisKind.Numeric, 0));
                try
                {
                    chart.SeriesSettings[0].StreamerViewMode = (StreamerViewMode)value;
                }
                catch (ArgumentOutOfRangeException)
                {
                    return isTypeRejected;
                }

                return false;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks the factory gives each series the next color of a repeating list, and keeps its point limit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Factory_RepeatsColorsAndKeepsLimits() =>
        await Assert.That(static () => Gen.Select(Gen.Int[1, Steps], Gen.Int[1, Limit], Drawn.Of).Sample(
            static (count, limit) =>
            {
                using var chart = new LiveChartViewModel(null);
                var factory = new MauiReactivePlotAdapterFactory(chart);
                var adapters = new IReactivePlotAdapter[count];
                for (var i = 0; i < count; i++)
                {
                    adapters[i] = factory.Create(new("series", i), PlotType.Line);
                }

                var first = chart.SeriesSettings[0];
                first.MaxPoints = limit;
                ReactivePlotUpdate update = new(first.Key, PlotType.Line, ReactivePlotUpdateKind.Append, [1], [1], PlotXAxisKind.Numeric, 0);
                var unknown = update with { Key = new("other", 0) };
                var isRight = factory.ConfigureUpdate(update).MaxPoints == limit && factory.ConfigureUpdate(unknown) == unknown;
                foreach (var adapter in adapters)
                {
                    adapter.Dispose();
                }

                return isRight;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks disposing series takes their items out of every collection of the chart.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_RemovesTheItemsOfTheSeries()
    {
        var type = Gen.OneOf(PlotType.Scatter, PlotType.DataLogger, PlotType.Streamer);

        type.Array[1, SeriesCount].Sample(
            static types =>
            {
                using var chart = new LiveChartViewModel(null);
                var factory = new MauiReactivePlotAdapterFactory(chart);
                var adapters = new IReactivePlotAdapter[types.Length];
                for (var i = 0; i < types.Length; i++)
                {
                    adapters[i] = factory.Create(new("series", i), types[i]);
                }

                var isAdded = chart.ChartObjectsCollection.Count == types.Length;
                foreach (var adapter in adapters)
                {
                    adapter.Dispose();
                }

                return isAdded
                    && chart.PlotLinesCollectionUI.Count == 0
                    && chart.ChartObjectsCollection.Count == 0
                    && chart.SeriesSettings.Count == 0;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1);
    }

    /// <summary>Makes one change to the settings of a series or of the chart.</summary>
    /// <param name="chart">The chart.</param>
    /// <param name="series">The series settings.</param>
    /// <param name="change">The kind of change.</param>
    /// <param name="number">A small number that picks the new value.</param>
    private static void Change(LiveChartViewModel chart, ReactivePlotSeriesSettings series, int change, int number)
    {
        var isOn = number % Batch > 0 && number < Limit;
        Action[] changes =
        [
            () => series.Color = isOn ? PlotGenerators.Hex : PlotGenerators.Red,
            () => series.LineWidth = number,
            () => series.MarkerSize = number,
            () => series.LineMode = (PlotLineMode)number,
            () => series.BaselineMode = (PlotBaselineMode)(number % Limit),
            () => series.ShowInLegend = isOn,
            () => series.IsVisible = isOn,
            () => series.IsPaused = number == Limit,
            () => series.MaxPoints = number == 0 ? null : number,
            () => series.IsCrossHairVisible = isOn,
            () => series.StreamerViewMode = (StreamerViewMode)number,
            () => chart.NumberPointsPlotted = number,
            () => chart.UseFixedNumberOfPoints = isOn,
            () =>
            {
                foreach (var item in chart.ChartObjectsCollection)
                {
                    item.IsChecked = !item.IsChecked;
                    item.IsCrossHairVisible = !item.IsCrossHairVisible;
                }
            },
        ];
        changes[change]();
    }
}
