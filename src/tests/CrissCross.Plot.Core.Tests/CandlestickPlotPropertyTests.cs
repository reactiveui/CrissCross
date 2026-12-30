// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.PlottableMeasureCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks candles and price bars are measured, found and drawn, in any order and on reversed axes.</summary>
public sealed partial class CandlestickPlotPropertyTests
{
    /// <summary>The width and height of the picture.</summary>
    private const int Size = 200;

    /// <summary>The number of the first date.</summary>
    private const int FirstDate = 45_000;

    /// <summary>The price that candles start from.</summary>
    private const double Price = 100;

    /// <summary>Half of the width of a candle's space.</summary>
    private const double Half = 0.5;

    /// <summary>The largest rounding error allowed.</summary>
    private const double Tolerance = 1e-6;

    /// <summary>Makes candles that each last a day, on different days in any order.</summary>
    private static readonly Gen<OHLC[]> Candles =
        Gen.Select(Gen.Int[0, 60], Gen.Int[0, 20], Gen.Int[0, 20], Gen.Int[0, 20], Drawn.Of).Array[1, 12].Select(static days =>
        {
            Dictionary<int, OHLC> candles = [];
            foreach (var (day, open, close, wick) in days)
            {
                candles[day] = new(
                    Price + open,
                    Price + Math.Max(open, close) + wick,
                    Price + Math.Min(open, close) - wick,
                    Price + close,
                    DateTime.FromOADate(FirstDate + day),
                    TimeSpan.FromDays(1));
            }

            OHLC[] unique = [.. candles.Values];
            return unique;
        });

    /// <summary>Checks the limits fit every candle exactly.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Limits_FitEveryCandle() =>
        await Assert.That(static () => Gen.Select(Candles, Gen.Bool, Drawn.Of).Sample(static input =>
        {
            var (candles, isSequential) = input;
            var centers = GetCenters(candles, isSequential);
            var (low, high) = GetPrices(candles, centers, double.NegativeInfinity, double.PositiveInfinity);
            var range = CoordinateRange.Extrema(centers);
            var expected = new AxisLimits(range.Min - Half, range.Max + Half, low, high);
            using var plot = new Plot();
            var candlestick = plot.Add.Candlestick(candles);
            var bars = plot.Add.OHLC([.. candles]);
            candlestick.Sequential = isSequential;
            bars.Sequential = isSequential;
            return candlestick.GetAxisLimits() == expected && bars.GetAxisLimits() == expected;
        })).ThrowsNothing();

    /// <summary>Checks the candle at a position is the closest one, and there is none outside the data.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NearestCandle_IsTheClosest() =>
        await Assert.That(static () => Gen.Select(Candles, Gen.Bool, Gen.Double[-3, 63], Drawn.Of).Sample(static input =>
        {
            var (candles, isSequential, offset) = input;
            var x = isSequential ? offset : FirstDate + offset;
            var centers = GetCenters(candles, isSequential);
            using var plot = new Plot();
            var candlestick = plot.Add.Candlestick(candles);
            candlestick.Sequential = isSequential;
            var range = CoordinateRange.Extrema(centers);
            var shortest = CoordinateRange.Extrema(Array.ConvertAll(centers, center => Math.Abs(center - x))).Min;
            var isInside = x >= range.Min - Half && x <= range.Max + Half;
            return candlestick.GetOhlcNearX(x) is { } found
                ? isInside && candles[found.Index] == found.Ohlc && Math.Abs(centers[found.Index] - x) <= shortest + Tolerance
                : !isInside;
        })).ThrowsNothing();

    /// <summary>Checks the prices in view come from the candles in view, whichever way the axis runs.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PriceRange_ComesFromTheView() =>
        await Assert.That(static () => Gen.Select(Candles, Gen.Bool, Gen.Int[-3, 63], Gen.Int[-3, 63], Drawn.Of).Sample(static input =>
        {
            var (candles, isSequential, start, end) = input;
            var origin = isSequential ? 0 : FirstDate;
            using var plot = new Plot();
            var candlestick = plot.Add.Candlestick(candles);
            candlestick.Sequential = isSequential;
            plot.DrawLayout();
            plot.Axes.SetLimitsX(origin + start, origin + end);
            var (low, high) = GetPrices(candles, GetCenters(candles, isSequential), origin + Math.Min(start, end), origin + Math.Max(start, end));
            var range = candlestick.GetPriceRangeInView();
            return low > high ? range == CoordinateRange.NoLimits : range == new CoordinateRange(low, high);
        })).ThrowsNothing();

