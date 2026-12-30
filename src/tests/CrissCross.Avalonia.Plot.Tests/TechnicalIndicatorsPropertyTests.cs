// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.Shared.Tests;
using CsCheck;

#if PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot.Tests;
#else
namespace CrissCross.WPF.Plot.Tests;
#endif

/// <summary>Compares each technical study with a plain window-by-window model of its definition.</summary>
public sealed class TechnicalIndicatorsPropertyTests
{
    /// <summary>The largest difference allowed between a study and its model.</summary>
    private const double Tolerance = 1e-6;

    /// <summary>
    /// The largest difference allowed for a band edge. The rolling variance keeps a rounding remainder of about
    /// period x 1e-16 x magnitude squared, and its square root is near 1e-4 for the largest window and values generated here.
    /// </summary>
    private const double BandTolerance = 5e-4;

    /// <summary>The largest generated magnitude.</summary>
    private const double Limit = 1_000;

    /// <summary>The band width, in standard deviations.</summary>
    private const double Deviations = 2;

    /// <summary>The top of the RSI scale.</summary>
    private const double TopOfScale = 100;

    /// <summary>The longest generated series.</summary>
    private const int LongestSeries = 40;

    /// <summary>The longest generated window.</summary>
    private const int LongestPeriod = 8;

    /// <summary>The parts a midpoint divides by.</summary>
    private const double Halves = 2;

    /// <summary>A large offset that keeps whole numbers exact.</summary>
    private const double Offset = 1_000_000_000;

    /// <summary>The largest difference allowed between band widths at the offset.</summary>
    private const double OffsetTolerance = 1e-4;

    /// <summary>The longest series for the long windows.</summary>
    private const int LongestIchimoku = 90;

    /// <summary>The Ichimoku conversion period.</summary>
    private const int ConversionPeriod = 9;

    /// <summary>The Ichimoku base period and shift.</summary>
    private const int BasePeriod = 26;

    /// <summary>The Ichimoku second span period.</summary>
    private const int SpanPeriod = 52;

    /// <summary>The conventional RSI period.</summary>
    private const int RsiPeriod = 14;

    /// <summary>The conventional band period.</summary>
    private const int BandPeriod = 20;

    /// <summary>The conventional fast MACD period.</summary>
    private const int MacdFast = 12;

    /// <summary>Generates values with some gaps.</summary>
    private static readonly Gen<double> _value = Weighted.Choose(
        Weighted.Of(1, Gen.Const(double.NaN)),
        Weighted.Of(1, Gen.Const(double.PositiveInfinity)),
        Weighted.Of(18, Gen.Double[-Limit, Limit]));

    /// <summary>Generates a series and a period.</summary>
    private static readonly Gen<ValuesAndPeriod> _input = Gen.Select(_value.Array[0, LongestSeries], Gen.Int[1, LongestPeriod], static (first, second) => new ValuesAndPeriod(first, second));

    /// <summary>Verifies the simple moving average is the mean of each window, and missing when the window has a gap.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SimpleMovingAverage_MatchesTheMeanOfEachWindow()
    {
        _input.Sample(static input => Matches(
            TechnicalIndicators.SimpleMovingAverage(Series(input.Values), input.Period).Y,
            Windows(input.Values, input.Period, Mean)));

        await Task.CompletedTask;
    }

