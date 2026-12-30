// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.DataSources;

/// <summary>The index, limit and pixel rules of evenly spaced signals, for any <see cref="ISampledSignalSource"/>.</summary>
public static class SignalSources
{
    /// <summary>How many samples are read at once when looking past values that are not finite.</summary>
    private const int BadValueBlock = 1024;

    /// <summary>Gets the index of the sample at or before a position. Positions before the first sample give a negative index.</summary>
    /// <param name="x">The horizontal position.</param>
    /// <param name="offset">The position of the first sample.</param>
    /// <param name="period">The distance between samples.</param>
    /// <returns>The index.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetIndex(double x, double offset, double period)
    {
        // Rounding down keeps a position just before the first sample out of index nought.
        return (int)Math.Floor((x - offset) / period);
    }

    /// <summary>Gets the index of the sample at or before a position, kept inside the samples that are shown.</summary>
    /// <typeparam name="TSource">The source type.</typeparam>
    /// <param name="source">The source.</param>
    /// <param name="x">The horizontal position.</param>
    /// <param name="visibleDataOnly">Whether to keep the index inside the shown samples.</param>
    /// <returns>The index.</returns>
    public static int GetIndex<TSource>(TSource source, double x, bool visibleDataOnly)
        where TSource : ISampleRangeSource
    {
        ArgumentExceptionHelper.ThrowIfNull(source);

        var index = GetIndex(x, source.XOffset, source.Period);
        return visibleDataOnly ? Math.Min(Math.Max(index, source.MinRenderIndex), source.MaxRenderIndex) : index;
    }

    /// <summary>Checks whether any shown sample lies within a horizontal range.</summary>
    /// <typeparam name="TSource">The source type.</typeparam>
    /// <param name="source">The source.</param>
    /// <param name="minimum">The low end of the range.</param>
    /// <param name="maximum">The high end of the range.</param>
    /// <returns>Whether one does.</returns>
    public static bool RangeContains<TSource>(TSource source, double minimum, double maximum)
        where TSource : ISampleRangeSource
    {
        var first = GetIndex(source, minimum, false);
        var last = GetIndex(source, maximum, false);
        return last >= source.MinRenderIndex && first <= source.MaxRenderIndex;
    }

    /// <summary>Gets the limits of the shown samples, with scale and offset.</summary>
    /// <typeparam name="TSource">The source type.</typeparam>
    /// <param name="source">The source.</param>
    /// <returns>The limits.</returns>
    public static AxisLimits GetLimits<TSource>(TSource source)
        where TSource : ISampleRangeSource
    {
        ArgumentExceptionHelper.ThrowIfNull(source);

        var first = source.MinRenderIndex;
        var last = source.MaxRenderIndex;
        var rangeY = source.GetLimitsY(first, last);

        // An infinite or missing value spoils the range of every block that holds one, so those are read again in parts.
        if (!IsFinite(rangeY))
        {
            rangeY = GetFiniteLimitsY(source, first, last);
        }

        return new(
            left: source.XOffset + (first * source.Period),
            right: source.XOffset + (last * source.Period),
            bottom: (rangeY.Min * source.YScale) + source.YOffset,
            top: (rangeY.Max * source.YScale) + source.YOffset);
    }

