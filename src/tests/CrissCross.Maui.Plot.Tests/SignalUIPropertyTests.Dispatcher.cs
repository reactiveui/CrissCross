// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="SignalUI"/>.</summary>
public sealed partial class SignalUIPropertyTests
{
    /// <summary>The largest X value of a random batch.</summary>
    private const int LastTime = 20;

    /// <summary>The lowest and highest Y value of a random batch.</summary>
    private const int Height = 9;

    /// <summary>A point limit that a stream of options sets.</summary>
    private const int StreamedLimit = 3;

    /// <summary>Checks the plotted X values keep rising, whatever order the batches arrive in.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Batches_ArePlottedInRisingXOrder()
    {
        var batches = Gen.Select(Gen.Int[0, LastTime], Gen.Int[-Height, Height], static (x, y) => new ChooseXAndY((double)x, (double)y)).Array[1, 6].Array[1, 5];

        batches.Sample(
            static input =>
            {
                using var data = new Signal<PlotSeriesPoints>();
                using var pointer = new Signal<Coordinates>();
                using var plot = new PlotControl();
                using var line = new SignalUI(plot, data, pointer, PlotGenerators.Hex, new SignalUIOptions { Ticks = false });
                List<Coordinates> expected = [];

                foreach (var batch in input)
                {
                    // The values are sent as the vertical list, then the horizontal list.
                    data.OnNext(new(PlotGenerators.Series, PlotGenerators.XsOf(batch), PlotGenerators.YsOf(batch), 0));
                    var last = expected.Count == 0 ? double.NegativeInfinity : expected[^1].X;
                    HashSet<double> repeats = [];
                    List<Coordinates> kept = [];
                    foreach (var (x, y) in batch)
                    {
                        if (x > last && repeats.Add(x))
                        {
                            kept.Add(new(x, y));
                        }
                    }

                    kept.Sort(static (first, second) => first.X.CompareTo(second.X));
                    expected.AddRange(kept);
                }

                return PlotGenerators.Matches(PlotGenerators.PointsOf(line.PlotLine!), expected) && line.ChartSettings.ItemName == PlotGenerators.Series;
            },
            threads: 1);
    }

