// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="SignalXY_UI"/>.</summary>
public sealed class SignalXY_UIPropertyTests
{
    /// <summary>The largest X value of random data.</summary>
    private const int LastTime = 30;

    /// <summary>The largest number of points.</summary>
    private const int PointCount = 6;

    /// <summary>Each Y value is its X value times this.</summary>
    private const int Slope = 2;

    /// <summary>The Y value of the single point.</summary>
    private const int Height = 5;

    /// <summary>Checks every constructor plots the data, and the pointer marks a plotted point.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructors_PlotTheDataAndFollowThePointer() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, LastTime].HashSet[1, PointCount], Gen.Int[0, LastTime], Gen.Bool, Gen.Bool, PlotGenerators.Color, Drawn.Of).Sample(
            static (times, at, auto, manual, color) =>
            {
                double[] x = [.. times];
                Array.Sort(x);
                var y = Array.ConvertAll(x, static value => value * Slope);
                var data = new PlotSeriesPoints(PlotGenerators.Series, x, y, 0);
                using var pointer = new Signal<Coordinates>();
                using var plot = new PlotControl();
                using var basic = new SignalXY_UI(plot, data, color);
                using var scaled = new SignalXY_UI(plot, data, color, auto);
                using var both = new SignalXY_UI(plot, data, color, auto, manual);
                using var following = new SignalXY_UI(plot, data, color, pointer);
                PlotGenerators.Draw(plot);
                pointer.OnNext(new(at, 0));
                var marked = following.ChartSettings!.Marker.Position;

                return basic.AutoScale
                    && scaled.AutoScale == auto
                    && both.ManualScale == manual
                    && basic.PlotLine!.Data.Count == x.Length
                    && following.MouseCoordinatesObs is not null
                    && basic.MouseCoordinatesObs is null
                    && Array.IndexOf(x, marked.X) >= 0
                    && PlotGenerators.IsNear(marked.Y, marked.X * Slope)
                    && following.ChartSettings.ItemName == PlotGenerators.Series;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks disposing without releasing managed resources keeps following the pointer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DisposeOfUnmanagedPart_KeepsFollowingThePointer()
    {
        using var pointer = new Signal<Coordinates>();
        using var plot = new PlotControl();
        using var series = new SignalXY_UI(plot, new PlotSeriesPoints(PlotGenerators.Series, [1], [Height], 0), PlotGenerators.Red, pointer);
        PlotGenerators.Draw(plot);
        pointer.OnNext(new(1, 0));
        var position = series.ChartSettings!.Marker.Position;

        await Assert.That(position.Y).IsEqualTo(Height);
    }

    /// <summary>Checks a new series can be added by hand, and the mode is kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateSignal_AddsAnotherSeries() =>
        await Assert.That(static () => Gen.Select(PlotGenerators.Color, Gen.Int, Drawn.Of).Sample(
            static (color, mode) =>
            {
                using var plot = new PlotControl();
                using var series = new SignalXY_UI(plot, new PlotSeriesPoints(PlotGenerators.Series, [1], [Height], 0), color);
                var first = series.PlotLine;
                series.CreateSignal(color);
                series.Mode = mode;
                return !ReferenceEquals(first, series.PlotLine)
                    && series.PlotLine!.Color.Equals(ChartObjects.ParseSeriesColor(color))
                    && series.Mode == mode;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();
}
