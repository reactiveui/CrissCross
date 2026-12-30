// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>OHLCSourceBase</c>.</summary>
public sealed class OHLCSourceBasePropertyTests
{
    /// <summary>Checks a user's price source reports its length, and limits and price ranges that cover exactly its prices.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CountAndLimits_CoverEveryPrice()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, 1000].Array[1, 8], Count, Count, static (a, b, c) => new PricesCase(a, b, c)), static input =>
        {
            var prices = new List<OHLC>();
            var start = new DateTimeOffset(2000, 1, 1, 0, 0, 0, TimeSpan.Zero);
            var low = double.MaxValue;
            var high = double.MinValue;
            for (var i = 0; i < input.Lows.Length; i++)
            {
                double bottom = input.Lows[i];
                prices.Add(new(bottom + 1, bottom + Three, bottom, bottom + Two, start.AddDays((i * Five) % input.Lows.Length), TimeSpan.FromDays(1)));
                low = Math.Min(low, bottom);
                high = Math.Max(high, bottom + Three);
            }

            var source = new SharedShortFormCases.ListedPrices(prices);
            var first = double.MaxValue;
            var last = double.MinValue;
            foreach (var price in prices)
            {
                first = Math.Min(first, price.DateTime.DateTime.ToOADate());
                last = Math.Max(last, price.DateTime.DateTime.ToOADate());
            }

            var from = input.From % prices.Count;
            var to = from + (input.Length % (prices.Count - from));
            var rangeLow = double.MaxValue;
            var rangeHigh = double.MinValue;
            for (var i = from; i <= to; i++)
            {
                rangeLow = Math.Min(rangeLow, prices[i].Low);
                rangeHigh = Math.Max(rangeHigh, prices[i].High);
            }

            var x = source.GetLimitsX();
            var y = source.GetLimitsY();
            var all = source.GetLimits();
            var part = source.GetPriceRange(from, to);
            return source.Count == prices.Count && ReferenceEquals(source.GetOHLCs(), prices)
                && Exactly.Same(x.Min, first) && Exactly.Same(x.Max, last) && Exactly.Same(y.Min, low) && Exactly.Same(y.Max, high)
                && all == new AxisLimits(x, y) && Exactly.Same(part.Min, rangeLow) && Exactly.Same(part.Max, rangeHigh);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Prices and a part of them.</summary>
    /// <param name="Lows">The low of each price.</param>
    /// <param name="From">Where the part starts.</param>
    /// <param name="Length">How long the part is.</param>
    private readonly record struct PricesCase(int[] Lows, int From, int Length);
}
