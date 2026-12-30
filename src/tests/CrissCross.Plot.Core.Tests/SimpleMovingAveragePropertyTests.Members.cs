// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Finance;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>SimpleMovingAverage</c>.</summary>
public sealed class SimpleMovingAveragePropertyTests
{
    /// <summary>Checks each mean is that of the last closes, dated by the last of them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MeansDatesAndDateTimes_AverageEachRunOfCloses()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[Two, Six], Gen.Int[1, Reach].Array[Six, Reach], static (n, closes) => new AverageCase(n, closes)), static input =>
        {
            var prices = new OHLC[input.Closes.Length];
            var start = new DateTimeOffset(Reach * Five * Four, 1, 1, 0, 0, 0, TimeSpan.Zero);
            for (var i = 0; i < prices.Length; i++)
            {
                double close = input.Closes[i];
                prices[i] = new(close, close, close, close, start.AddDays(i), TimeSpan.FromDays(1));
            }

            var average = new SimpleMovingAverage(prices, input.Count);
            var expected = prices.Length - input.Count + 1;
            var right = Refuses<ArgumentException>(() => _ = new SimpleMovingAverage(prices, 1))
                && average.Means.Count == expected && average.Dates.Count == expected && average.DateTimes.Count == expected;
            for (var i = 0; right && i < expected; i++)
            {
                double sum = 0;
                for (var k = 0; k < input.Count; k++)
                {
                    sum += input.Closes[i + k];
                }

                var last = prices[i + input.Count - 1].DateTime;
                right = Math.Abs(average.Means[i] - (sum / input.Count)) < Near && average.DateTimes[i] == last
                    && Math.Abs(average.Dates[i] - last.DateTime.ToOADate()) < Near;
            }

            return right;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A window and the closing prices.</summary>
    /// <param name="Count">The window.</param>
    /// <param name="Closes">The closes.</param>
    private readonly record struct AverageCase(int Count, int[] Closes);
}
