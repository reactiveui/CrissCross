// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks a signal series.</summary>
public sealed class SignalUITests
{
    /// <summary>The name of a line.</summary>
    private const string LineName = "Speed";

    /// <summary>A line color.</summary>
    private const string Red = "#FF0000";

    /// <summary>The horizontal positions.</summary>
    private static readonly double[] Xs = [1, 2, 3];

    /// <summary>The vertical positions.</summary>
    private static readonly double[] Ys = [10, 20, 30];

    /// <summary>Checks a negative number of points empties a limited signal instead of failing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SignalWithNegativeLimit_KeepsNoPoints()
    {
        using var data = new Signal<PlotSeriesPoints>();
        using var pointer = new Signal<Coordinates>();
        var options = new SignalUIOptions { Ticks = false, FixedPoints = Observable.Return(true), NumberPointsPlotted = Observable.Return(-1) };
        using var line = new SignalUI(new(), data, pointer, Red, options);
        data.OnNext(new(LineName, Xs, Ys, 0));

        var count = line.PlotLine!.Data.Coordinates.Count;

        await Assert.That(count).IsEqualTo(0);
    }
}
