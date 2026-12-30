// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="StreamerUI"/>.</summary>
public sealed class StreamerUIPropertyTests
{
    /// <summary>The number of points that a streamer holds.</summary>
    private const int Capacity = 4;

    /// <summary>The largest number of samples in a batch.</summary>
    private const int BatchSize = 12;

    /// <summary>The sampling frequency whose period is half a second with four samples.</summary>
    private const int Frequency = 2;

    /// <summary>A value that only a chosen streamer keeps.</summary>
    private const int Marked = 7;

    /// <summary>One value.</summary>
    private static readonly double[] One = [1];

    /// <summary>Two values.</summary>
    private static readonly double[] Pair = [1, 2];

    /// <summary>Checks the streamer takes the newest values of every batch, also after its buffer grows.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Batches_FillTheStreamerWithTheNewestValues() =>
        await Assert.That(static () => Gen.Select(PlotGenerators.Value.Array[1, BatchSize], Gen.Int[1, Capacity], Gen.Int[1, BatchSize], Drawn.Of).Sample(
            static (values, capacity, grown) =>
            {
                using var data = new Signal<PlotSeriesPoints>();
                using var plot = new PlotControl();
                using var series = new StreamerUI(plot, data, Frequency, Capacity, capacity, PlotGenerators.Hex);
                var isSpaced = PlotGenerators.IsNear(series.PlotLine!.Period, (double)Frequency / Capacity);
                series.PlotLine.Data = new(new double[grown]);
                data.OnNext(new(PlotGenerators.Series, values, values, 0));
                var count = Math.Min(values.Length, grown);
                return isSpaced
                    && series.PlotLine.Data.Length == grown
                    && series.PlotLine.Data.Data.AsSpan(0, count).SequenceEqual(values.AsSpan(values.Length - count))
                    && series.ChartSettings.ItemName == PlotGenerators.Series;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks every constructor keeps its flags, and unusable or paused batches are ignored.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructors_KeepTheirFlagsAndSkipUnusableData() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Gen.UInt[1, 9], Drawn.Of).Sample(
            static (auto, manual, isFixed, samples) =>
            {
                using var data = new Signal<PlotSeriesPoints>();
                using var plot = new PlotControl();
                using var basic = new StreamerUI(plot, data, 1, samples, Capacity, PlotGenerators.Red);
                using var scaled = new StreamerUI(plot, data, 1, samples, Capacity, PlotGenerators.Red, auto);
                var options = new StreamerUIOptions { AutoScale = auto, ManualScale = manual, FixedPoints = isFixed };
                using var chosen = new StreamerUI(plot, data, 1, samples, Capacity, PlotGenerators.Red, options);
                data.OnNext(new(null, One, One, 0));
                data.OnNext(new(PlotGenerators.Series, One, null, 0));
                data.OnNext(new(PlotGenerators.Series, null!, One, 0));
                data.OnNext(new(PlotGenerators.Series, One, [], 0));
                data.OnNext(new(PlotGenerators.Series, [], One, 0));
                data.OnNext(new(PlotGenerators.Series, Pair, One, 0));
                basic.ChartSettings.IsPaused = true;
                data.OnNext(new(PlotGenerators.Series, One, [Marked], 0));

                return basic.AutoScale
                    && scaled.AutoScale == auto
                    && chosen.AutoScale == auto
                    && chosen.ManualScale == manual
                    && chosen.UseFixedNumberOfPoints == isFixed
                    && Array.TrueForAll(basic.PlotLine!.Data.Data, static value => PlotGenerators.IsNear(value, 0))
                    && PlotGenerators.IsNear(chosen.PlotLine!.Data.Data[0], Marked);
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks a new streamer and another source can be added by hand, and the mode is kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateStreamerAndUpdate_ShowTheNewValues() =>
        await Assert.That(static () => Gen.Select(PlotGenerators.Color, Gen.Int, Drawn.Of).Sample(
            static (color, mode) =>
            {
                using var data = new Signal<PlotSeriesPoints>();
                using var other = new Signal<PlotSeriesPoints>();
                using var plot = new PlotControl();
                using var series = new StreamerUI(plot, data, 1, 1, Capacity, color);
                series.CreateStreamer(color);
                series.UpdateStreamerFixedPoints(other);
                other.OnNext(new(PlotGenerators.Series, One, [Marked], 0));
                series.Mode = mode;
                return series.PlotLine!.Color.Equals(ChartObjects.ParseSeriesColor(color))
                    && series.PlotLine.Data.Length == Capacity
                    && PlotGenerators.IsNear(series.PlotLine.Data.Data[0], Marked)
                    && series.Mode == mode;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks a negative number of plotted points is rejected, naming the parameter.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NegativePointCounts_AreRejected() =>
        await Assert.That(static () => Gen.OneOf(Gen.Const(-1), Gen.Const(int.MinValue), Gen.Int[int.MinValue, -1]).Sample(
            static count =>
            {
                using var data = new Signal<PlotSeriesPoints>();
                using var plot = new PlotControl();
                try
                {
                    using var bad = new StreamerUI(plot, data, 1, 1, count, PlotGenerators.Red);
                    return false;
                }
                catch (ArgumentOutOfRangeException error)
                {
                    return error.ParamName == "plottedPointCount" && plot.Plot.PlottableList.Count == 0;
                }
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks a sample count of zero is rejected, and disposing only the unmanaged part keeps the data.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ZeroSamplesAreRejected_AndUnmanagedDisposalKeepsTheData()
    {
        using var data = new Signal<PlotSeriesPoints>();
        using var plot = new PlotControl();
        var rejected = false;
        try
        {
            using var bad = new StreamerUI(plot, data, 1, 0, Capacity, PlotGenerators.Red);
        }
        catch (ArgumentOutOfRangeException)
        {
            rejected = true;
        }

        using var series = new StreamerUI(plot, data, 1, 1, Capacity, PlotGenerators.Hex);
        data.OnNext(new(PlotGenerators.Series, One, [Marked], 0));
        var observed = new RejectedAndFirst(rejected, series.PlotLine!.Data.Data[0]);

        await Assert.That(observed.Rejected).IsTrue();
        await Assert.That(observed.First).IsEqualTo(Marked);
    }
}
