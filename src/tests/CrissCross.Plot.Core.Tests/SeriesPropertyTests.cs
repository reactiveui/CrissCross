// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Statistics;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks moving averages, moving deviations and the price studies built on them against their definitions.</summary>
public sealed class SeriesPropertyTests
{
    /// <summary>The largest price.</summary>
    private const int MaximumPrice = 1_000;

    /// <summary>The most prices in a series.</summary>
    private const int MaximumCount = 30;

    /// <summary>The furthest that two ways of adding the same numbers may differ.</summary>
    private const double Tolerance = 1e-6;

    /// <summary>Makes prices and the length of a window that fits in them. A window often covers every price.</summary>
    private static readonly Gen<Drawn<int[], int>> Windows =
        from prices in Gen.Int[0, MaximumPrice].Array[2, MaximumCount]
        from window in Weighted.Choose(Weighted.Of(1, Gen.Const(prices.Length)), Weighted.Of(1, Gen.Const(2)), Weighted.Of(2, Gen.Int[2, prices.Length]))
        select Drawn.Of(prices, window);

    /// <summary>Checks there is one average for each full window, worked out from the values in it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MovingAverage_CoversEveryFullWindow() =>
        await Assert.That(static () => Windows.Sample(static sample =>
        {
            var values = Array.ConvertAll(sample.First, static price => (double)price);
            return Matches(Series.MovingAverage(values, sample.Second), sample.First, sample.Second, MeanOf);
        })).ThrowsNothing();

    /// <summary>Checks there is one sample deviation for each full window, worked out from the values in it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MovingDeviation_CoversEveryFullWindow() =>
        await Assert.That(static () => Windows.Sample(static sample =>
        {
            var values = Array.ConvertAll(sample.First, static price => (double)price);
            return Matches(Series.SimpleMovingStandardDeviation(values, sample.Second), sample.First, sample.Second, DeviationOf);
        })).ThrowsNothing();

    /// <summary>Checks keeping the length only adds NaN in front.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PreserveLength_OnlyAddsNaNInFront() =>
        await Assert.That(static () => Windows.Sample(static sample =>
        {
            var values = Array.ConvertAll(sample.First, static price => (double)price);
            var full = Series.MovingAverage(values, sample.Second, preserveLength: true);
            var isPadded = Array.TrueForAll(full[..(sample.Second - 1)], double.IsNaN);
            return full.Length == values.Length && isPadded && full.AsSpan(sample.Second - 1).SequenceEqual(Series.MovingAverage(values, sample.Second));
        })).ThrowsNothing();

    /// <summary>Checks a window must hold two values, and no more than there are.</summary>
    /// <param name="window">The length of the window.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(1)]
    [Arguments(4)]
    public async Task Window_MustFitTheValues(int window)
    {
        double[] values = [1, 1, 1];
        await Assert.That(() => Series.MovingAverage(values, window)).Throws<ArgumentException>();
        await Assert.That(() => Series.SimpleMovingStandardDeviation(values, window)).Throws<ArgumentException>();
    }

    /// <summary>Compares results with a calculation over each window.</summary>
    /// <param name="actual">The results.</param>
    /// <param name="prices">The prices.</param>
    /// <param name="window">The length of the window.</param>
    /// <param name="calculate">The calculation.</param>
    /// <returns><see langword="true"/> when they match; otherwise, <see langword="false"/>.</returns>
    private static bool Matches(double[] actual, int[] prices, int window, Func<int[], double> calculate)
    {
        if (actual.Length != prices.Length - window + 1)
        {
            return false;
        }

        for (var i = 0; i < actual.Length; i++)
        {
            if (Math.Abs(actual[i] - calculate(prices[i..(i + window)])) >= Tolerance)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Works out a mean from a whole-number total.</summary>
    /// <param name="values">The values.</param>
    /// <returns>The mean.</returns>
    private static double MeanOf(int[] values)
    {
        long total = 0;
        foreach (var value in values)
        {
            total += value;
        }

        return (double)total / values.Length;
    }

    /// <summary>Works out a sample deviation from whole-number totals.</summary>
    /// <param name="values">The values.</param>
    /// <returns>The sample standard deviation.</returns>
    private static double DeviationOf(int[] values)
    {
        long total = 0;
        long squares = 0;
        foreach (var value in values)
        {
            total += value;
            squares += (long)value * value;
        }

        return Math.Sqrt((double)((values.Length * squares) - (total * total)) / values.Length / (values.Length - 1));
    }
}
