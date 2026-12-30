// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>OhlcPlot</c>.</summary>
public sealed partial class OhlcPlotPropertyTests
{
    /// <summary>Checks a candle is drawn in the rising color when it closes higher than it opens, else in the falling color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RisingStyleAndFallingStyle_ColorTheCandlesThatRiseOrFall()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[1, Reach], Gen.Int[1, Reach], static (open, close) => new Coordinates(open, close)), static input =>
        {
            using var plot = new Plot();
            var bar = new OHLC(input.X, Reach + 1, 0, input.Y, new DateTimeOffset(Ten * Reach * Two, 1, 1, 0, 0, 0, TimeSpan.Zero), TimeSpan.FromDays(1));
            var candles = plot.Add.OHLC([bar]);
            candles.RisingStyle.Color = new(0, 0, byte.MaxValue);
            candles.FallingStyle.Color = new(byte.MaxValue, 0, 0);
            candles.RisingStyle.AntiAlias = false;
            candles.FallingStyle.AntiAlias = false;
            using var picture = plot.GetImage(PictureSide, PictureSide);
            using var bitmap = SKBitmap.Decode(picture.GetImageBytes());
            var rising = false;
            var falling = false;
            for (var x = 0; x < bitmap.Width; x++)
            {
                for (var y = 0; y < bitmap.Height; y++)
                {
                    var pixel = bitmap.GetPixel(x, y);
                    rising |= pixel == new SKColor(0, 0, byte.MaxValue);
                    falling |= pixel == new SKColor(byte.MaxValue, 0, 0);
                }
            }

            return rising == input.Y >= input.X && falling == input.Y < input.X;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
