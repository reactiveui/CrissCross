// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Finance;
using CsCheck;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>BollingerBands</c>.</summary>
public sealed class BollingerBandsPropertyTests
{
    /// <summary>The furthest that two ways of adding the same numbers may differ.</summary>
    private const double Tolerance = 1e-6;

    /// <summary>The largest price.</summary>
    private const int MaximumPrice = 1_000;

    /// <summary>The most prices in a series.</summary>
    private const int MaximumCount = 30;

    /// <summary>The first day of a price series.</summary>
    private static readonly DateTime FirstDay = new(2_024, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);

    /// <summary>Makes prices and the length of a window that fits in them. A window often covers every price.</summary>
    private static readonly Gen<Drawn<int[], int>> Windows =
        from prices in Gen.Int[0, MaximumPrice].Array[2, MaximumCount]
        from window in Weighted.Choose(Weighted.Of(1, Gen.Const(prices.Length)), Weighted.Of(1, Gen.Const(2)), Weighted.Of(2, Gen.Int[2, prices.Length]))
        select Drawn.Of(prices, window);

    /// <summary>Checks each average and band is drawn at the last day of its window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PriceStudies_UseTheLastDayOfEachWindow() =>
        await Assert.That(static () => Windows.Sample(static sample =>
        {
            const double Width = 1.5;
            List<OHLC> prices = [];
            foreach (var price in sample.First)
            {
                prices.Add(new(price, price, price, price, FirstDay.AddDays(prices.Count), TimeSpan.FromDays(1)));
            }

            SimpleMovingAverage average = new(prices, sample.Second);
            BollingerBands bands = new(prices, sample.Second, Width);
            var firstDay = FirstDay.AddDays(sample.Second - 1);
            for (var i = 0; i < average.Means.Count; i++)
            {
                var window = sample.First[i..(i + sample.Second)];
                var isOnDay = average.DateTimes[i] == firstDay.AddDays(i)
                    && Exactly.Same(average.Dates[i], firstDay.AddDays(i).ToOADate())
                    && bands.DateTimes[i] == average.DateTimes[i]
                    && Exactly.Same(bands.Dates[i], average.Dates[i]);
                var isAroundMean = Math.Abs(bands.UpperValues[i] - MeanOf(window) - (Width * DeviationOf(window))) < Tolerance
                    && Math.Abs(MeanOf(window) - bands.LowerValues[i] - (Width * DeviationOf(window))) < Tolerance;
                if (!isOnDay || !isAroundMean)
                {
                    return false;
                }
            }

            return Matches(average.Means, sample.First, sample.Second, MeanOf) && bands.Means.SequenceEqual(average.Means);
        })).ThrowsNothing();

    /// <summary>Compares results with a calculation over each window.</summary>
    /// <param name="actual">The results.</param>
    /// <param name="prices">The prices.</param>
    /// <param name="window">The length of the window.</param>
    /// <param name="calculate">The calculation.</param>
    /// <returns><see langword="true"/> when they match; otherwise, <see langword="false"/>.</returns>
    private static bool Matches(IReadOnlyList<double> actual, int[] prices, int window, Func<int[], double> calculate)
    {
        if (actual.Count != prices.Length - window + 1)
        {
            return false;
        }

        for (var i = 0; i < actual.Count; i++)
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
