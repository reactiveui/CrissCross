// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Threading;
using CrissCross.Plot;
using CrissCross.Plot.Shared.Tests;
using CsCheck;
#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Properties of the streaming series.</summary>
[TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
public sealed class StreamerUIPropertyTests
{
    /// <summary>A line color.</summary>
    private const string Red = "#FF0000";

    /// <summary>The number of random runs, each of which builds a chart.</summary>
    private const int Iterations = 60;

    /// <summary>The largest number of points held.</summary>
    private const int LargestSize = 8;

    /// <summary>Verifies the newest values of each usable batch reach the streamer, unless it is paused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UpdateStreamerFixedPoints_AddsTheNewestValues() =>
        await Assert.That(static () => Gen.Select(ControlSamples.Batches, Gen.Int[1, LargestSize], Gen.Bool, Drawn.Of).Sample(
            static (batches, size, paused) =>
            {
                using var data = new Signal<PlotSeriesPoints>();
                using var line = new StreamerUI(new(), data, 1, 1, size, Red);
                line.ChartSettings.IsPaused = paused;
                var expected = 0;
                foreach (var batch in batches)
                {
                    data.OnNext(new(batch.Name, batch.X!, batch.Y, 0));
                    if (!paused && ControlSamples.IsUsable(batch))
                    {
                        expected += Math.Min(size, batch.Y!.Length);
                    }
                }

                return QueuedWork.Run(line.PlotLine!.Data.CountTotal == expected);
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies values of a source added later reach the streamer in the same way.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UpdateStreamerFixedPoints_AddsTheValuesOfAnotherSource() =>
        await Assert.That(static () => Gen.Select(ControlSamples.Batches, Gen.Int[1, LargestSize], Drawn.Of).Sample(
            static (batches, size) =>
            {
                using var first = new Signal<PlotSeriesPoints>();
                using var second = new Signal<PlotSeriesPoints>();
                using var line = new StreamerUI(new(), first, 1, 1, size, Red);
                line.UpdateStreamerFixedPoints(second);
                var expected = 0;
                foreach (var batch in batches)
                {
                    second.OnNext(new(batch.Name, batch.X!, batch.Y, 0));
                    if (ControlSamples.IsUsable(batch))
                    {
                        expected += Math.Min(size, batch.Y!.Length);
                    }
                }

                var counted = line.PlotLine!.Data.CountTotal == expected;

                // A queued redraw holds its plot until the UI thread runs it.
                Dispatcher.UIThread.RunJobs();
                return counted;
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies every constructor keeps its flags, sets the period and takes the first name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructors_KeepTheirOptions() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Bool, Gen.Int[1, LargestSize], Gen.UInt[1, LargestSize], Drawn.Of).Sample(
            static (auto, manual, rate, samples) =>
            {
                using var data = new Signal<PlotSeriesPoints>();
                var plot = new AvaPlot();
                using var plain = new StreamerUI(plot, data, rate, samples, LargestSize, Red);
                using var scaled = new StreamerUI(plot, data, rate, samples, LargestSize, Red, auto);
                using var chosen = new StreamerUI(plot, data, rate, samples, LargestSize, Red, new StreamerUIOptions { AutoScale = auto, ManualScale = manual, FixedPoints = manual });
                data.OnNext(new("Named", [], null, 0));
                return QueuedWork.Run(scaled.AutoScale == auto
                    && chosen.ManualScale == manual
                    && chosen.UseFixedNumberOfPoints == manual
                    && plain.PlotLine!.Period.CompareTo((double)rate / samples) == 0
                    && plain.PlotLine.Data.Length == LargestSize
                    && string.Equals(plain.ChartSettings.ItemName, "Named", StringComparison.Ordinal)
                    && ReferenceEquals(plain.Plot, plot));
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies unusable arguments are refused, and release keeps the settings until disposal.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_ReleasesTheSettings()
    {
        var line = new StreamerUI(new(), new Signal<PlotSeriesPoints>(), 1, 1, 1, Red);
        line.ChartSettings.IsCheckedCmd = ReactiveCommand.Create(static () => { });
        var kept = !line.ChartSettings.IsDisposed;
        line.Dispose();
        var observed = new KeptAndIsDisposed(kept, line.ChartSettings.IsDisposed);

        await Assert.That(observed).IsEqualTo(new(true, true));
        await Assert.That(static () => new StreamerUI(null!, null!, 1, 1, 1, Red, (StreamerUIOptions)null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => new StreamerUI(null!, null!, 1, 0, 1, Red)).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Verifies every negative point count is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NegativePointCount_IsRefused() =>
        await Assert.That(static () => Gen.Int[int.MinValue, -1].Sample(
            static count =>
            {
                using var data = new Signal<PlotSeriesPoints>();
                var plot = new AvaPlot();
                try
                {
                    using var line = new StreamerUI(plot, data, 1, 1, count, Red);
                    return QueuedWork.Run(false);
                }
                catch (ArgumentOutOfRangeException)
                {
                    return QueuedWork.Run(true);
                }
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies every new streamer line is added to the plot in its color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateStreamer_AddsALineInTheColor() =>
        await Assert.That(static () => Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, Drawn.Of).Sample(
            static (red, green, blue) =>
            {
                using var data = new Signal<PlotSeriesPoints>();
                var plot = new AvaPlot();
                using var line = new StreamerUI(plot, data, 1, 1, LargestSize, Red);
                var color = new Color(red, green, blue);
                var before = plot.Plot.PlottableList.Count;
                line.CreateStreamer(color.ToHex());
                return QueuedWork.Run(plot.Plot.PlottableList.Count == before + 1 && line.PlotLine!.Color == color);
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();
}