    /// <summary>Checks bodies are filled whichever way the axis runs, and candles out of view are left out.</summary>
    /// <param name="isSequential">Whether candles are placed by their order.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task Body_IsDrawnOnReversedAxes(bool isSequential)
    {
        const double Quarter = 0.25;
        var center = isSequential ? 0 : FirstDate;
        var candle = new OHLC(Price - 1, Price + 1, Price - 1, Price + 1, DateTime.FromOADate(FirstDate), TimeSpan.FromDays(1));
        using var plot = new Plot();
        OHLC[] candles = [candle];
        var candlestick = plot.Add.Candlestick(candles);
        candlestick.Sequential = isSequential;
        candlestick.RisingColor = Colors.Red;
        plot.HideGrid();

        plot.Axes.SetLimits(center - 1, center + 1, Price - 1, Price + 1);
        await Assert.That(IsRed(plot, center + Quarter)).IsTrue();
        await Assert.That(IsRed(plot, center - Quarter)).IsTrue();
        plot.Axes.SetLimits(center + 1, center - 1, Price - 1, Price + 1);
        await Assert.That(IsRed(plot, center + Quarter)).IsTrue();
        await Assert.That(IsRed(plot, center - Quarter)).IsTrue();
        plot.Axes.SetLimits(center + Price + 1, center + Price, Price - 1, Price + 1);
        await Assert.That(IsRed(plot, center + Price + Half)).IsFalse();
    }

    /// <summary>Checks plots without candles have no limits and can be drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EmptyPlots_CanBeDrawn()
    {
        using var plot = new Plot();
        List<OHLC> candles = [];
        var candlestick = plot.Add.Candlestick(candles);
        var bars = plot.Add.OHLC([]);
        foreach (var isSequential in new[] { false, true })
        {
            candlestick.Sequential = isSequential;
            bars.Sequential = isSequential;
            plot.DrawLayout();
            await Assert.That(candlestick.GetAxisLimits()).IsEqualTo(AxisLimits.NoLimits);
            await Assert.That(bars.GetAxisLimits()).IsEqualTo(AxisLimits.NoLimits);
            await Assert.That(candlestick.GetPriceRangeInView()).IsEqualTo(CoordinateRange.NoLimits);
            await Assert.That(candlestick.GetOhlcNearX(0)).IsNull();
        }
    }

    /// <summary>Checks each color is used for both the line and the body.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Colors_ApplyToLinesAndBodies()
    {
        var candlestick = new CandlestickPlot(new CrissCross.Plot.DataSources.OHLCSourceArray([])) { RisingColor = Colors.Red, FallingColor = Colors.Blue };

        await Assert.That(candlestick.RisingColor).IsEqualTo(Colors.Red);
        await Assert.That(candlestick.RisingFillStyle.Color).IsEqualTo(Colors.Red);
        await Assert.That(candlestick.FallingColor).IsEqualTo(Colors.Blue);
        await Assert.That(candlestick.FallingFillStyle.Color).IsEqualTo(Colors.Blue);
    }

