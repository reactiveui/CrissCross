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

/// <summary>Properties of the data logger series.</summary>
[TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
public sealed class DataLoggerUIPropertyTests
{
    /// <summary>A line color.</summary>
    private const string Red = "#FF0000";

    /// <summary>The number of random runs, each of which builds a chart.</summary>
    private const int Iterations = 60;

    /// <summary>The largest point limit tried.</summary>
    private const int LargestLimit = 8;

    /// <summary>Verifies a series keeps no more points than its own maximum, or else the shared default, allows.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnyMaximum_IsHonoured()
    {
        var original = ReactivePlotBindingOptions.Default;
        var held = true;
        try
        {
            Gen.Select(Gen.Int[-1, LargestLimit].Nullable(), Gen.Int[-1, LargestLimit], Gen.Int[1, LargestLimit].Array[1, 5], Drawn.Of).Sample(
                (own, shared, sizes) =>
                {
                    ReactivePlotBindingOptions.Default = original with { MaximumLoggedPoints = shared };
                    using var data = new Signal<CappedSeriesValues>();
                    using var line = new DataLoggerUI(new(), data, Red) { MaximumLoggedPoints = own };
                    var sent = 0;
                    foreach (var size in sizes)
                    {
                        data.OnNext(new(Red, new double[size], 0, int.MaxValue));
                        sent = Math.Min(sent + size, Math.Max(1, own ?? shared));
                        held &= line.PlotLine!.Data.Coordinates.Count == sent;
                    }

                    held = QueuedWork.Run(held);
                },
                iter: Iterations,
                threads: 1);
        }
        finally
        {
            ReactivePlotBindingOptions.Default = original;
        }

        await Assert.That(held).IsTrue();
    }

    /// <summary>Verifies the series holds the newest values of the usable batches, up to their limit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UpdateDataLogger_AgreesWithAModel() =>
        await Assert.That(static () => Gen.Select(Gen.Select(ControlSamples.Name, ControlSamples.Values, Gen.Int[-1, LargestLimit], Drawn.Of).Array[1, 5], Gen.Bool, Drawn.Of).Sample(
            static (batches, paused) =>
            {
                using var data = new Signal<CappedSeriesValues>();
                using var line = new DataLoggerUI(new(), data, Red);
                line.ChartSettings.IsPaused = paused;
                var model = new List<double>();
                foreach (var (name, values, limit) in batches)
                {
                    data.OnNext(new(name, values, 0, limit));
                    if (paused || string.IsNullOrEmpty(name) || values is not { Length: > 0 } || limit <= 0)
                    {
                        continue;
                    }

                    model.AddRange(values);
                    while (model.Count > limit)
                    {
                        model.RemoveAt(0);
                    }
                }

                var plotted = line.PlotLine!.Data.Coordinates;
                if (plotted.Count != model.Count)
                {
                    return QueuedWork.Run(false);
                }

                for (var i = 0; i < model.Count; i++)
                {
                    if (plotted[i].Y.CompareTo(model[i]) != 0)
                    {
                        return QueuedWork.Run(false);
                    }
                }

                return QueuedWork.Run(true);
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies every constructor keeps its flags and takes the first name, and only the limited ones plot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructors_KeepTheirFlags() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (auto, manual) =>
            {
                using var points = new Signal<PlotSeriesPoints>();
                using var limited = new Signal<CappedSeriesValues>();
                var plot = new AvaPlot();
                using var first = new DataLoggerUI(plot, points, Red);
                using var second = new DataLoggerUI(plot, points, Red, auto);
                using var third = new DataLoggerUI(plot, points, Red, auto, manual);
                using var fourth = new DataLoggerUI(plot, points, Red, auto, manual, true);
                using var fifth = new DataLoggerUI(plot, limited, Red, auto);
                using var sixth = new DataLoggerUI(plot, limited, Red, auto, manual);
                using var seventh = new DataLoggerUI(plot, limited, Red, auto, manual, true);
                double[] values = [1];
                points.OnNext(new("Points", values, values, 0));
                limited.OnNext(new("Limited", values, 0, 1));
                return QueuedWork.Run(second.AutoScale == auto
                    && third.ManualScale == manual
                    && fourth.ManualScale == manual
                    && fifth.AutoScale == auto
                    && sixth.ManualScale == manual
                    && seventh.PlotLine!.Data.Coordinates.Count == 1
                    && first.PlotLine!.Data.Coordinates.Count == 0
                    && string.Equals(first.ChartSettings.ItemName, "Points", StringComparison.Ordinal)
                    && string.Equals(sixth.ChartSettings.ItemName, "Limited", StringComparison.Ordinal)
                    && ReferenceEquals(first.Plot, plot));
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies releasing unmanaged resources alone keeps the settings, and disposal releases them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_ReleasesTheSettings()
    {
        var line = new DataLoggerUI(new(), new Signal<CappedSeriesValues>(), Red);
        line.ChartSettings.IsCheckedCmd = ReactiveCommand.Create(static () => { });
        var kept = !line.ChartSettings.IsDisposed;
        line.Dispose();
        var observed = new KeptAndIsDisposed(kept, line.ChartSettings.IsDisposed);

        await Assert.That(observed).IsEqualTo(new(true, true));
    }

    /// <summary>Verifies a new logger line takes its color and receives the points of a stream given to it later.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateAndUpdateDataLogger_DrawTheNewStream() =>
        await Assert.That(static () => Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, Gen.Int[1, LargestLimit], Drawn.Of).Sample(
            static (red, green, blue, count) =>
            {
                using var data = new Signal<PlotSeriesPoints>();
                using var later = new Signal<CappedSeriesValues>();
                var plot = new AvaPlot();
                using var line = new DataLoggerUI(plot, data, Red);
                var color = new Color(red, green, blue);
                var before = plot.Plot.PlottableList.Count;
                line.CreateDataLogger(color.ToHex());
                line.UpdateDataLogger(later);
                later.OnNext(new("Later", new double[count], 0, count));
                return QueuedWork.Run(plot.Plot.PlottableList.Count == before + 1
                    && line.PlotLine!.Color == color
                    && line.PlotLine.Data.Coordinates.Count == count);
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();
}
