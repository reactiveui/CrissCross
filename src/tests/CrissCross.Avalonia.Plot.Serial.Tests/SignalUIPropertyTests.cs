// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Shared.Tests;
using CsCheck;

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Properties of the live signal series.</summary>
[TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
public sealed class SignalUIPropertyTests
{
    /// <summary>A line color.</summary>
    private const string Red = "#FF0000";

    /// <summary>The name of the series sent to a chart.</summary>
    private const string SeriesName = "Series";

    /// <summary>The number of random runs, each of which builds a chart.</summary>
    private const int Iterations = 60;

    /// <summary>The largest point limit tried.</summary>
    private const int LargestLimit = 8;

    /// <summary>Verifies the points drawn are the new, ordered, newest points that a plain model keeps.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task UpdateSignal_AgreesWithAModel() =>
        await Assert.That(static () => Gen.Select(ControlSamples.Batches, Gen.Bool, Gen.Int[-1, LargestLimit], Gen.Bool, Drawn.Of).Sample(
            static (batches, isFixed, limit, paused) =>
            {
                using var data = new Signal<PlotSeriesPoints>();
                using var pointer = new Signal<Coordinates>();
                using var line = new SignalUI(new(), data, pointer, Red, new SignalUIOptions { Ticks = false });
                line.UseFixedNumberOfPoints = isFixed;
                line.NumberPointsPlotted = limit;
                line.ChartSettings.IsPaused = paused;
                var model = new List<double>();
                foreach (var batch in batches)
                {
                    data.OnNext(new(batch.Name, batch.X!, batch.Y, 0));
                    if (!paused && ControlSamples.IsUsable(batch))
                    {
                        Append(model, batch.X!, isFixed ? limit : int.MaxValue);
                    }
                }

                var plotted = line.PlotLine!.Data.Coordinates;
                if (plotted.Count != model.Count)
                {
                    return QueuedWork.Run(false);
                }

                for (var i = 0; i < model.Count; i++)
                {
                    if (plotted[i].X.CompareTo(model[i]) != 0)
                    {
                        return QueuedWork.Run(false);
                    }
                }

                return QueuedWork.Run(true);
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies a series with a point limit remembers no position that it no longer draws.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task UpdateSignal_RemembersOnlyTheDrawnPoints()
    {
        using var data = new Signal<PlotSeriesPoints>();
        using var pointer = new Signal<Coordinates>();
        using var line = new SignalUI(new(), data, pointer, Red, new SignalUIOptions { Ticks = false });
        line.UseFixedNumberOfPoints = true;
        line.NumberPointsPlotted = 0;
        double[] positions = [1, 2];
        data.OnNext(new(SeriesName, positions, positions, 0));
        var trimmed = line.PlotLine!.Data.Coordinates.Count;
        line.NumberPointsPlotted = LargestLimit;
        data.OnNext(new(SeriesName, positions, positions, 0));
        data.OnNext(new(SeriesName, positions, positions, 0));
        var observed = new UpdateSignalRemembersOnlyTheDrawnPointsObservation(trimmed, line.PlotLine.Data.Coordinates.Count == positions.Length);

        await Assert.That(observed).IsEqualTo(new(0, true));
    }

    /// <summary>Verifies the pointer marks the closest point, labelled as a number or a date, and nothing on an empty series.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Pointer_MarksTheClosestPoint() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, LargestLimit], Gen.Int[0, LargestLimit], Gen.Bool, Drawn.Of).Sample(
            static (count, target, ticks) =>
            {
                using var data = new Signal<PlotSeriesPoints>();
                using var pointer = new Signal<Coordinates>();
                using var line = new SignalUI(new(), data, pointer, Red, new SignalUIOptions { Ticks = ticks });
                for (var i = 0; i < count; i++)
                {
                    line.PlotLine!.Add(i, i);
                }

                var before = line.ChartSettings.Marker.Position;
                pointer.OnNext(new(target, 0));
                if (count == 0)
                {
                    return QueuedWork.Run(line.ChartSettings.Marker.Position == before);
                }

                var closest = Math.Min(target, count - 1);
                return QueuedWork.Run(line.ChartSettings.Marker.Position == new Coordinates(closest, closest)
                    && string.Equals(
                        line.ChartSettings.MarkerText.LabelText,
                        SeriesSamples.PointerLabel(new(closest, closest), ticks ? "G" : null),
                        StringComparison.Ordinal));
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies every constructor keeps its flags and takes the name of the first batch.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructors_KeepTheirFlags() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (auto, manual, isFixed) =>
            {
                using var data = new Signal<PlotSeriesPoints>();
                using var pointer = new Signal<Coordinates>();
                var plot = new AvaPlot();
                using var plain = new SignalUI(plot, data, pointer, Red);
                using var scaled = new SignalUI(plot, data, pointer, Red, auto);
                using var both = new SignalUI(plot, data, pointer, Red, auto, manual);
                using var limited = new SignalUI(plot, data, pointer, Red, auto, manual, Observable.Return(isFixed));
                using var unlimited = new SignalUI(plot, data, pointer, Red, auto, manual, null);
                data.OnNext(new("Named", [], [], 0));
                return QueuedWork.Run(scaled.AutoScale == auto
                    && both.ManualScale == manual
                    && limited.UseFixedNumberOfPoints == isFixed
                    && !unlimited.UseFixedNumberOfPoints
                    && string.Equals(plain.ChartSettings.ItemName, "Named", StringComparison.Ordinal)
                    && ReferenceEquals(plain.Plot, plot));
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies clearing forgets the points and lets their positions be plotted again, and release is safe.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task ClearData_AllowsThePositionsAgain()
    {
        using var data = new Signal<PlotSeriesPoints>();
        using var pointer = new Signal<Coordinates>();
        var line = new SignalUI(new(), data, pointer, Red, new SignalUIOptions { Ticks = false });
        double[] positions = [1, 2];
        data.OnNext(new(SeriesName, positions, positions, 0));
        line.ClearData();
        var cleared = line.PlotLine!.Data.Coordinates.Count;
        data.OnNext(new(SeriesName, positions, positions, 0));
        var again = line.PlotLine.Data.Coordinates.Count;
        var keptSettings = !line.ChartSettings.IsDisposed;
        line.MouseCoordinatesObs = null;
        line.Dispose();
        var observed = new ClearDataAllowsThePositionsAgainObservation(cleared, again == positions.Length, keptSettings, line.ChartSettings.IsDisposed);

        await Assert.That(observed).IsEqualTo(new(0, true, true, true));
        await Assert.That(static () => new SignalUI(null!, null!, null!, Red, (SignalUIOptions)null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Verifies a new signal line takes its color and receives the points of a stream given to it later.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task CreateDataLoggerAndUpdateSignal_DrawTheNewStream() =>
        await Assert.That(static () => Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, Gen.Int[1, Iterations], Drawn.Of).Sample(
            static (red, green, blue, count) =>
            {
                using var data = new Signal<PlotSeriesPoints>();
                using var later = new Signal<PlotSeriesPoints>();
                using var pointer = new Signal<Coordinates>();
                var plot = new AvaPlot();
                using var line = new SignalUI(plot, data, pointer, Red, new SignalUIOptions { Ticks = false });
                var color = new Color(red, green, blue);
                var before = plot.Plot.PlottableList.Count;
                line.CreateDataLogger(color.ToHex());
                line.UpdateSignal(later);
                var samples = new double[count];
                for (var i = 0; i < count; i++)
                {
                    samples[i] = i;
                }

                later.OnNext(new("Later", samples, samples, 0));
                return QueuedWork.Run(plot.Plot.PlottableList.Count == before + 1
                    && line.PlotLine!.Color == color
                    && line.PlotLine.Data.Coordinates.Count == count);
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Adds the positions of a batch the way the series should.</summary>
    /// <param name="model">The positions drawn.</param>
    /// <param name="batch">The positions of the batch.</param>
    /// <param name="limit">The most points to keep.</param>
    private static void Append(List<double> model, double[] batch, int limit)
    {
        var sorted = (double[])batch.Clone();
        Array.Sort(sorted);
        foreach (var position in sorted)
        {
            if (model.Count == 0 || position > model[^1])
            {
                model.Add(position);
            }
        }

        while (model.Count > Math.Max(0, limit))
        {
            model.RemoveAt(0);
        }
    }
}
