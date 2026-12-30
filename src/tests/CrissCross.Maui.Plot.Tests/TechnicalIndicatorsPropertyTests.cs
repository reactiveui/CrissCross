// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Checks each technical study against a plain version of its definition.</summary>
public sealed class TechnicalIndicatorsPropertyTests
{
    /// <summary>The name of the series used to try refused arguments.</summary>
    private const string Name = "Speed";

    /// <summary>The axis of an output key that differs from every source axis.</summary>
    private const int OutputAxis = 7;

    /// <summary>The conventional RSI period.</summary>
    private const int StrengthPeriod = 14;

    /// <summary>The conventional fast MACD period.</summary>
    private const int FastPeriod = 12;

    /// <summary>The conventional slow MACD period, and the Ichimoku base period and displacement.</summary>
    private const int SlowPeriod = 26;

    /// <summary>The conventional signal period, and the Ichimoku conversion period.</summary>
    private const int SignalPeriod = 9;

    /// <summary>The conventional Bollinger period.</summary>
    private const int BandPeriod = 20;

    /// <summary>The Ichimoku span period.</summary>
    private const int SpanPeriod = 52;

    /// <summary>The conventional number of standard deviations, and the divisor of a pair.</summary>
    private const double Two = 2;

    /// <summary>Gets a generator of study periods.</summary>
    private static Gen<int> Period { get; } = Gen.Int[1, 12];