    /// <summary>Works out what one column of pixels shows of a signal.</summary>
    /// <typeparam name="TSource">The source type.</typeparam>
    /// <param name="source">The source.</param>
    /// <param name="axes">The axes.</param>
    /// <param name="pixelIndex">The column, counted from the left of the data area.</param>
    /// <returns>The column.</returns>
    public static PixelColumn CreatePixelColumn<TSource>(TSource source, IAxes axes, int pixelIndex)
        where TSource : ISampledSignalSource
    {
        ArgumentExceptionHelper.ThrowIfNull(source);
        ArgumentExceptionHelper.ThrowIfNull(axes);

        var pixelX = axes.DataRect.Left + pixelIndex;
        var left = axes.GetCoordinateX(pixelX);
        var right = axes.GetCoordinateX(pixelX + 1);
        var isRising = left <= right;
        var low = isRising ? left : right;
        var high = isRising ? right : left;
        if (!RangeContains(source, low, high))
        {
            return PixelColumn.WithoutData(pixelX);
        }

        var first = GetIndex(source, low, true);
        var last = GetIndex(source, high, true);
        var entry = isRising ? first : last;
        var exit = isRising ? last : first;
        var range = source.GetLimitsY(first, last);
        var scale = source.YScale;
        var offset = source.YOffset;
        return new(
            pixelX,
            axes.GetPixelY((source.GetY(entry) * scale) + offset),
            axes.GetPixelY((source.GetY(exit) * scale) + offset),
            axes.GetPixelY((range.Min * scale) + offset),
            axes.GetPixelY((range.Max * scale) + offset));
    }

    /// <summary>Reads samples as numbers, from one index to another.</summary>
    /// <typeparam name="T">The kind of sample.</typeparam>
    /// <param name="ys">The samples.</param>
    /// <param name="first">The first index to read.</param>
    /// <param name="last">The last index to read.</param>
    /// <returns>The samples as numbers.</returns>
    internal static IEnumerable<double> ReadYs<T>(T[] ys, int first, int last)
    {
        for (var i = first; i <= last; i++)
        {
            yield return NumericConversion.GenericToDouble(ref ys[i]);
        }
    }

    /// <summary>Lists numbers from one index to another.</summary>
    /// <param name="ys">The numbers.</param>
    /// <param name="first">The first index to list.</param>
    /// <param name="last">The last index to list.</param>
    /// <returns>The numbers in the range.</returns>
    internal static IEnumerable<double> ReadDoubles(IReadOnlyList<double> ys, int first, int last)
    {
        for (var i = first; i <= last; i++)
        {
            yield return ys[i];
        }
    }

    /// <summary>Checks whether both ends of a range are real numbers.</summary>
    /// <param name="range">The range.</param>
    /// <returns>Whether they are.</returns>
    private static bool IsFinite(SignalRangeY range) => NumericConversion.IsReal(range.Min) && NumericConversion.IsReal(range.Max);

    /// <summary>Widens a range, which is not a number while nothing is included.</summary>
    /// <param name="range">The range to include.</param>
    /// <param name="low">The low end.</param>
    /// <param name="high">The high end.</param>
    private static void Include(SignalRangeY range, ref double low, ref double high)
    {
        low = double.IsNaN(low) ? range.Min : Math.Min(low, range.Min);
        high = double.IsNaN(high) ? range.Max : Math.Max(high, range.Max);
    }

    /// <summary>Gets the range of the finite samples, reading single samples only in blocks that hold other values.</summary>
    /// <typeparam name="TSource">The source type.</typeparam>
    /// <param name="source">The source.</param>
    /// <param name="firstIndex">The first index.</param>
    /// <param name="lastIndex">The last index.</param>
    /// <returns>The range, which is not a number when no sample is finite.</returns>
    private static SignalRangeY GetFiniteLimitsY<TSource>(TSource source, int firstIndex, int lastIndex)
        where TSource : ISampleRangeSource
    {
        var low = double.NaN;
        var high = double.NaN;
        for (var start = firstIndex; start <= lastIndex; start += BadValueBlock)
        {
            var end = Math.Min(lastIndex, start + BadValueBlock - 1);
            var block = source.GetLimitsY(start, end);
            if (IsFinite(block))
            {
                Include(block, ref low, ref high);
                continue;
            }

            for (var index = start; index <= end; index++)
            {
                var value = source.GetLimitsY(index, index);
                if (IsFinite(value))
                {
                    Include(value, ref low, ref high);
                }
            }
        }

        return new(low, high);
    }
}
