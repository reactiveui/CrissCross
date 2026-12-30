// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the ends of a function for any axis.</summary>
public sealed partial class FunctionPlotPropertyTests
{
    /// <summary>The largest limit of an axis.</summary>
    private const int MaximumAxisLimit = 1000;

    /// <summary>Checks an endless source takes the lower or upper end of the axis, whichever way the axis runs.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OrAxisEnd_TakesTheLowerOrUpperEnd()
    {
        var limits = Gen.Int[-MaximumAxisLimit, MaximumAxisLimit];
        var checks = PropertyCheck.Holds(Gen.Select(limits, limits, Gen.Bool, Drawn.Of), static input =>
        {
            var (left, right, isLower) = input;
            using var plot = new Plot();
            plot.Axes.Bottom.Min = left;
            plot.Axes.Bottom.Max = right;
            double expected = isLower ? Math.Min(left, right) : Math.Max(left, right);
            var endless = isLower ? double.NegativeInfinity : double.PositiveInfinity;

            return Exactly.Same(FunctionPlot.OrAxisEnd(endless, plot.Axes.Bottom, isLower), expected);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
