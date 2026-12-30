// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>OHLC</c>.</summary>
public sealed partial class OHLCPropertyTests
{
    /// <summary>Checks a candle that closes at or above its open is drawn as rising.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Open_DecidesWhetherTheCandleRises()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, Reach], static input =>
        {
            using var plot = new Plot();
            var bar = new OHLC(input, Reach + 1, 0, Reach * OneHalf, new DateTimeOffset(Ten * Reach * Two, 1, 1, 0, 0, 0, TimeSpan.Zero), TimeSpan.FromDays(1));
            var candles = plot.Add.Candlestick(new List<OHLC> { bar });
            candles.RisingFillStyle.Color = Colors.Blue;
            candles.FallingFillStyle.Color = Colors.Red;
            using var picture = plot.GetImage(PictureSide, PictureSide);
            var rising = input <= Reach * OneHalf;
            return Exactly.Same(bar.Open, input) && (Math.Abs(input - (Reach * OneHalf)) < Five || OwnCases.Shows(picture, rising ? Colors.Blue : Colors.Red));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
