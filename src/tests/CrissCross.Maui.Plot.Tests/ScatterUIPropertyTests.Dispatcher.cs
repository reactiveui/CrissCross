// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="ScatterUI"/>.</summary>
public sealed partial class ScatterUIPropertyTests
{
    /// <summary>The lower limit that an axis starts with.</summary>
    private const int LowerLimit = 100;

    /// <summary>The upper limit that an axis starts with.</summary>
    private const int UpperLimit = 200;

    /// <summary>One point.</summary>
    private static readonly double[] One = [1];

    /// <summary>Two values.</summary>
    private static readonly double[] Pair = [1, 2];

    /// <summary>Checks new data replaces the points and keeps the color, sizes, visibility and axis of the series.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InsertData_ReplacesPointsAndKeepsAppearance() =>
        await Assert.That(() => Gen.Select(PlotGenerators.Points.Array[1, Several], PlotGenerators.Color, Gen.Bool, Drawn.Of).Sample(
            static (batches, color, isHidden) =>
            {
                using var data = new Signal<PlotSeriesPoints>();
                using var plot = new PlotControl();
                using var series = new ScatterUI(plot, data, color);
                var axis = plot.Plot.Axes.AddRightAxis();
                series.PlotLine!.Axes.YAxis = axis;
                series.ChartSettings.Visibility = isHidden ? "Invisible" : "Visible";
                var expected = ChartObjects.ParseSeriesColor(color);
                foreach (var batch in batches)
                {
                    data.OnNext(new(PlotGenerators.Series, PlotGenerators.XsOf(batch), PlotGenerators.YsOf(batch), 0));
                    var isSame = PlotGenerators.Matches(PlotGenerators.PointsOf(series.PlotLine), Array.ConvertAll(batch, static p => new Coordinates(p.X, p.Y)));
                    if (!isSame)
                    {
                        return false;
                    }
                }

                var isDrawn = series.PlotLine.MarkerStyle.FillColor.Equals(expected)
                    && series.PlotLine.IsVisible != isHidden;

                // Settings changed after new data still reach the line that is drawn.
                series.ChartSettings.Color = PlotGenerators.Hex;
                series.ChartSettings.Visibility = "Visible";
                var drawn = (CrissCross.Plot.Plottables.Scatter)Array.Find(PlotGenerators.ItemsOf(plot), static item => item is CrissCross.Plot.Plottables.Scatter)!;
                return isDrawn
                    && drawn.IsVisible
                    && drawn.LineStyle.Color.Equals(ChartObjects.ParseSeriesColor(PlotGenerators.Hex))
                    && !series.PlotLine.LineStyle.IsVisible
                    && ReferenceEquals(series.PlotLine.Axes.YAxis, axis)
                    && ReferenceEquals(series.Axes.YAxis, axis)
                    && Array.FindAll(PlotGenerators.ItemsOf(plot), item => ReferenceEquals(item, series.PlotLine)).Length == 1;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks a short Y list is rejected and leaves the points as they were.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InsertData_RejectsAShortYList()
    {
        using var plot = new PlotControl();
        using var series = new ScatterUI(plot, new PlotSeriesPoints(PlotGenerators.Series, Pair, Pair, 0), PlotGenerators.Red);
        List<double> shortList = [1];
        double[] shortArray = [1];
        var rejected = 0;
        IList<double>[] shortValues = [shortList, shortArray];
        foreach (var values in shortValues)
        {
            try
            {
                series.InsertData(Pair, values);
            }
            catch (ArgumentOutOfRangeException)
            {
                rejected++;
            }
        }

        var isStillDrawn = Array.IndexOf(PlotGenerators.ItemsOf(plot), series.PlotLine) >= 0;
        series.InsertData(One, Pair);
        var kept = new RejectedIsStillDrawnAndPoints(rejected, isStillDrawn, PlotGenerators.PointsOf(series.PlotLine!));

        await Assert.That(kept.Rejected).IsEqualTo(Pair.Length);
        await Assert.That(kept.IsStillDrawn).IsTrue();
        await Assert.That(kept.Points.Length).IsEqualTo(1);
        await Assert.That(kept.Points[0].Equals(new(1, 1))).IsTrue();
    }

    /// <summary>Checks the axis limits of the series follow the data with a margin of 1.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NewData_ScalesTheAxesOfTheSeries() =>
        await Assert.That(static () => Gen.Select(PlotGenerators.Points, Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (points, auto, manual) =>
            {
                using var data = new Signal<PlotSeriesPoints>();
                using var plot = new PlotControl();
                using var series = new ScatterUI(plot, data, PlotGenerators.Red, auto, manual);
                var axis = plot.Plot.Axes.AddRightAxis();
                series.PlotLine!.Axes.YAxis = axis;
                plot.Plot.Axes.SetLimitsY(LowerLimit, UpperLimit, axis);
                var y = PlotGenerators.YsOf(points);
                data.OnNext(new(PlotGenerators.Series, PlotGenerators.XsOf(points), y, 0));
                var (min, max) = auto || manual ? new NewDataScalesTheAxesOfTheSeriesObservation(
                    PlotGenerators.Smallest(y) - 1,
                    PlotGenerators.Largest(y) + 1) : new NewDataScalesTheAxesOfTheSeriesObservation(LowerLimit, UpperLimit);
                return PlotGenerators.IsNear(axis.Min, min) && PlotGenerators.IsNear(axis.Max, max);
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks data that cannot be scaled leaves the limits, and unusable or paused data is ignored.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnusableData_IsIgnored()
    {
        using var data = new Signal<PlotSeriesPoints>();
        using var plot = new PlotControl();
        using var series = new ScatterUI(plot, data, PlotGenerators.Red);
        var bottom = plot.Plot.Axes.Bottom;
        plot.Plot.Axes.SetLimitsX(LowerLimit, UpperLimit, bottom);
        data.OnNext(new(PlotGenerators.Series, [double.NaN], One, 0));
        data.OnNext(new(PlotGenerators.Series, One, [double.NaN], 0));
        var isUnscaled = PlotGenerators.IsNear(bottom.Max, UpperLimit);
        data.OnNext(new(null, One, One, 0));
        data.OnNext(new(PlotGenerators.Series, null, One, 0));
        data.OnNext(new(PlotGenerators.Series, One, null!, 0));
        data.OnNext(new(PlotGenerators.Series, [], One, 0));
        data.OnNext(new(PlotGenerators.Series, One, [], 0));
        data.OnNext(new(PlotGenerators.Series, One, Pair, 0));
        series.ChartSettings.IsPaused = true;
        data.OnNext(new(PlotGenerators.Series, Pair, Pair, 0));
        var observed = new IsUnscaledAndPoints(isUnscaled, PlotGenerators.PointsOf(series.PlotLine!));

        await Assert.That(observed.IsUnscaled).IsTrue();
        await Assert.That(observed.Points.Length).IsEqualTo(1);
        await Assert.That(observed.Points[0].X).IsEqualTo(1);
    }

    /// <summary>Checks every constructor keeps its flags and name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructors_KeepTheirFlagsAndName() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Bool, Gen.OneOf(Gen.Const(default(string)), PlotGenerators.Name.Select(static value => (string?)value)), Drawn.Of).Sample(
            static (auto, manual, name) =>
            {
                using var data = new Signal<PlotSeriesPoints>();
                using var plot = new PlotControl();
                using var live = new ScatterUI(plot, data, PlotGenerators.Red);
                using var scaled = new ScatterUI(plot, data, PlotGenerators.Red, auto);
                using var both = new ScatterUI(plot, data, PlotGenerators.Red, auto, manual);
                using var still = new ScatterUI(plot, new PlotSeriesPoints(name, One, One, 0), PlotGenerators.Red);
                using var stillScaled = new ScatterUI(plot, new PlotSeriesPoints(name, One, One, 0), PlotGenerators.Red, auto);
                using var stillBoth = new ScatterUI(plot, new PlotSeriesPoints(name, One, One, 0), PlotGenerators.Red, auto, manual);
                data.OnNext(new(name, One, One, 0));
                var expected = name ?? "---";
                return live.AutoScale && scaled.AutoScale == auto && both.ManualScale == manual
                    && still.AutoScale && stillScaled.AutoScale == auto && stillBoth.ManualScale == manual
                    && live.ChartSettings.ItemName == expected && still.ChartSettings.ItemName == expected
                    && ReferenceEquals(still.Plot, plot);
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks a new scatter plot and another source can be added by hand, and the mode is kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateScatterAndUpdateScatter_ShowTheNewData() =>
        await Assert.That(static () => Gen.Select(PlotGenerators.Color, PlotGenerators.Points, Gen.Int, Drawn.Of).Sample(
            static (color, points, mode) =>
            {
                using var data = new Signal<PlotSeriesPoints>();
                using var other = new Signal<PlotSeriesPoints>();
                using var plot = new PlotControl();
                using var series = new ScatterUI(plot, data, color);
                series.CreateScatter(color);
                var start = PlotGenerators.PointsOf(series.PlotLine!);
                series.UpdateScatter(other);
                other.OnNext(new(PlotGenerators.Series, PlotGenerators.XsOf(points), PlotGenerators.YsOf(points), 0));
                series.Mode = mode;
                return start.Length == 1
                    && series.PlotLine!.Color.Equals(ChartObjects.ParseSeriesColor(color))
                    && PlotGenerators.PointsOf(series.PlotLine).Length == points.Length
                    && series.Mode == mode;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks disposing without releasing managed resources keeps the data subscription.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DisposeOfUnmanagedPart_KeepsTheData()
    {
        using var data = new Signal<PlotSeriesPoints>();
        using var series = new ScatterUI(new(), data, PlotGenerators.Red);
        data.OnNext(new(PlotGenerators.Series, Pair, Pair, 0));
        var count = PlotGenerators.PointsOf(series.PlotLine!).Length;

        await Assert.That(count).IsEqualTo(Pair.Length);
    }
}
