// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Checks the reducer against a plain Largest-Triangle-Three-Buckets.</summary>
public sealed class PlotDataReducerPropertyTests
{
    /// <summary>The smallest number of points a series can be reduced to.</summary>
    private const int Smallest = 3;

    /// <summary>The first and last points, which are always kept.</summary>
    private const int Ends = 2;

    /// <summary>The index of the point kept between the ends of the series that starts with a gap.</summary>
    private const int GapFirstChosen = 2;

    /// <summary>The X values of the series that starts with a gap.</summary>
    private static readonly double[] GapFirstX = [0, 1, 2, 3];

    /// <summary>The Y values of the series that starts with a gap.</summary>
    private static readonly double[] GapFirstY = [double.NaN, 1, 5, 2];

    /// <summary>Checks a long series keeps its ends and the point of the largest triangle from each bucket.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LargestTriangleThreeBuckets_MatchesThePlainAlgorithm()
    {
        Gen.Select(IndicatorModels.Series, Gen.Int[Smallest, 20], Drawn.Of).Sample(static (series, target) =>
        {
            var reduced = PlotDataReducer.LargestTriangleThreeBuckets(series, target);
            return series.X.Count <= target ? ReferenceEquals(reduced, series) : IsReduction(reduced, series, Choose(series, target));
        });

        await Assert.That(static () => PlotDataReducer.LargestTriangleThreeBuckets(null!, Smallest)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks a series that starts with a gap is reduced from an anchor of zero.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LargestTriangleThreeBuckets_AnchorsAtZeroWhenTheFirstValueIsAGap()
    {
        var series = PlotSeriesData.Numeric("Speed", 0, GapFirstX, GapFirstY);

        var reduced = PlotDataReducer.LargestTriangleThreeBuckets(series, Smallest);

        await Assert.That(reduced.X.Count).IsEqualTo(Smallest);
        await Assert.That(reduced.X[1]).IsEqualTo(GapFirstX[GapFirstChosen]);
        await Assert.That(reduced.X[^1]).IsEqualTo(GapFirstX[^1]);
        await Assert.That(double.IsNaN(reduced.Y[0])).IsTrue();
        await Assert.That(reduced.Y[1]).IsEqualTo(GapFirstY[GapFirstChosen]);
        await Assert.That(reduced.Y[^1]).IsEqualTo(GapFirstY[^1]);
    }

    /// <summary>Checks a budget of less than three points is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LargestTriangleThreeBuckets_RefusesFewerThanThreePoints()
    {
        Gen.Select(IndicatorModels.Series, Gen.Int[int.MinValue, Smallest - 1], Drawn.Of).Sample(static (series, target) =>
        {
            try
            {
                _ = PlotDataReducer.LargestTriangleThreeBuckets(series, target);
                return false;
            }
            catch (ArgumentOutOfRangeException)
            {
                return true;
            }
        });

        await Assert.That(static () => PlotDataReducer.LargestTriangleThreeBuckets(PlotSeriesData.Numeric("Speed", 0, [], []), Ends))
            .Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Checks a reduced series holds the chosen points.</summary>
    /// <param name="reduced">The reduced series.</param>
    /// <param name="series">The full series.</param>
    /// <param name="chosen">The indexes that should be kept.</param>
    /// <returns>Whether it is right.</returns>
    private static bool IsReduction(PlotSeriesData reduced, PlotSeriesData series, List<int> chosen)
    {
        var x = new double[chosen.Count];
        var y = new double[chosen.Count];
        for (var i = 0; i < chosen.Count; i++)
        {
            x[i] = series.X[chosen[i]];
            y[i] = series.Y[chosen[i]];
        }

        return reduced.Key == series.Key && reduced.XAxisKind == series.XAxisKind
            && PlotGenerators.Matches(reduced.X, x) && PlotGenerators.Matches(reduced.Y, y);
    }

    /// <summary>Chooses the points a plain reduction keeps.</summary>
    /// <param name="series">The full series.</param>
    /// <param name="target">The number of points to keep.</param>
    /// <returns>The indexes kept.</returns>
    private static List<int> Choose(PlotSeriesData series, int target)
    {
        var buckets = target - Ends;
        var interior = series.X.Count - Ends;
        List<int> chosen = [0];
        var anchor = new ChooseXAndY(series.X[0], double.IsFinite(series.Y[0]) ? series.Y[0] : 0);
        for (var bucket = 0; bucket < buckets; bucket++)
        {
            var start = (bucket * interior / buckets) + 1;
            var end = ((bucket + 1) * interior / buckets) + 1;

            // The bucket after the last one holds only the last point.
            var nextEnd = bucket + 1 == buckets ? series.X.Count : ((bucket + 1 + 1) * interior / buckets) + 1;
            var best = Largest(series, new(start, end), anchor, Centroid(series, new(end, nextEnd), anchor.Y));
            chosen.Add(best);
            anchor = double.IsFinite(series.Y[best]) ? new ChooseXAndY(series.X[best], series.Y[best]) : anchor;
        }

        chosen.Add(series.X.Count - 1);
        return chosen;
    }

    /// <summary>Averages a bucket, leaving gaps out of the Y average.</summary>
    /// <param name="series">The series.</param>
    /// <param name="bucket">The first index and the index after the last.</param>
    /// <param name="fallback">The Y value of a bucket of gaps.</param>
    /// <returns>The centre.</returns>
    private static ChooseXAndY Centroid(PlotSeriesData series, StartAndEnd bucket, double fallback)
    {
        var sumX = 0D;
        var sumY = 0D;
        var values = 0;
        for (var i = bucket.Start; i < bucket.End; i++)
        {
            sumX += series.X[i];
            var isValue = double.IsFinite(series.Y[i]);
            sumY += isValue ? series.Y[i] : 0;
            values += isValue ? 1 : 0;
        }

        return new(sumX / (bucket.End - bucket.Start), values == 0 ? fallback : sumY / values);
    }

    /// <summary>Finds the first point of a bucket that makes the largest triangle.</summary>
    /// <param name="series">The series.</param>
    /// <param name="bucket">The first index and the index after the last.</param>
    /// <param name="anchor">The point kept before.</param>
    /// <param name="next">The centre of the next bucket.</param>
    /// <returns>The index.</returns>
    private static int Largest(PlotSeriesData series, StartAndEnd bucket, ChooseXAndY anchor, ChooseXAndY next)
    {
        var best = bucket.Start;
        var largest = double.MinValue;
        for (var i = bucket.Start; i < bucket.End; i++)
        {
            var area = Math.Abs(((anchor.X - next.X) * (series.Y[i] - anchor.Y)) - ((anchor.X - series.X[i]) * (next.Y - anchor.Y)));
            if (area <= largest || double.IsNaN(area))
            {
                continue;
            }

            best = i;
            largest = area;
        }

        return best;
    }
}
