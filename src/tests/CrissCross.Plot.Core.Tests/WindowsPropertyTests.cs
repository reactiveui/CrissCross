// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Statistics;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Windows</c>.</summary>
public sealed class WindowsPropertyTests
{
    /// <summary>Checks each moving average and deviation is that of its window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MovingWindows_AreWorkedOutOneByOne()
    {
        var checks = PropertyCheck.Holds(Gen.Select(StatisticsCases.SampleValues, Gen.Int[0, StatisticsCases.Most], Gen.Bool, Drawn.Of), static input =>
        {
            var (values, extra, preserve) = input;
            var window = StatisticsCases.Pair + (extra % (values.Length - 1));
            var leading = preserve ? window - 1 : 0;
            var averages = Series.MovingAverage(values, window, preserve);
            var spreads = Series.SimpleMovingStandardDeviation(values, window, preserve);
            var expected = leading + values.Length - window + 1;
            if (averages.Length != expected || spreads.Length != expected)
            {
                return false;
            }

            for (var index = 0; index < expected; index++)
            {
                if (index < leading)
                {
                    if (!double.IsNaN(averages[index]) || !double.IsNaN(spreads[index]))
                    {
                        return false;
                    }

                    continue;
                }

                var part = values.AsSpan(index - leading, window);
                double mean = 0;
                foreach (var value in part)
                {
                    mean += value / window;
                }

                double squares = 0;
                foreach (var value in part)
                {
                    squares += (value - mean) * (value - mean);
                }

                if (Math.Abs(averages[index] - mean) > StatisticsCases.Close || Math.Abs(spreads[index] - Math.Sqrt(squares / (window - 1))) > StatisticsCases.Close)
                {
                    return false;
                }
            }

            return true;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks windows too short or too long, and statistics of nothing, are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WindowsAndEmptyLists_AreRefused()
    {
        var checks = PropertyCheck.Holds(Gen.Int[StatisticsCases.Pair, StatisticsCases.Most], static count =>
        {
            var values = new double[count];
            double[] none = [];
            return StatisticsCases.Refused<ArgumentException>(() => _ = Series.MovingAverage(values, 1))
                && StatisticsCases.Refused<ArgumentException>(() => _ = Series.MovingAverage(values, count + 1))
                && StatisticsCases.Refused<ArgumentException>(() => _ = Descriptive.Mean(none))
                && StatisticsCases.Refused<ArgumentException>(() => _ = Descriptive.Median(none))
                && StatisticsCases.Refused<ArgumentException>(() => _ = Descriptive.Variance(none))
                && StatisticsCases.Refused<ArgumentException>(() => _ = Descriptive.VarianceP(none));
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