    /// <summary>Checks a candle and an OHLC bar are as wide as their symbol width, from the low to the high.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CandlestickPlot_AndOhlcPlot_AreAsWideAsTheirSymbolWidth()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[1, 8], PlottableMeasureCases.Length, PlottableMeasureCases.Length, Gen.Bool, Drawn.Of), static input =>
        {
            var (width, high, low, rising) = input;
            var (open, close) = rising ? Drawn.Of(-low, high) : Drawn.Of(high, -low);
            OHLC price = new(open, high, -low, close, DateTime.UnixEpoch, TimeSpan.FromDays(1));
            List<OHLC> prices = [price];
            using var candles = Picture.Blank();
            using var bars = Picture.Blank();
            var candle = candles.Add.Candlestick(prices);
            candle.Sequential = true;
            candle.SymbolWidth = width;
            candle.RisingColor = PlottableMeasureCases.Ink;
            candle.FallingColor = PlottableMeasureCases.Other;
            var ohlc = bars.Add.OHLC(prices);
            ohlc.Sequential = true;
            ohlc.SymbolWidth = width;
            ohlc.RisingStyle.Color = PlottableMeasureCases.Ink;
            ohlc.FallingStyle.Color = PlottableMeasureCases.Other;

            var expected = rising ? PlottableMeasureCases.Ink : PlottableMeasureCases.Other;
            return Fits(Picture.Of(candles).Find(expected)) && Fits(Picture.Of(bars).Find(expected))
                && Listed(candle).Length == 0 && Listed(ohlc).Length == 0
                && candle.Data.GetOHLCs()[0].Equals(price)
                && candle.GetAxisLimits().Equals(ohlc.GetAxisLimits())
                && candle.GetAxisLimits().Bottom <= -low && candle.GetAxisLimits().Top >= high;

            bool Fits(Drawn<int, int, int, int, int> ink) =>
                ink.First > 0
                && Math.Abs(ink.Third - ink.Second - (width * Picture.Unit)) <= PlottableMeasureCases.Rounding + 1
                && Math.Abs(ink.Fifth - ink.Fourth - ((high + low) * Picture.Unit)) <= PlottableMeasureCases.Rounding + 1;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the wick of a candle is drawn with the line style of its direction.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CandlestickPlot_DrawsWicksInTheLineStyleOfTheirDirection()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[1, 3], Gen.Bool, Drawn.Of), static input =>
        {
            var (body, rising) = input;
            OHLC price = new(rising ? -body : body, PlottableSettingDrawingCases.Span, -PlottableSettingDrawingCases.Span, rising ? body : -body, DateTime.UnixEpoch, TimeSpan.FromDays(1));
            List<OHLC> prices = [price];
            using var plot = Picture.Blank();
            var candle = plot.Add.Candlestick(prices);
            candle.Sequential = true;
            candle.RisingFillStyle.Color = Colors.Black;
            candle.FallingFillStyle.Color = Colors.Black;
            candle.RisingLineStyle.Color = PlottableSettingDrawingCases.Ink;
            candle.FallingLineStyle.Color = PlottableSettingDrawingCases.Other;
            candle.RisingLineStyle.Width = PlottableSettingDrawingCases.Thick;
            candle.FallingLineStyle.Width = PlottableSettingDrawingCases.Thick;

            return Picture.Of(plot).Shows(0, PlottableSettingDrawingCases.Span - 1, rising ? PlottableSettingDrawingCases.Ink : PlottableSettingDrawingCases.Other);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Gets the horizontal position of each candle.</summary>
    /// <param name="candles">The candles.</param>
    /// <param name="isSequential">Whether candles are placed by their order.</param>
    /// <returns>The positions.</returns>
    private static double[] GetCenters(OHLC[] candles, bool isSequential)
    {
        var centers = new double[candles.Length];
        for (var i = 0; i < centers.Length; i++)
        {
            centers[i] = isSequential ? i : candles[i].DateTime.DateTime.ToOADate();
        }

        return centers;
    }

    /// <summary>Gets the prices of the candles in part of the axis.</summary>
    /// <param name="candles">The candles.</param>
    /// <param name="centers">The position of each candle.</param>
    /// <param name="start">The start of the part.</param>
    /// <param name="end">The end of the part.</param>
    /// <returns>The lowest and highest price. The lowest is above the highest when there are no candles.</returns>
    private static Drawn<double, double> GetPrices(OHLC[] candles, double[] centers, double start, double end)
    {
        var low = double.PositiveInfinity;
        var high = double.NegativeInfinity;
        for (var i = 0; i < candles.Length; i++)
        {
            if (centers[i] + Half < start || centers[i] - Half > end)
            {
                continue;
            }

            low = Math.Min(low, candles[i].Low);
            high = Math.Max(high, candles[i].High);
        }

        return new(low, high);
    }

    /// <summary>Draws a plot and checks the color at the candles' starting price.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="x">The horizontal position.</param>
    /// <returns>Whether it is red.</returns>
    private static bool IsRed(Plot plot, double x)
    {
        using var bitmap = new SKBitmap(Size, Size);
        using var canvas = new SKCanvas(bitmap);
        plot.Render(canvas, Size, Size);
        canvas.Flush();
        var pixel = plot.GetPixel(new(x, Price));
        return bitmap.GetPixel((int)pixel.X, (int)pixel.Y) == SKColors.Red;
    }
}
