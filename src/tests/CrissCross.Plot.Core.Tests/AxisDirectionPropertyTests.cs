// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the direction of the axes over generated limits.</summary>
public sealed class AxisDirectionPropertyTests
{
    /// <summary>Verifies the chosen axis keeps its ends and takes the direction, whichever way it ran.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Set_KeepsTheEnds_AndTakesTheDirection()
    {
        var end = Gen.Int[-1000, 1000];
        var inputs = Gen.Select(end, Gen.Int[1, 1000], Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (low, length, turned, vertical, descending) = input;
            var high = low + length;
            using var plot = new Plot();
            plot.Axes.SetLimits(turned ? high : low, turned ? low : high, turned ? high : low, turned ? low : high);
            var before = plot.Axes.GetLimits();

            AxisDirection.Set(plot.Axes, plot, vertical, descending);

            var after = plot.Axes.GetLimits();
            var first = descending ? high : low;
            var second = descending ? low : high;
            return vertical
                ? after == new AxisLimits(before.Left, before.Right, first, second)
                : after == new AxisLimits(first, second, before.Bottom, before.Top);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
