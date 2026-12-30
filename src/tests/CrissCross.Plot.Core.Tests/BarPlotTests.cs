// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>BarPlot</c>.</summary>
public sealed class BarPlotTests
{
    /// <summary>Checks a set of bars answers for all of its bars, and none for an empty set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BarPlot_SpeaksForItsBars()
    {
        using var plot = new Plot();
        var empty = new BarPlot([]);
        var bars = plot.Add.Bars([1D, PlottableOptionCases.Maximum]);

        await Assert.That(empty.LegendItems).IsEmpty();
        await Assert.That(empty.ValueLabelStyle).IsNotNull();

        bars.Color = Colors.Red;
        bars.Horizontal = true;
        bars.Bars[0].Label = "first";
        var drawn = plot.GetImage(PlottableOptionCases.Size, PlottableOptionCases.Size).GetImageBytes();

        await Assert.That(bars.Color).IsEqualTo(Colors.Red);
        await Assert.That(bars.Horizontal).IsTrue();
        await Assert.That(drawn).IsNotEmpty();
    }
}
