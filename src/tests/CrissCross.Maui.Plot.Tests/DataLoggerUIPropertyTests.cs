// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="DataLoggerUI"/>.</summary>
public sealed partial class DataLoggerUIPropertyTests
{
    /// <summary>A point limit that the tests never reach.</summary>
    private const int Unlimited = 9;

    /// <summary>One value.</summary>
    private static readonly double[] One = [1];

    /// <summary>Two values.</summary>
    private static readonly double[] Pair = [1, 2];

    /// <summary>Checks the logger keeps the newest values up to the limit of the latest batch.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Batches_KeepTheNewestValues() =>
        await Assert.That(static () => Gen.Select(PlotGenerators.Value.Array[1, BatchCount], Gen.Int[1, BatchCount], Drawn.Of).Array[1, BatchCount].Sample(
            static batches =>
            {
                using var data = new Signal<CappedSeriesValues>();
                using var plot = new PlotControl();
                using var series = new DataLoggerUI(plot, data, PlotGenerators.Hex);
                List<double> expected = [];
                foreach (var (values, limit) in batches)
                {
                    data.OnNext(new(PlotGenerators.Series, values, 0, limit));
                    expected.AddRange(values);
                    expected.RemoveRange(0, Math.Max(0, expected.Count - limit));
                }

                return PlotGenerators.Matches(Array.ConvertAll(PlotGenerators.PointsOf(series.PlotLine!), static point => point.Y), expected)
                    && series.ChartSettings.ItemName == PlotGenerators.Series;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies every constructor keeps its flags, and data without a name, values or a limit is skipped.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructors_KeepTheirFlagsAndSkipUnusableData() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, PlotGenerators.Color, Drawn.Of).Sample(
            static (auto, manual, points, color) =>
            {
                using var data = new Signal<CappedSeriesValues>();
                using var named = new Signal<PlotSeriesPoints>();
                using var plot = new PlotControl();
                DataLoggerUI[] live =
                [
                    new(plot, data, color),
                    new(plot, data, color, auto),
                    new(plot, data, color, auto, manual),
                    new(plot, data, color, auto, manual, points),
                ];
                DataLoggerUI[] still =
                [
                    new(plot, named, color),
                    new(plot, named, color, auto),
                    new(plot, named, color, auto, manual),
                    new(plot, named, color, auto, manual, points),
                ];
                named.OnNext(new(PlotGenerators.Series, null, One, 0));
                data.OnNext(new(null, One, 0, Unlimited));
                data.OnNext(new(PlotGenerators.Series, null, 0, Unlimited));
                data.OnNext(new(PlotGenerators.Series, [], 0, Unlimited));
                data.OnNext(new(PlotGenerators.Series, One, 0, 0));
                data.OnNext(new(PlotGenerators.Series, Pair, 0, Unlimited));
                data.OnNext(new(PlotGenerators.Series, One, 0, Unlimited));
                live[0].ChartSettings.IsPaused = true;
                data.OnNext(new(PlotGenerators.Series, One, 0, Unlimited));

                var sent = Pair.Length + One.Length;
                var isRight = live[0].PlotLine!.Data.Coordinates.Count == sent
                    && live[1].PlotLine!.Data.Coordinates.Count == sent + One.Length
                    && live[1].AutoScale == auto
                    && live[2].ManualScale == manual
                    && still[0].AutoScale
                    && still[1].AutoScale == auto
                    && still[3].ManualScale == manual
                    && Array.TrueForAll(still, static series => series.PlotLine!.Data.Coordinates.Count == 0 && series.ChartSettings.ItemName == PlotGenerators.Series);
                Array.ForEach(live, static series => series.Dispose());
                Array.ForEach(still, static series => series.Dispose());

                return isRight;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks another source can be added by hand, and the mode is kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UpdateDataLogger_AddsTheValuesOfAnotherSource() =>
        await Assert.That(static () => Gen.Select(PlotGenerators.Value.Array[1, BatchCount], Gen.Int, Drawn.Of).Sample(
            static (values, mode) =>
            {
                using var data = new Signal<CappedSeriesValues>();
                using var other = new Signal<CappedSeriesValues>();
                using var plot = new PlotControl();
                using var series = new DataLoggerUI(plot, data, PlotGenerators.Hex);
                series.UpdateDataLogger(other);
                other.OnNext(new(PlotGenerators.Series, values, 0, Unlimited));
                series.Mode = mode;
                return series.PlotLine!.Data.Coordinates.Count == values.Length && series.Mode == mode;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks disposing without releasing managed resources keeps the data subscription.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DisposeOfUnmanagedPart_KeepsTheData()
    {
        using var data = new Signal<CappedSeriesValues>();
        using var series = new DataLoggerUI(new(), data, PlotGenerators.Hex);
        data.OnNext(new(PlotGenerators.Series, Pair, 0, Unlimited));
        var count = series.PlotLine!.Data.Coordinates.Count;

        await Assert.That(count).IsEqualTo(Pair.Length);
    }
}
