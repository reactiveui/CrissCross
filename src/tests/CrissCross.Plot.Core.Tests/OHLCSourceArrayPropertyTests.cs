// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>OHLCSourceArray</c>.</summary>
public sealed class OHLCSourceArrayPropertyTests
{
    /// <summary>Checks price sources cover their dates and prices.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PriceSources_CoverDatesAndPrices()
    {
        var price = Gen.Select(Gen.Int[0, DataSourceCases.Maximum], Gen.Int[0, DataSourceCases.Maximum], Gen.Int[1, DataSourceCases.Maximum], static (low, rise, day) =>
            new OHLC(low, low + rise, low, low, DateTime.FromOADate(day), TimeSpan.FromDays(1)));
        var inputs = price.Array[1, DataSourceCases.Length].SelectMany(prices =>
            Gen.Select(Gen.Int[0, prices.Length - 1], Gen.Int[0, prices.Length - 1], (first, last) => Drawn.Of(prices, first, last)));

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (prices, first, last) = input;
            IOHLCSource[] sources = [new OHLCSourceArray(prices), new OHLCSourceList([.. prices])];
            var matches = true;
            foreach (var source in sources)
            {
                var (low, high, start, end) = DataSourceCases.Extremes(prices, 0, prices.Length - 1);
                var limits = source.GetLimits();
                matches &= source.GetOHLCs().Count == prices.Length
                    && limits.Rect.XRange == new CoordinateRange(start, end)
                    && limits.Rect.YRange == new CoordinateRange(low, high)
                    && source.GetLimitsX() == limits.Rect.XRange
                    && source.GetLimitsY() == limits.Rect.YRange;
                var part = source.GetPriceRange(first, last);
                var (partLow, partHigh, _, _) = first > last ? default : DataSourceCases.Extremes(prices, first, last);
                matches &= first > last ? part == CoordinateRange.NotSet : part == new CoordinateRange(partLow, partHigh);
            }

            return matches;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
