// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Shared.Tests;
using CsCheck;

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Properties of the fixed signal series.</summary>
[TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
public sealed class SignalXY_UIPropertyTests
{
    /// <summary>The name of the series.</summary>
    private const string SeriesName = "Series";

    /// <summary>A line color.</summary>
    private const string Red = "#FF0000";

    /// <summary>The number of random runs, each of which builds a chart.</summary>
    private const int Iterations = 60;

    /// <summary>The largest number of points.</summary>
    private const int LargestCount = 20;

    /// <summary>Verifies every constructor holds the data it is given and keeps its flags.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Constructors_HoldTheData() =>
        await Assert.That(static () => Gen.Select(Gen.Int[1, LargestCount], Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (count, auto, manual) =>
            {
                var positions = new double[count];
                for (var i = 0; i < count; i++)
                {
                    positions[i] = i;
                }

                PlotSeriesPoints data = new(SeriesName, positions, positions, 0);
                using var pointer = new Signal<Coordinates>();
                var plot = new AvaPlot();
                using var plain = new SignalXY_UI(plot, data, Red);
                using var scaled = new SignalXY_UI(plot, data, Red, auto);
                using var followed = new SignalXY_UI(plot, data, Red, pointer);
                using var both = new SignalXY_UI(plot, data, Red, auto, manual);
                using var all = new SignalXY_UI(plot, data, Red, auto, manual, null);
                return QueuedWork.Run(plain.PlotLine!.Data.Count == count
                    && scaled.AutoScale == auto
                    && both.ManualScale == manual
                    && all.AutoScale == auto
                    && followed.MouseCoordinatesObs is not null
                    && plain.MouseCoordinatesObs is null
                    && string.Equals(plain.ChartSettings!.ItemName, SeriesName, StringComparison.Ordinal)
                    && ReferenceEquals(plain.Plot, plot));
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies the pointer marks a point of the series.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Pointer_MarksAPointOfTheSeries() =>
        await Assert.That(static () => Gen.Select(Gen.Int[1, LargestCount], Gen.Int[0, LargestCount], Drawn.Of).Sample(
            static (count, target) =>
            {
                var positions = new double[count];
                for (var i = 0; i < count; i++)
                {
                    positions[i] = i;
                }

                using var pointer = new Signal<Coordinates>();
                using var line = new SignalXY_UI(new(), new PlotSeriesPoints(SeriesName, positions, positions, 0), Red, pointer);
                pointer.OnNext(new(target, target));
                var marked = line.ChartSettings!.Marker.Position;
                return QueuedWork.Run(marked.X.CompareTo(marked.Y) == 0 && Array.IndexOf(positions, marked.X) >= 0);
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies an empty series ignores the pointer, missing data is refused and disposal stops following it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_StopsFollowingThePointer()
    {
        using var pointer = new Signal<Coordinates>();
        var line = new SignalXY_UI(new(), new PlotSeriesPoints(SeriesName, [], [], 0), Red, pointer);
        pointer.OnNext(new(1, 1));
        var unmoved = line.ChartSettings!.Marker.Position;
        var settings = line.ChartSettings;
        line.MouseCoordinatesObs = null;
        line.Dispose();
        var observed = new UnmovedAndIsDisposed(unmoved, settings.IsDisposed);

        await Assert.That(observed).IsEqualTo(new(new Coordinates(0, 0), true));
        await Assert.That(static () => new SignalXY_UI(null!, new PlotSeriesPoints(SeriesName, [], null, 0), Red)).Throws<ArgumentNullException>();
        await Assert.That(static () => new SignalXY_UI(null!, new PlotSeriesPoints(SeriesName, null!, [], 0), Red)).Throws<ArgumentNullException>();
    }

    /// <summary>Verifies every new signal line is added to the plot in its color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateSignal_AddsALineInTheColor() =>
        await Assert.That(static () => Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, Drawn.Of).Sample(
            static (red, green, blue) =>
            {
                double[] values = [1];
                var plot = new AvaPlot();
                using var line = new SignalXY_UI(plot, new PlotSeriesPoints("Series", values, values, 0), Red);
                var color = new Color(red, green, blue);
                var before = plot.Plot.PlottableList.Count;
                line.CreateSignal(color.ToHex());
                return QueuedWork.Run(plot.Plot.PlottableList.Count == before + 1 && line.PlotLine!.Color == color);
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();
}
