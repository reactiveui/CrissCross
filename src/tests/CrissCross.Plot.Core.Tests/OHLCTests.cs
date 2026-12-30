// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Plot.Plottables;
using static CrissCross.Plot.Core.Tests.DrawnPlacementCases;
using static CrissCross.Plot.Core.Tests.SharedShortFormCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>OHLC</c>.</summary>
public sealed class OHLCTests
{
    /// <summary>Checks a candle's wick runs from its low to its high, and its body from open to close.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Candle_RunsFromLowToHigh()
    {
        using var plot = Picture.Blank();
        OHLC[] prices = [new(-DrawnPlacementCases.Two, Six, -Six, DrawnPlacementCases.Two)];
        var candles = plot.Add.Candlestick(prices);
        candles.Sequential = true;
        candles.RisingColor = DrawnPlacementCases.Ink;
        candles.SymbolWidth = DrawnPlacementCases.Four;
        var picture = Picture.Of(plot);
        await Assert.That(Math.Abs(picture.Find(DrawnPlacementCases.Ink).Fourth - DrawnPlacementCases.Row(Six))).IsLessThanOrEqualTo(DrawnPlacementCases.Rounding);
        await Assert.That(Math.Abs(picture.Find(DrawnPlacementCases.Ink).Fifth - DrawnPlacementCases.Row(-Six))).IsLessThanOrEqualTo(DrawnPlacementCases.Rounding);
        await Assert.That(picture.Shows(1, 0, DrawnPlacementCases.Ink)).IsTrue();
        await Assert.That(picture.Shows(1, DrawnPlacementCases.Four, DrawnPlacementCases.Ink)).IsFalse();
        await Assert.That(picture.Shows(0, DrawnPlacementCases.Four, DrawnPlacementCases.Ink)).IsTrue();
    }

    /// <summary>Checks the prices in view leave out the ones that do not count.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PricesInView_LeaveOutBadOnes()
    {
        using var plot = new Plot();
        var candles = plot.Add.Candlestick(NonFiniteLimitCases.Prices([1, double.PositiveInfinity, double.NegativeInfinity, double.NaN, NonFiniteLimitCases.Reach]));
        candles.Sequential = true;
        plot.Axes.AutoScale();
        var range = candles.GetPriceRangeInView();
        await Assert.That(range.Min).IsEqualTo(1);
        await Assert.That(range.Max).IsEqualTo(NonFiniteLimitCases.Reach);
    }

    /// <summary>Checks financial and signal sources a user derives read their data through the shared rules.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DerivedSources_ReadTheirData()
    {
        DateTime day = new(2000, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);
        ListedPrices prices = new([new(1, Higher, 0, SharedShortFormCases.Value, day, TimeSpan.FromDays(1))]);
        ListedSignal signal = new([1, Higher]) { Period = SharedShortFormCases.Value };

        await Assert.That(prices.GetLimits()).IsEqualTo(new(prices.GetLimitsX(), prices.GetLimitsY()));
        await Assert.That(prices.GetLimitsY()).IsEqualTo(new(0, Higher));
        await Assert.That(prices.GetPriceRange(0, 0)).IsEqualTo(new(0, Higher));
        await Assert.That(signal.GetX(1)).IsEqualTo(SharedShortFormCases.Value);
        await Assert.That(signal.GetIndex(SharedShortFormCases.Value, false)).IsEqualTo(SignalSources.GetIndex(signal, SharedShortFormCases.Value, false));
        await Assert.That(signal.GetLimitsX()).IsEqualTo(signal.GetLimits().Rect.XRange);
        await Assert.That(signal.GetLimitsY()).IsEqualTo(new(1, Higher));
    }
}
