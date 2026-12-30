// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>OHLCSources</c>.</summary>
public sealed partial class OHLCSourcesPropertyTests
{
    /// <summary>Checks no prices have no limits, and prices have the limits of their lows, highs and dates.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetLimitsXAndY_RefuseNoPrices()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, 1000].Array[0, Six], static input =>
        {
            var prices = new OHLC[input.Length];
            var start = new DateTimeOffset(2000, 1, 1, 0, 0, 0, TimeSpan.Zero);
            var low = double.MaxValue;
            var high = double.MinValue;
            for (var i = 0; i < prices.Length; i++)
            {
                double bottom = input[i];
                prices[i] = new(bottom + 1, bottom + Three, bottom, bottom + Two, start.AddDays(i), TimeSpan.FromDays(1));
                low = Math.Min(low, bottom);
                high = Math.Max(high, bottom + Three);
            }

            if (prices.Length == 0)
            {
                return OHLCSources.GetLimits(prices) == AxisLimits.NoLimits
                    && Refuses<InvalidOperationException>(() => _ = OHLCSources.GetLimitsX(prices))
                    && Refuses<InvalidOperationException>(() => _ = OHLCSources.GetLimitsY(prices));
            }

            var x = OHLCSources.GetLimitsX(prices);
            var y = OHLCSources.GetLimitsY(prices);
            return Exactly.Same(x.Min, start.DateTime.ToOADate()) && Exactly.Same(x.Max, start.DateTime.AddDays(prices.Length - 1).ToOADate())
                && Exactly.Same(y.Min, low) && Exactly.Same(y.Max, high);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
