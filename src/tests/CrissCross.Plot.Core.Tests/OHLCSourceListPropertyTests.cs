// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>OHLCSourceList</c>.</summary>
public sealed class OHLCSourceListPropertyTests
{
    /// <summary>Checks each source of prices lists them and bounds them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PriceSources_DescribeTheirPrices()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, DataSourceContractCases.Largest].Array[1, DataSourceContractCases.Maximum], Gen.Bool, Drawn.Of), static input =>
        {
            var (lows, array) = input;
            var prices = new OHLC[lows.Length];
            var lowest = double.MaxValue;
            var highest = double.MinValue;
            for (var index = 0; index < prices.Length; index++)
            {
                double low = lows[index];
                prices[index] = new(low + 1, low + DataSourceContractCases.Two, low, low + 1, DateTime.FromOADate(index + 1), TimeSpan.FromDays(1));
                lowest = Math.Min(lowest, low);
                highest = Math.Max(highest, low + DataSourceContractCases.Two);
            }

            IOHLCSource source = array ? new OHLCSourceArray(prices) : new OHLCSourceList([.. prices]);
            var limits = source.GetLimits();
            return source.Count == prices.Length
                && source.GetOHLCs().Count == prices.Length && source.GetOHLCs()[^1].Equals(prices[^1])
                && DataSourceContractCases.Near(source.GetLimitsY().Min, lowest) && DataSourceContractCases.Near(source.GetLimitsY().Max, highest)
                && source.GetLimitsX().Min <= 1 && source.GetLimitsX().Max >= prices.Length
                && DataSourceContractCases.Near(limits.Bottom, lowest) && DataSourceContractCases.Near(limits.Top, highest)
                && DataSourceContractCases.Near(limits.Left, source.GetLimitsX().Min)
                && DataSourceContractCases.Near(source.GetPriceRange(0, prices.Length - 1).Max, highest);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
