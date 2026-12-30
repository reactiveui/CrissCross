// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks widening a range over generated values.</summary>
public sealed class AxisLimitExpansionPropertyTests
{
    /// <summary>Verifies taking in values one at a time gives the extremes of the real ones.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Include_AnyValues_GivesTheirExtremes()
    {
        var value = Gen.OneOf(Gen.Double, Gen.Const(double.NaN), Gen.Const(double.PositiveInfinity));

        var checks = PropertyCheck.Holds(value.Array, static values =>
        {
            var low = double.NaN;
            var high = double.NaN;
            var expectedLow = double.PositiveInfinity;
            var expectedHigh = double.NegativeInfinity;
            foreach (var item in values)
            {
                var limits = AxisLimitExpansion.Include(low, high, item);
                low = limits.Low;
                high = limits.High;
                if (!double.IsFinite(item))
                {
                    continue;
                }

                expectedLow = Math.Min(expectedLow, item);
                expectedHigh = Math.Max(expectedHigh, item);
            }

            return expectedLow > expectedHigh
                ? double.IsNaN(low) && double.IsNaN(high)
                : low.CompareTo(expectedLow) == 0 && high.CompareTo(expectedHigh) == 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