    /// <summary>Checks the simple moving average is the mean of each full window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SimpleMovingAverage_IsTheMeanOfEachWindow()
    {
        Gen.Select(IndicatorModels.Series, Period, PlotGenerators.Name, Drawn.Of).Sample(static (series, period, name) =>
        {
            var key = new PlotSeriesKey(name, OutputAxis);
            var expected = IndicatorModels.Means(series.Y, period);
            var named = TechnicalIndicators.SimpleMovingAverage(series, period, key);
            return IndicatorModels.IsStudy(TechnicalIndicators.SimpleMovingAverage(series, period), series, $"SMA({period})", expected)
                && named.Key == key && IndicatorModels.Close(named.Y, expected);
        });

        await Assert.That(static () => TechnicalIndicators.SimpleMovingAverage(null!, 1)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks the exponential average weights each new value and starts again after a gap.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExponentialMovingAverage_StartsAgainAfterGaps()
    {
        Gen.Select(IndicatorModels.Series, Period, PlotGenerators.Name, Drawn.Of).Sample(static (series, period, name) =>
        {
            var key = new PlotSeriesKey(name, OutputAxis);
            var expected = IndicatorModels.Exponential(series.Y, period);
            var named = TechnicalIndicators.ExponentialMovingAverage(series, period, key);
            return IndicatorModels.IsStudy(TechnicalIndicators.ExponentialMovingAverage(series, period), series, $"EMA({period})", expected)
                && named.Key == key && IndicatorModels.Close(named.Y, expected);
        });

        await Assert.That(static () => TechnicalIndicators.ExponentialMovingAverage(null!, 1)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks the Relative Strength Index uses Wilder smoothing, over 14 changes unless told otherwise.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RelativeStrengthIndex_UsesWilderSmoothing()
    {
        Gen.Select(IndicatorModels.Series, Period, PlotGenerators.Name, Drawn.Of).Sample(static (series, period, name) =>
        {
            var key = new PlotSeriesKey(name, OutputAxis);
            var expected = IndicatorModels.Strength(series.Y, period);
            var named = TechnicalIndicators.RelativeStrengthIndex(series, period, key);
            var usual = IndicatorModels.Strength(series.Y, StrengthPeriod);
            return IndicatorModels.IsStudy(TechnicalIndicators.RelativeStrengthIndex(series, period), series, $"RSI({period})", expected)
                && IndicatorModels.IsStudy(TechnicalIndicators.RelativeStrengthIndex(series), series, "RSI(14)", usual)
                && named.Key == key && IndicatorModels.Close(named.Y, expected);
        });

        await Assert.That(static () => TechnicalIndicators.RelativeStrengthIndex(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks MACD is the difference of two exponential averages, with its signal and histogram.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MovingAverageConvergenceDivergence_IsTheDifferenceOfTwoAverages()
    {
        Gen.Select(IndicatorModels.Series, Period, Period, Period, Drawn.Of).Sample(static (series, fast, more, signal) =>
        {
            var slow = fast + more;
            return IsMacd(TechnicalIndicators.MovingAverageConvergenceDivergence(series, fast, slow, signal), series, new(fast, slow, signal))
                && IsMacd(TechnicalIndicators.MovingAverageConvergenceDivergence(series), series, new(FastPeriod, SlowPeriod, SignalPeriod));
        });

        await Assert.That(static () => TechnicalIndicators.MovingAverageConvergenceDivergence(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks a period that is not positive, or a fast period that is not the shorter, is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Studies_RefuseImpossiblePeriods()
    {
        var series = PlotSeriesData.Numeric(Name, 0, [1, 1], [1, 1]);
        var period = Gen.Int[-3, 3];

        Gen.Select(period, period, period, Drawn.Of).Sample((first, second, third) =>
        {
            var isMacd = first > 0 && second > first && third > 0;
            return Refuses(() => TechnicalIndicators.MovingAverageConvergenceDivergence(series, first, second, third)) != isMacd
                && Refuses(() => TechnicalIndicators.SimpleMovingAverage(series, first)) == (first <= 0)
                && Refuses(() => TechnicalIndicators.ExponentialMovingAverage(series, first)) == (first <= 0)
                && Refuses(() => TechnicalIndicators.RelativeStrengthIndex(series, first)) == (first <= 0)
                && Refuses(() => TechnicalIndicators.BollingerBands(series, first)) == (first <= 0);
        });

        await Assert.That(() => TechnicalIndicators.MovingAverageConvergenceDivergence(series, 1, 1, 1)).Throws<ArgumentException>();
    }

    /// <summary>Checks the bands sit a number of standard deviations either side of the moving average.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BollingerBands_SitAroundTheMean()
    {
        Gen.Select(IndicatorModels.Series, Period, Gen.Double[0.5, 3], Drawn.Of).Sample(static (series, period, width) =>
            IsBands(TechnicalIndicators.BollingerBands(series, period, width), series, period, width)
            && IsBands(TechnicalIndicators.BollingerBands(series, period), series, period, Two)
            && IsBands(TechnicalIndicators.BollingerBands(series), series, BandPeriod, Two));

        await Assert.That(static () => TechnicalIndicators.BollingerBands(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks a band width that is not a finite positive number is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BollingerBands_RefuseImpossibleWidths()
    {
        var series = PlotSeriesData.Numeric(Name, 0, [1], [1]);

        Gen.OneOf(Gen.Double[-1, 1], Gen.OneOf(0D, double.NaN, double.PositiveInfinity, double.NegativeInfinity)).Sample(width =>
            Refuses(() => TechnicalIndicators.BollingerBands(series, 1, width)) == !(width > 0 && double.IsFinite(width)));

        await Assert.That(() => TechnicalIndicators.BollingerBands(series, 1, 0)).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Checks the five Ichimoku lines: midpoints of 9, 26 and 52 points, moved 26 points.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Ichimoku_UsesDisplacedMidpoints()
    {
        IndicatorModels.Series.Sample(static series =>
        {
            var conversion = IndicatorModels.Midpoints(series.Y, SignalPeriod);
            var baseLine = IndicatorModels.Midpoints(series.Y, SlowPeriod);
            var spanA = new double[series.Y.Count];
            for (var i = 0; i < spanA.Length; i++)
            {
                spanA[i] = (conversion[i] + baseLine[i]) / Two;
            }

            var spanB = IndicatorModels.Shift(IndicatorModels.Midpoints(series.Y, SpanPeriod), SlowPeriod);
            var result = TechnicalIndicators.Ichimoku(series);
            return IndicatorModels.IsStudy(result.Conversion, series, "Ichimoku Conversion", conversion)
                && IndicatorModels.IsStudy(result.Base, series, "Ichimoku Base", baseLine)
                && IndicatorModels.IsStudy(result.LeadingSpanA, series, "Ichimoku Span A", IndicatorModels.Shift(spanA, SlowPeriod))
                && IndicatorModels.IsStudy(result.LeadingSpanB, series, "Ichimoku Span B", spanB)
                && IndicatorModels.IsStudy(result.Lagging, series, "Ichimoku Lagging", IndicatorModels.Shift(series.Y, -SlowPeriod));
        });

        await Assert.That(static () => TechnicalIndicators.Ichimoku(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks whether a call is refused.</summary>
    /// <param name="call">The call.</param>
    /// <returns>Whether it throws an argument exception.</returns>
    private static bool Refuses(Func<object> call)
    {
        try
        {
            _ = call();
            return false;
        }
        catch (ArgumentException)
        {
            return true;
        }
    }

    /// <summary>Checks a MACD result against the plain version.</summary>
    /// <param name="result">The result.</param>
    /// <param name="series">The series studied.</param>
    /// <param name="periods">The fast, slow and signal periods.</param>
    /// <returns>Whether all three lines are right.</returns>
    private static bool IsMacd(MacdResult result, PlotSeriesData series, FastSlowAndSignal periods)
    {
        var macd = IndicatorModels.Difference(IndicatorModels.Exponential(series.Y, periods.Fast), IndicatorModels.Exponential(series.Y, periods.Slow));
        var line = IndicatorModels.Exponential(macd, periods.Signal);
        return IndicatorModels.IsStudy(result.Macd, series, "MACD", macd)
            && IndicatorModels.IsStudy(result.Signal, series, "MACD Signal", line)
            && IndicatorModels.IsStudy(result.Histogram, series, "MACD Histogram", IndicatorModels.Difference(macd, line));
    }

    /// <summary>Checks Bollinger Bands against the plain version.</summary>
    /// <param name="result">The result.</param>
    /// <param name="series">The series studied.</param>
    /// <param name="period">The period.</param>
    /// <param name="width">The number of standard deviations.</param>
    /// <returns>Whether all three bands are right.</returns>
    private static bool IsBands(BollingerBandsResult result, PlotSeriesData series, int period, double width)
    {
        var means = IndicatorModels.Means(series.Y, period);
        var deviations = IndicatorModels.Deviations(series.Y, period);
        var upper = new double[means.Length];
        var lower = new double[means.Length];
        for (var i = 0; i < means.Length; i++)
        {
            upper[i] = means[i] + (deviations[i] * width);
            lower[i] = means[i] - (deviations[i] * width);
        }

        return IndicatorModels.IsStudy(result.Middle, series, "Bollinger Middle", means)
            && IndicatorModels.IsStudy(result.Upper, series, "Bollinger Upper", upper)
            && IndicatorModels.IsStudy(result.Lower, series, "Bollinger Lower", lower);
    }
}
