// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if PLOT_MAUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#elif PLOT_MAUI
namespace CrissCross.Maui.Plot;
#elif PLOT_AVALONIA && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#elif PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot;
#elif PLOT_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#elif PLOT_WINUI
namespace CrissCross.WinUI.Plot;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>Provides shape-preserving reduction for very large historic data sets.</summary>
public static class PlotDataReducer
{
    /// <summary>Provides the minimum useful LTTB rendering budget.</summary>
    private const int MinimumPointCount = 3;

    /// <summary>Provides the number of fixed endpoints in an LTTB result.</summary>
    private const int EndpointCount = 2;

    /// <summary>Reduces a series using the Largest-Triangle-Three-Buckets algorithm.</summary>
    /// <param name="series">The historic series to reduce.</param>
    /// <param name="targetPointCount">The desired maximum point count. It must be at least three.</param>
    /// <returns>The reduced series, or the original series when reduction is unnecessary.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <c>targetPointCount &lt; MinimumPointCount</c>.</exception>
    public static PlotSeriesData LargestTriangleThreeBuckets(PlotSeriesData series, int targetPointCount)
    {
        ArgumentExceptionHelper.ThrowIfNull(series);

        if (targetPointCount < MinimumPointCount)
        {
            throw new ArgumentOutOfRangeException(
                nameof(targetPointCount),
                targetPointCount,
                "At least three points are required for LTTB reduction.");
        }

        if (series.X.Count <= targetPointCount)
        {
            return series;
        }

        var sampledX = new double[targetPointCount];
        var sampledY = new double[targetPointCount];
        sampledX[0] = series.X[0];
        sampledY[0] = series.Y[0];

        var interiorCount = series.X.Count - EndpointCount;
        var bucketCount = targetPointCount - EndpointCount;

        // A gap cannot be a corner of a triangle, so the anchor stays on the last point that has a value.
        var anchorX = series.X[0];
        var anchorY = IsFinite(series.Y[0]) ? series.Y[0] : 0;
        for (var bucket = 0; bucket < bucketCount; bucket++)
        {
            var nextStart = BucketStart(bucket + 1, interiorCount, bucketCount);
            var average = CalculateBucketAverage(series, nextStart, BucketStart(bucket + EndpointCount, interiorCount, bucketCount), anchorY);
            var selectedIndex = SelectLargestTrianglePoint(series, new(BucketStart(bucket, interiorCount, bucketCount), nextStart), new(anchorX, anchorY), average);
            sampledX[bucket + 1] = series.X[selectedIndex];
            sampledY[bucket + 1] = series.Y[selectedIndex];
            if (!IsFinite(series.Y[selectedIndex]))
            {
                continue;
            }

            anchorX = series.X[selectedIndex];
            anchorY = series.Y[selectedIndex];
        }

        sampledX[targetPointCount - 1] = series.X[series.X.Count - 1];
        sampledY[targetPointCount - 1] = series.Y[series.Y.Count - 1];
        return new(series.Key, sampledX, sampledY, series.XAxisKind);
    }

    /// <summary>Gets the index of the first point in a bucket. The first and last points of the series are in no bucket.</summary>
    /// <param name="bucket">The bucket index.</param>
    /// <param name="interiorCount">The number of points between the first and the last.</param>
    /// <param name="bucketCount">The number of buckets those points are split into.</param>
    /// <returns>The index in the series. The bucket ends where the next one starts.</returns>
    /// <remarks>Whole number arithmetic keeps a rounding error from leaving a point out of every bucket.</remarks>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static int BucketStart(int bucket, int interiorCount, int bucketCount) =>
        (int)((long)bucket * interiorCount / bucketCount) + 1;

    /// <summary>Calculates the centroid of the next LTTB bucket.</summary>
    /// <param name="series">The source series.</param>
    /// <param name="start">The index of the first point of that bucket.</param>
    /// <param name="end">The index after its last point.</param>
    /// <param name="fallbackY">The Y value to use when the bucket holds only gaps.</param>
    /// <returns>The next bucket centroid.</returns>
    private static PlotDataPoint CalculateBucketAverage(PlotSeriesData series, int start, int end, double fallbackY)
    {
        var averageStart = Math.Min(series.X.Count - 1, start);
        var averageEnd = Math.Min(series.X.Count, end);
        var averageCount = Math.Max(1, averageEnd - averageStart);
        var averageX = 0D;
        var sumY = 0D;
        var valueCount = 0;
        for (var i = averageStart; i < averageEnd; i++)
        {
            averageX += series.X[i];
            if (!IsFinite(series.Y[i]))
            {
                continue;
            }

            sumY += series.Y[i];
            valueCount++;
        }

        return new(averageX / averageCount, valueCount == 0 ? fallbackY : sumY / valueCount);
    }

    /// <summary>Selects the point that forms the largest triangle for one LTTB bucket.</summary>
    /// <param name="series">The source series.</param>
    /// <param name="range">The first index of the bucket and the index after its last.</param>
    /// <param name="anchor">The previously selected point.</param>
    /// <param name="average">The next bucket centroid.</param>
    /// <returns>The selected source point index.</returns>
    private static int SelectLargestTrianglePoint(
        PlotSeriesData series,
        BucketRange range,
        PlotDataPoint anchor,
        PlotDataPoint average)
    {
        var maximumArea = double.MinValue;
        var nextIndex = range.Start;
        for (var i = range.Start; i < range.End; i++)
        {
            var area = Math.Abs(
                ((anchor.X - average.X) * (series.Y[i] - anchor.Y)) - ((anchor.X - series.X[i]) * (average.Y - anchor.Y)));

            // A gap has no area, and never compares greater.
            if (double.IsNaN(area) || area <= maximumArea)
            {
                continue;
            }

            maximumArea = area;
            nextIndex = i;
        }

        return nextIndex;
    }

    /// <summary>Determines whether a value is neither NaN nor infinite.</summary>
    /// <param name="value">The value to inspect.</param>
    /// <returns><see langword="true"/> when the value is finite.</returns>
    private static bool IsFinite(double value) => !double.IsNaN(value) && !double.IsInfinity(value);
}
