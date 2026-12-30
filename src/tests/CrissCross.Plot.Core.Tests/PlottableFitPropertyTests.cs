// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the limits of chosen items over generated plots.</summary>
public sealed class PlottableFitPropertyTests
{
    /// <summary>Verifies the limits are the extremes of the chosen points.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryGetLimits_AnyChoice_GivesItsExtremes()
    {
        var coordinate = Gen.Int[-1000, 1000];
        var inputs = Gen.Select(coordinate, coordinate, Gen.Bool, Drawn.Of).Array[1, 8];

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            using var plot = new Plot();
            List<IPlottable> chosen = [];
            var expected = AxisLimits.NoLimits;
            var left = double.PositiveInfinity;
            var right = double.NegativeInfinity;
            var bottom = double.PositiveInfinity;
            var top = double.NegativeInfinity;
            foreach (var (x, y, taken) in input)
            {
                var marker = plot.Add.Marker(x, y);
                if (!taken)
                {
                    continue;
                }

                chosen.Add(marker);
                left = Math.Min(left, x);
                right = Math.Max(right, x);
                bottom = Math.Min(bottom, y);
                top = Math.Max(top, y);
            }

            var found = PlottableFit.TryGetLimits(plot.Axes, plot.PlottableList, chosen, out var limits);

            expected = new(left, right, bottom, top);
            return found == (chosen.Count != 0) && (!found || limits == expected);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