    /// <summary>Checks every constructor keeps its flags and stops at the point limit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructors_KeepTheirFlagsAndLimit() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Gen.Int[-StreamedLimit, StreamedLimit], Gen.Int[1, Height], Drawn.Of).Sample(
            static (auto, manual, isFixed, limit, count) =>
            {
                using var data = new Signal<PlotSeriesPoints>();
                using var pointer = new Signal<Coordinates>();
                using var fixedPoints = new Signal<bool>();
                using var plot = new PlotControl();
                using var basic = new SignalUI(plot, data, pointer, PlotGenerators.Hex);
                using var scaled = new SignalUI(plot, data, pointer, PlotGenerators.Hex, auto);
                using var both = new SignalUI(plot, data, pointer, PlotGenerators.Hex, auto, manual);
                using var streamed = new SignalUI(plot, data, pointer, PlotGenerators.Hex, auto, manual, fixedPoints);
                fixedPoints.OnNext(isFixed);
                streamed.NumberPointsPlotted = limit;
                var ticks = new double[count];
                for (var day = 0; day < count; day++)
                {
                    ticks[day] = Start.AddDays(day).Ticks;
                }

                data.OnNext(new(PlotGenerators.Series, ticks, ticks, 0));
                var expected = isFixed ? Math.Min(Math.Max(0, limit), count) : count;

                return basic.AutoScale
                    && scaled.AutoScale == auto
                    && both.AutoScale == auto
                    && both.ManualScale == manual
                    && streamed.PlotLine!.Data.Coordinates.Count == expected
                    && basic.PlotLine!.Data.Coordinates.Count == count;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks pointer moves mark the nearest point, pausing drops data, and clearing forgets the points.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PointerPauseAndClear_BehaveForAnyData() =>
        await Assert.That(() => Gen.Select(Gen.Int[0, Days].HashSet[1, StreamedLimit], Gen.Int[0, Days], Gen.Bool, Drawn.Of).Sample(
            static (times, at, ticks) =>
            {
                using var data = new Signal<PlotSeriesPoints>();
                using var pointer = new Signal<Coordinates>();
                using var plot = new PlotControl();
                using var line = new SignalUI(plot, data, pointer, PlotGenerators.Red, new SignalUIOptions { Ticks = ticks });
                int[] days = [.. times];
                Array.Sort(days);
                var x = Array.ConvertAll(days, value => ticks ? Start.AddDays(value).Ticks : (double)value);
                var plotted = Array.ConvertAll(days, value => ticks ? Start.AddDays(value).ToOADate() : value);
                var target = ticks ? Start.AddDays(at).ToOADate() : at;
                pointer.OnNext(new(target, 0));
                var isUnmovedWithoutData = line.ChartSettings.Marker.Position.Equals(default);
                data.OnNext(new(PlotGenerators.Series, x, plotted, 0));
                pointer.OnNext(new(target, 0));
                var expectedX = plotted[0];
                foreach (var value in plotted)
                {
                    expectedX = Math.Abs(value - target) < Math.Abs(expectedX - target) ? value : expectedX;
                }

                var isMarked = PlotGenerators.IsNear(line.ChartSettings.Marker.Position.X, expectedX) && line.ChartSettings.MarkerText.LabelText.Contains('\n');
                line.ChartSettings.IsPaused = true;
                data.OnNext(new(PlotGenerators.Series, [x[^1] + 1], [1], 0));
                var isPaused = line.PlotLine!.Data.Coordinates.Count == x.Length;
                line.ClearData();
                pointer.OnNext(new(target, 0));
                return isUnmovedWithoutData && isMarked && isPaused && line.PlotLine.Data.Coordinates.Count == 0;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks another source can be added by hand, and the mode is kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UpdateSignal_AddsThePointsOfAnotherSource() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, LastTime].HashSet[1, StreamedLimit], Gen.Int, Drawn.Of).Sample(
            static (times, mode) =>
            {
                using var data = new Signal<PlotSeriesPoints>();
                using var other = new Signal<PlotSeriesPoints>();
                using var pointer = new Signal<Coordinates>();
                using var plot = new PlotControl();
                using var line = new SignalUI(plot, data, pointer, PlotGenerators.Hex, new SignalUIOptions { Ticks = false });
                line.UpdateSignal(other);
                var x = Array.ConvertAll([.. times], static value => (double)value);
                other.OnNext(new(PlotGenerators.Series, x, x, 0));
                line.Mode = mode;
                return line.PlotLine!.Data.Coordinates.Count == times.Count && line.Mode == mode;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks disposing without releasing managed resources keeps the pointer subscription.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DisposeOfUnmanagedPart_KeepsFollowingThePointer()
    {
        using var data = new Signal<PlotSeriesPoints>();
        using var pointer = new Signal<Coordinates>();
        using var line = new SignalUI(new(), data, pointer, PlotGenerators.Red, new SignalUIOptions { Ticks = false });
        data.OnNext(new(null, [1], [1], 0));
        data.OnNext(new(PlotGenerators.Series, [1], [1], 0));
        line.CreateDataLogger("Blue");
        pointer.OnNext(new(1, 0));
        var options = new SignalUIOptions { NumberPointsPlotted = Observable.Return(StreamedLimit) };
        using var limited = new SignalUI(new(), data, pointer, PlotGenerators.Red, options);

        // A signal whose pointer subscription was taken away can still be disposed.
        limited.MouseCoordinatesObs?.Dispose();
        limited.MouseCoordinatesObs = null;
        var moved = new EmptyNumberPointsPlottedAndItemName(line.PlotLine!.Data.Coordinates.Count, limited.NumberPointsPlotted, line.ChartSettings.ItemName);

        await Assert.That(moved.Empty).IsEqualTo(0);
        await Assert.That(moved.NumberPointsPlotted).IsEqualTo(StreamedLimit);
        await Assert.That(moved.ItemName).IsEqualTo("---");
    }
}
