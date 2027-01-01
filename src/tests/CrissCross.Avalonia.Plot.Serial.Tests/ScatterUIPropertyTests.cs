// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Shared.Tests;
using CsCheck;
#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Properties of the scatter series.</summary>
[TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
public sealed class ScatterUIPropertyTests
{
    /// <summary>A line color.</summary>
    private const string Red = "#FF0000";

    /// <summary>The name of a series.</summary>
    private const string SeriesName = "Series";

    /// <summary>The number of random runs, each of which builds a chart.</summary>
    private const int Iterations = 60;

    /// <summary>Verifies the points drawn are those of the last usable batch received while not paused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UpdateScatter_DrawsTheLastUsableBatch() =>
        await Assert.That(static () => Gen.Select(ControlSamples.Batches, Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (batches, paused, manual) =>
            {
                using var data = new Signal<PlotSeriesPoints>();
                using var line = new ScatterUI(new(), data, Red, true, manual);
                line.AutoScale = manual;
                line.ChartSettings.IsPaused = paused;
                double[] expected = [0];
                foreach (var batch in batches)
                {
                    data.OnNext(new(batch.Name, batch.X, batch.Y!, 0));

                    // A scatter series accepts an empty name, but not a missing one.
                    if (!paused && ControlSamples.IsUsable(new(batch.Name is null ? null : "named", batch.X, batch.Y)))
                    {
                        expected = batch.X!;
                    }
                }

                var points = line.PlotLine!.Data.GetScatterPoints();
                if (points.Count != expected.Length)
                {
                    return QueuedWork.Run(false);
                }

                for (var i = 0; i < expected.Length; i++)
                {
                    if (points[i].X.CompareTo(expected[i]) != 0)
                    {
                        return QueuedWork.Run(false);
                    }
                }

                return QueuedWork.Run(true);
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies every constructor keeps its flags and draws what it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructors_KeepTheirFlags() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Bool, ControlSamples.Name, Drawn.Of).Sample(
            static (auto, manual, name) =>
            {
                using var data = new Signal<PlotSeriesPoints>();
                var plot = new AvaPlot();
                double[] values = [1, 2];
                using var live = new ScatterUI(plot, data, Red);
                using var scaled = new ScatterUI(plot, data, Red, auto);
                using var fixedPlain = new ScatterUI(plot, new PlotSeriesPoints(name, values, values, 0), Red);
                using var fixedScaled = new ScatterUI(plot, new PlotSeriesPoints(name, values, values, 0), Red, auto);
                using var fixedBoth = new ScatterUI(plot, new PlotSeriesPoints(name, values, values, 0), Red, auto, manual);
                data.OnNext(new("Named", values, values, 0));
                var expectedName = string.IsNullOrEmpty(name) ? "---" : name;
                return QueuedWork.Run(scaled.AutoScale == auto
                    && fixedScaled.AutoScale == auto
                    && fixedBoth.ManualScale == manual
                    && fixedPlain.PlotLine!.Data.GetScatterPoints().Count == values.Length
                    && string.Equals(fixedPlain.ChartSettings.ItemName, expectedName, StringComparison.Ordinal)
                    && string.Equals(live.ChartSettings.ItemName, "Named", StringComparison.Ordinal)
                    && ReferenceEquals(live.Plot, plot));
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies inserted points replace the drawn ones, whatever the sizes of earlier inserts.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InsertData_ReplacesThePoints() =>
        await Assert.That(static () => Gen.Int[0, Iterations].Array[1, 5].Sample(
            static sizes =>
            {
                double[] one = [1];
                using var line = new ScatterUI(new(), new PlotSeriesPoints(SeriesName, one, one, 0), Red);
                foreach (var size in sizes)
                {
                    var values = new double[size];
                    line.InsertData(values, values);
                    if (line.PlotLine!.Data.GetScatterPoints().Count != size || line.Plot.Plot.PlottableList.IndexOf(line.PlotLine) < 0)
                    {
                        return QueuedWork.Run(false);
                    }
                }

                return QueuedWork.Run(ReferenceEquals(line.Axes, line.PlotLine!.Axes));
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies arrays that are shown without a copy are drawn, unless the series is paused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowOwned_DrawsUnlessPaused() =>
        await Assert.That(static () => Gen.Select(Gen.Int[1, Iterations], Gen.Bool, Drawn.Of).Sample(
            static (count, paused) =>
            {
                using var line = new ScatterUI(new(), new PlotSeriesPoints(SeriesName, [], [], 0), Red);
                var before = line.PlotLine!.Data.GetScatterPoints().Count;
                line.ChartSettings.IsPaused = paused;
                line.ShowOwned(new double[count], new double[count]);
                return QueuedWork.Run(line.PlotLine!.Data.GetScatterPoints().Count == (paused ? before : count));
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies releasing unmanaged resources alone keeps the settings, and disposal releases them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_ReleasesTheSettings()
    {
        var line = new ScatterUI(new(), new PlotSeriesPoints(SeriesName, [], [], 0), Red);
        line.ChartSettings.IsCheckedCmd = ReactiveCommand.Create(static () => { });
        var kept = !line.ChartSettings.IsDisposed;
        line.Dispose();
        var observed = new KeptAndIsDisposed(kept, line.ChartSettings.IsDisposed);

        await Assert.That(observed).IsEqualTo(new(true, true));
    }

    /// <summary>Verifies a new scatter takes its color and draws the points of a stream given to it later.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateAndUpdateScatter_DrawTheNewStream() =>
        await Assert.That(static () => Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, Gen.Int[1, Iterations], Drawn.Of).Sample(
            static (red, green, blue, count) =>
            {
                using var data = new Signal<PlotSeriesPoints>();
                using var later = new Signal<PlotSeriesPoints>();
                var plot = new AvaPlot();
                using var line = new ScatterUI(plot, data, Red);
                var color = new Color(red, green, blue);
                var before = plot.Plot.PlottableList.Count;
                line.CreateScatter(color.ToHex());
                var created = plot.Plot.PlottableList.Count == before + 1 && line.PlotLine!.Color == color;
                line.UpdateScatter(later);
                later.OnNext(new("Later", new double[count], new double[count], 0));
                return QueuedWork.Run(created && line.PlotLine!.Data.GetScatterPoints().Count == count);
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();
}