    /// <summary>Verifies both Bollinger Bands sit the chosen number of deviations from the mean of each window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BollingerBands_MatchTheDeviationOfEachWindow()
    {
        _input.Sample(static input =>
        {
            var bands = TechnicalIndicators.BollingerBands(Series(input.Values), input.Period, Deviations);
            return MiddleIsTheMean(bands, input.Values, input.Period)
                && Matches(bands.Upper.Y, Windows(input.Values, input.Period, static window => Mean(window) + (Deviations * Deviation(window))), BandTolerance)
                && Matches(bands.Lower.Y, Windows(input.Values, input.Period, static window => Mean(window) - (Deviations * Deviation(window))), BandTolerance);
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies the RSI of a series with a gap starts again after the gap, as it would for the values after it alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RelativeStrengthIndex_StartsAgainAfterAGap()
    {
        var run = Gen.Double[-Limit, Limit].Array[0, LongestSeries];
        Gen.Select(run, run, Gen.Int[1, LongestPeriod], Drawn.Of).Sample(static (before, after, period) =>
        {
            var whole = TechnicalIndicators.RelativeStrengthIndex(Series([.. before, double.NaN, .. after]), period).Y;
            var tail = TechnicalIndicators.RelativeStrengthIndex(Series(after), period).Y;
            var expected = new double[tail.Count];
            for (var i = 0; i < expected.Length; i++)
            {
                expected[i] = tail[i];
            }

            var actual = new double[whole.Count - before.Length - 1];
            for (var i = 0; i < actual.Length; i++)
            {
                actual[i] = whole[before.Length + 1 + i];
            }

            return Matches(actual, expected);
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies the RSI stays between zero and one hundred wherever it has a value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RelativeStrengthIndex_StaysWithinItsScale()
    {
        _input.Sample(static input =>
        {
            var result = TechnicalIndicators.RelativeStrengthIndex(Series(input.Values), input.Period).Y;
            for (var i = 0; i < result.Count; i++)
            {
                if (!double.IsNaN(result[i]) && (result[i] < 0 || result[i] > TopOfScale))
                {
                    return false;
                }
            }

            return true;
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies the exponential moving average restarts at each gap and never leaves the range of its values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExponentialMovingAverage_StaysWithinTheRangeSinceTheLastGap()
    {
        _input.Sample(static input =>
        {
            var result = TechnicalIndicators.ExponentialMovingAverage(Series(input.Values), input.Period).Y;
            var minimum = double.PositiveInfinity;
            var maximum = double.NegativeInfinity;
            for (var i = 0; i < input.Values.Length; i++)
            {
                var value = input.Values[i];
                if (!double.IsFinite(value))
                {
                    minimum = double.PositiveInfinity;
                    maximum = double.NegativeInfinity;
                    if (!double.IsNaN(result[i]))
                    {
                        return false;
                    }

                    continue;
                }

                minimum = Math.Min(minimum, value);
                maximum = Math.Max(maximum, value);
                if (!(result[i] >= minimum - Tolerance && result[i] <= maximum + Tolerance))
                {
                    return false;
                }
            }

            return true;
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies a large shared offset, such as a timestamp or a big price, moves the bands without changing their width.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BollingerBands_KeepTheirWidthAtALargeOffset()
    {
        var values = Gen.Int[0, (int)Limit].Select(static v => (double)v).Array[0, LongestSeries];
        Gen.Select(values, Gen.Int[1, LongestPeriod], Drawn.Of).Sample(static (small, period) =>
        {
            var large = new double[small.Length];
            for (var i = 0; i < large.Length; i++)
            {
                large[i] = small[i] + Offset;
            }

            var expected = TechnicalIndicators.BollingerBands(Series(small), period, Deviations);
            var actual = TechnicalIndicators.BollingerBands(Series(large), period, Deviations);
            for (var i = period - 1; i < large.Length; i++)
            {
                var width = actual.Upper.Y[i] - actual.Lower.Y[i];
                if (Math.Abs(width - (expected.Upper.Y[i] - expected.Lower.Y[i])) > OffsetTolerance)
                {
                    return false;
                }
            }

            return true;
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies MACD is the fast average less the slow one, its signal the average of that, and the histogram their difference.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MovingAverageConvergenceDivergence_IsBuiltFromExponentialAverages()
    {
        Gen.Select(_value.Array[0, LongestSeries], Gen.Int[1, LongestPeriod], Gen.Int[1, LongestPeriod], Gen.Int[1, LongestPeriod], Drawn.Of).Sample(
            static (values, fast, more, signal) =>
            {
                var source = Series(values);
                var result = TechnicalIndicators.MovingAverageConvergenceDivergence(source, fast, fast + more, signal);
                var quick = TechnicalIndicators.ExponentialMovingAverage(source, fast).Y;
                var slow = TechnicalIndicators.ExponentialMovingAverage(source, fast + more).Y;
                var line = new double[values.Length];
                for (var i = 0; i < line.Length; i++)
                {
                    line[i] = quick[i] - slow[i];
                }

                var smoothed = TechnicalIndicators.ExponentialMovingAverage(Series(line), signal).Y;
                var histogram = new double[values.Length];
                for (var i = 0; i < histogram.Length; i++)
                {
                    histogram[i] = line[i] - smoothed[i];
                }

                return Matches(result.Macd.Y, line)
                    && LinesMatch(result, smoothed, histogram)
                    && result.Signal.Key.Name == "Study MACD Signal";
            });

        await Assert.That(static () => TechnicalIndicators.MovingAverageConvergenceDivergence(Series([1]), LongestPeriod, LongestPeriod, 1))
            .Throws<ArgumentException>();
    }

    /// <summary>Verifies each Ichimoku line is the middle of its window, shifted as the study defines, and missing over gaps.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Ichimoku_MatchesTheMiddleOfEachWindow()
    {
        _value.Array[0, LongestIchimoku].Sample(static values =>
        {
            var result = TechnicalIndicators.Ichimoku(Series(values));
            var conversion = Windows(values, ConversionPeriod, Middle);
            var baseLine = Windows(values, BasePeriod, Middle);
            var span = Windows(values, SpanPeriod, Middle);
            var leadingA = new double[values.Length];
            var leadingB = new double[values.Length];
            var lagging = new double[values.Length];
            for (var i = 0; i < values.Length; i++)
            {
                leadingA[i] = i >= BasePeriod ? (conversion[i - BasePeriod] + baseLine[i - BasePeriod]) / Halves : double.NaN;
                leadingB[i] = i >= BasePeriod ? span[i - BasePeriod] : double.NaN;
                lagging[i] = i + BasePeriod < values.Length ? values[i + BasePeriod] : double.NaN;
            }

            return IchimokuMatches(result, conversion, baseLine, leadingA, leadingB, lagging);
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies the short forms use the conventional settings, and every study refuses unusable arguments.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShortForms_UseTheConventionalSettings()
    {
        _value.Array[0, LongestIchimoku].Sample(static values =>
        {
            var source = Series(values);
            return Same(TechnicalIndicators.RelativeStrengthIndex(source).Y, TechnicalIndicators.RelativeStrengthIndex(source, RsiPeriod, null).Y)
                && Same(TechnicalIndicators.BollingerBands(source).Upper.Y, TechnicalIndicators.BollingerBands(source, BandPeriod, Deviations).Upper.Y)
                && Same(TechnicalIndicators.BollingerBands(source, RsiPeriod).Lower.Y, TechnicalIndicators.BollingerBands(source, RsiPeriod, Deviations).Lower.Y)
                && Same(
                    TechnicalIndicators.MovingAverageConvergenceDivergence(source).Signal.Y,
                    TechnicalIndicators.MovingAverageConvergenceDivergence(source, MacdFast, BasePeriod, ConversionPeriod).Signal.Y);
        });

        await Assert.That(static () => TechnicalIndicators.SimpleMovingAverage(Series([1]), 0)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => TechnicalIndicators.ExponentialMovingAverage(null!, 1)).Throws<ArgumentNullException>();
        await Assert.That(static () => TechnicalIndicators.Ichimoku(null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => TechnicalIndicators.BollingerBands(Series([1]), 1, 0)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => TechnicalIndicators.BollingerBands(Series([1]), 1, double.NaN)).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Calculates the middle of a window.</summary>
    /// <param name="window">The values.</param>
    /// <returns>Halfway between the lowest and highest.</returns>
    private static double Middle(double[] window)
    {
        var lowest = window[0];
        var highest = window[0];
        foreach (var value in window)
        {
            lowest = Math.Min(lowest, value);
            highest = Math.Max(highest, value);
        }

        return (lowest + highest) / Halves;
    }

    /// <summary>Compares two results exactly, treating NaN as equal to NaN.</summary>
    /// <param name="actual">The first result.</param>
    /// <param name="expected">The second result.</param>
    /// <returns>Whether they agree.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static bool Same(IReadOnlyList<double> actual, IReadOnlyList<double> expected) => Sequences.Same(actual, expected);

    /// <summary>Creates a numeric series with positions as X values.</summary>
    /// <param name="values">The Y values.</param>
    /// <returns>The series.</returns>
    private static PlotSeriesData Series(double[] values)
    {
        var x = new double[values.Length];
        for (var i = 0; i < x.Length; i++)
        {
            x[i] = i;
        }

        return PlotSeriesData.Numeric("Study", 0, x, values);
    }

    /// <summary>Applies a calculation to each full window of finite values.</summary>
    /// <param name="values">The values.</param>
    /// <param name="period">The window length.</param>
    /// <param name="calculate">The calculation.</param>
    /// <returns>The result for each position, or NaN without a full finite window.</returns>
    private static double[] Windows(double[] values, int period, Func<double[], double> calculate)
    {
        var result = new double[values.Length];
        for (var i = 0; i < values.Length; i++)
        {
            result[i] = i >= period - 1 && IsFinite(values[(i - period + 1)..(i + 1)])
                ? calculate(values[(i - period + 1)..(i + 1)])
                : double.NaN;
        }

        return result;
    }

    /// <summary>Checks that every value is finite.</summary>
    /// <param name="window">The values.</param>
    /// <returns>Whether all are finite.</returns>
    private static bool IsFinite(double[] window)
    {
        foreach (var value in window)
        {
            if (!double.IsFinite(value))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Calculates the mean.</summary>
    /// <param name="window">The values.</param>
    /// <returns>The mean.</returns>
    private static double Mean(double[] window)
    {
        var sum = 0D;
        foreach (var value in window)
        {
            sum += value;
        }

        return sum / window.Length;
    }

    /// <summary>Calculates the population standard deviation.</summary>
    /// <param name="window">The values.</param>
    /// <returns>The deviation.</returns>
    private static double Deviation(double[] window)
    {
        var mean = Mean(window);
        var squares = 0D;
        foreach (var value in window)
        {
            squares += (value - mean) * (value - mean);
        }

        return Math.Sqrt(squares / window.Length);
    }

    /// <summary>Compares two results, treating NaN as equal to NaN.</summary>
    /// <param name="actual">The study result.</param>
    /// <param name="expected">The model result.</param>
    /// <param name="tolerance">The largest difference allowed.</param>
    /// <returns>Whether they agree.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool Matches(IReadOnlyList<double> actual, double[] expected, double tolerance = Tolerance)
    {
        if (actual.Count != expected.Length)
        {
            return false;
        }

        for (var i = 0; i < expected.Length; i++)
        {
            var same = double.IsNaN(expected[i]) ? double.IsNaN(actual[i]) : Math.Abs(actual[i] - expected[i]) <= tolerance;
            if (!same)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Checks the middle band is the mean of each window.</summary>
    /// <param name="bands">The bands.</param>
    /// <param name="values">The values of the series.</param>
    /// <param name="period">The window length.</param>
    /// <returns>True if it is.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool MiddleIsTheMean(BollingerBandsResult bands, double[] values, int period) =>
        Matches(bands.Middle.Y, Windows(values, period, Mean), BandTolerance);

    /// <summary>Checks the signal line and the histogram.</summary>
    /// <param name="result">The study.</param>
    /// <param name="signal">The expected signal line.</param>
    /// <param name="histogram">The expected histogram.</param>
    /// <returns>True if both match.</returns>
    private static bool LinesMatch(MacdResult result, IReadOnlyList<double> signal, double[] histogram)
    {
        var expected = new double[signal.Count];
        for (var i = 0; i < expected.Length; i++)
        {
            expected[i] = signal[i];
        }

        return Matches(result.Signal.Y, expected) && Matches(result.Histogram.Y, histogram);
    }

    /// <summary>Checks the five Ichimoku lines.</summary>
    /// <param name="result">The study.</param>
    /// <param name="conversion">The expected conversion line.</param>
    /// <param name="baseLine">The expected base line.</param>
    /// <param name="leadingA">The expected first leading span.</param>
    /// <param name="leadingB">The expected second leading span.</param>
    /// <param name="lagging">The expected lagging span.</param>
    /// <returns>True if all match.</returns>
    private static bool IchimokuMatches(IchimokuResult result, double[] conversion, double[] baseLine, double[] leadingA, double[] leadingB, double[] lagging) =>
        Matches(result.Conversion.Y, conversion)
        && Matches(result.Base.Y, baseLine)
        && Matches(result.LeadingSpanA.Y, leadingA)
        && Matches(result.LeadingSpanB.Y, leadingB)
        && Same(result.Lagging.Y, lagging);
}
