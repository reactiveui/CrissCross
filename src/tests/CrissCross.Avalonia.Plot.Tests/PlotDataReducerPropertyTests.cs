// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot.Tests;
#else
namespace CrissCross.WPF.Plot.Tests;
#endif

/// <summary>Checks the rules every reduced series must keep.</summary>
public sealed class PlotDataReducerPropertyTests
{
    /// <summary>The series name.</summary>
    private const string SeriesName = "Reduced";

    /// <summary>The largest generated magnitude.</summary>
    private const double Limit = 1_000;

    /// <summary>The longest generated series.</summary>
    private const int LongestSeries = 60;

    /// <summary>The smallest budget the reducer accepts.</summary>
    private const int SmallestBudget = 3;

    /// <summary>The largest generated budget.</summary>
    private const int LargestBudget = 20;

    /// <summary>The index of the point kept between the ends of the series that starts with a gap.</summary>
    private const int GapFirstChosen = 2;

    /// <summary>The X values of the series that starts with a gap.</summary>
    private static readonly double[] GapFirstX = [0, 1, 2, 3];

    /// <summary>The Y values of the series that starts with a gap.</summary>
    private static readonly double[] GapFirstY = [double.NaN, 1, 5, 2];

    /// <summary>Verifies a lone spike survives reduction even when the series has a gap.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LargestTriangleThreeBuckets_KeepsASpikeBesideAGap()
    {
        Gen.Select(Gen.Int[SmallestBudget + 1, LongestSeries], Gen.Int[SmallestBudget, LargestBudget], Gen.Int[0, LongestSeries], Gen.Int[0, LongestSeries], Drawn.Of)
            .Sample(static (length, budget, spike, gap) =>
            {
                var x = new double[length];
                var y = new double[length];
                for (var i = 0; i < length; i++)
                {
                    x[i] = i;
                }

                y[gap % length] = double.NaN;
                y[spike % length] = Limit;
                var reduced = PlotDataReducer.LargestTriangleThreeBuckets(PlotSeriesData.Numeric(SeriesName, 0, x, y), budget);
                for (var i = 0; i < reduced.Y.Count; i++)
                {
                    if (reduced.Y[i].CompareTo(Limit) == 0)
                    {
                        return true;
                    }
                }

                return false;
            });

        await Task.CompletedTask;
    }

    /// <summary>Verifies a series that starts with a gap is reduced from an anchor of zero.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LargestTriangleThreeBuckets_AnchorsAtZeroWhenTheFirstValueIsAGap()
    {
        var series = PlotSeriesData.Numeric(SeriesName, 0, GapFirstX, GapFirstY);

        var reduced = PlotDataReducer.LargestTriangleThreeBuckets(series, SmallestBudget);

        await Assert.That(reduced.X.Count).IsEqualTo(SmallestBudget);
        await Assert.That(reduced.X[1]).IsEqualTo(GapFirstX[GapFirstChosen]);
        await Assert.That(reduced.X[^1]).IsEqualTo(GapFirstX[^1]);
        await Assert.That(double.IsNaN(reduced.Y[0])).IsTrue();
        await Assert.That(reduced.Y[1]).IsEqualTo(GapFirstY[GapFirstChosen]);
        await Assert.That(reduced.Y[^1]).IsEqualTo(GapFirstY[^1]);
    }

    /// <summary>Verifies every point between the ends falls in exactly one bucket, and no bucket is empty.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BucketStart_SplitsEveryInteriorPointIntoOneBucket()
    {
        Gen.Select(Gen.Int[1, LongestSeries], Gen.Int[0, LongestSeries], Drawn.Of).Sample(static (buckets, extra) =>
        {
            var interior = buckets + extra;
            var next = 1;
            for (var bucket = 0; bucket < buckets; bucket++)
            {
                var start = PlotDataReducer.BucketStart(bucket, interior, buckets);
                var end = PlotDataReducer.BucketStart(bucket + 1, interior, buckets);
                if (start != next || end <= start)
                {
                    return false;
                }

                next = end;
            }

            return next == interior + 1;
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies a budget below three points and a missing series are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LargestTriangleThreeBuckets_RefusesUnusableArguments()
    {
        await Assert.That(static () => PlotDataReducer.LargestTriangleThreeBuckets(PlotSeriesData.Numeric(SeriesName, 0, [1], [1]), SmallestBudget - 1))
            .Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => PlotDataReducer.LargestTriangleThreeBuckets(null!, SmallestBudget)).Throws<ArgumentNullException>();
    }

    /// <summary>Verifies a reduced series fits the budget, keeps both ends and takes each source point at most once, in order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LargestTriangleThreeBuckets_TakesDistinctSourcePointsInOrder()
    {
        var values = Gen.OneOf(Gen.Int[0, 3].Select(static value => (double)value), Gen.Double[-Limit, Limit]);
        Gen.Select(values.Array[0, LongestSeries], Gen.Int[SmallestBudget, LargestBudget], Drawn.Of).Sample(static (y, budget) =>
        {
            var x = new double[y.Length];
            for (var i = 0; i < x.Length; i++)
            {
                x[i] = i;
            }

            var reduced = PlotDataReducer.LargestTriangleThreeBuckets(PlotSeriesData.Numeric(SeriesName, 0, x, y), budget);
            if (reduced.X.Count != Math.Min(y.Length, budget))
            {
                return false;
            }

            for (var i = 0; i < reduced.X.Count; i++)
            {
                var index = (int)reduced.X[i];
                if (BitConverter.DoubleToInt64Bits(reduced.Y[i]) != BitConverter.DoubleToInt64Bits(y[index]) || (i > 0 && reduced.X[i] <= reduced.X[i - 1]))
                {
                    return false;
                }
            }

            return y.Length == 0 || (reduced.X[0] is 0 && (int)reduced.X[^1] == y.Length - 1);
        });

        await Task.CompletedTask;
    }
}
