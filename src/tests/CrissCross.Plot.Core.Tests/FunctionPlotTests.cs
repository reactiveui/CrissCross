// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CrissCross.Plot.Plottables;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the ends of a function whose source has none.</summary>
public sealed class FunctionPlotTests
{
    /// <summary>The lower end of the axis.</summary>
    private const double Lower = -2;

    /// <summary>The upper end of the axis.</summary>
    private const double Upper = 5;

    /// <summary>Checks an endless source follows the matching end of the axis, even a reversed one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OrAxisEnd_OfAnEndlessSource_FollowsTheAxis()
    {
        using var plot = new Plot();
        plot.Axes.SetLimitsX(Upper, Lower);
        var axis = plot.Axes.Bottom;

        await Assert.That(FunctionPlot.OrAxisEnd(double.NegativeInfinity, axis, true)).IsEqualTo(Lower);
        await Assert.That(FunctionPlot.OrAxisEnd(double.PositiveInfinity, axis, false)).IsEqualTo(Upper);
    }

    /// <summary>Checks an end of the source, or a missing axis, leaves the source end.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OrAxisEnd_OtherwiseKeepsTheSourceEnd()
    {
        using var plot = new Plot();

        await Assert.That(FunctionPlot.OrAxisEnd(Upper, plot.Axes.Bottom, true)).IsEqualTo(Upper);
        await Assert.That(FunctionPlot.OrAxisEnd(double.NegativeInfinity, null, true)).IsEqualTo(double.NegativeInfinity);
    }
}
