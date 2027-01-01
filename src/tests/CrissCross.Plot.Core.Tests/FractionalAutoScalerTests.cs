// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AutoScalers;
using static CrissCross.Plot.Core.Tests.AutoScalerCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the margins the autoscaler puts around one axis.</summary>
public sealed class FractionalAutoScalerTests
{
    /// <summary>The margin used where its size does not matter.</summary>
    private const double Margin = 0.1;

    /// <summary>Each margin is its fraction of the data span, and an inverted axis runs the other way.</summary>
    /// <param name="inverted">Whether the axis is inverted.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task ApplyMargins_AddsEachFraction(bool inverted)
    {
        const double Low = 10;
        const double High = 20;
        const double LowResult = 9;
        const double HighResult = 22;
        var range = FractionalAutoScaler.ApplyMargins(new(Low, High), Margin, Margin + Margin, inverted);

        using (Assert.Multiple())
        {
            await Assert.That(inverted ? range.Value2 : range.Value1).IsEqualTo(LowResult);
            await Assert.That(inverted ? range.Value1 : range.Value2).IsEqualTo(HighResult);
        }
    }

    /// <summary>A range with a single value is widened by one on each side.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyMargins_SingleValue_Widens()
    {
        const double Value = 5;
        var range = FractionalAutoScaler.ApplyMargins(new(Value, Value), Margin, Margin, false);

        using (Assert.Multiple())
        {
            await Assert.That(range.Value1).IsEqualTo(Value - 1);
            await Assert.That(range.Value2).IsEqualTo(Value + 1);
        }
    }

    /// <summary>A result that is not a number leaves the range as it was.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyMargins_NotFinite_LeavesTheRange()
    {
        var range = FractionalAutoScaler.ApplyMargins(CoordinateRange.NotSet, Margin, Margin, false);

        using (Assert.Multiple())
        {
            await Assert.That(range.Value1).IsEqualTo(double.PositiveInfinity);
            await Assert.That(range.Value2).IsEqualTo(double.NegativeInfinity);
        }
    }

    /// <summary>Checks an item no plot has taken is left out of scaling by a scaler that belongs to no plot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AutoScaleAll_LeavesOutAnItemOfNoPlot()
    {
        using var plot = new Plot();
        var placed = plot.Add.Marker(Past, Past);
        plot.Axes.ReplaceNullAxesWithDefaults();
        Plottables.Marker loose = new();
        new FractionalAutoScaler().AutoScaleAll([placed, loose]);
        Coordinates where = new(Past, Past);
        await Assert.That(plot.Axes.GetLimits().Contains(where)).IsTrue();
        await Assert.That(loose.Axes.XAxis).IsNull();
    }

    /// <summary>Checks items that are not in a list are scaled like those of a list.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AutoScaleAll_TakesAnySequence()
    {
        using var plot = new Plot();
        _ = plot.Add.Marker(Past, Past);
        plot.Axes.ReplaceNullAxesWithDefaults();
        new FractionalAutoScaler().AutoScaleAll(plot.PlottableList);
        var expected = plot.Axes.GetLimits();
        plot.Axes.SetLimits(0, 1, 0, 1);

        new FractionalAutoScaler().AutoScaleAll(new Queue<IPlottable>(plot.PlottableList));

        await Assert.That(plot.Axes.GetLimits()).IsEqualTo(expected);
    }
}
