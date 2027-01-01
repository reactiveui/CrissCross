// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using CrissCross.Compat;
using CrissCross.Plot.Compat;

namespace CrissCross.Plot.DataSources;

/// <summary>Finds the lowest and highest of many numbers. No numbers give positive infinity as the lowest and negative infinity as the highest.</summary>
internal static class NumberRanges
{
    /// <summary>Gets the lowest and highest number. One NaN makes both NaN.</summary>
    /// <typeparam name="T">The type of the numbers.</typeparam>
    /// <param name="values">The numbers.</param>
    /// <returns>The lowest and highest.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static SignalRangeY Of<T>(ReadOnlySpan<T> values) => NumberLanes.Measure(values);

    /// <summary>Gets the lowest and highest number of part of a list. One NaN makes both NaN.</summary>
    /// <typeparam name="T">The type of the numbers.</typeparam>
    /// <param name="values">The list.</param>
    /// <param name="first">The place of the first number.</param>
    /// <param name="last">The place of the last number. One before the first means no numbers.</param>
    /// <returns>The lowest and highest.</returns>
    internal static SignalRangeY Of<T>(IReadOnlyList<T> values, int first, int last)
    {
        var low = double.PositiveInfinity;
        var high = double.NegativeInfinity;
        if (last < first)
        {
            return new(low, high);
        }

        if (ListSpans.TryGetSpan(values, out var span))
        {
            return Of(span.Slice(first, last - first + 1));
        }

        for (var index = first; index <= last; index++)
        {
            var value = NumericConversion.GenericToDouble(values, index);
            low = Math.Min(low, value);
            high = Math.Max(high, value);
        }

        return new(low, high);
    }

    /// <summary>Gets the lowest and highest number by looking at each. One NaN makes both NaN.</summary>
    /// <typeparam name="T">The type of the numbers.</typeparam>
    /// <param name="values">The numbers.</param>
    /// <returns>The lowest and highest.</returns>
    internal static SignalRangeY MeasureEach<T>(ReadOnlySpan<T> values)
    {
        var low = double.PositiveInfinity;
        var high = double.NegativeInfinity;
        foreach (var item in values)
        {
            var held = item;
            var value = NumericConversion.GenericToDouble(ref held);
            low = Math.Min(low, value);
            high = Math.Max(high, value);
        }

        return new(low, high);
    }

    /// <summary>Gets the lowest and highest X and Y by looking at each point. One NaN makes both ends NaN.</summary>
    /// <param name="points">The points.</param>
    /// <param name="xs">Receives the lowest and highest X.</param>
    /// <param name="ys">Receives the lowest and highest Y.</param>
    internal static void MeasureEach(ReadOnlySpan<Coordinates> points, out SignalRangeY xs, out SignalRangeY ys)
    {
        xs = new(double.PositiveInfinity, double.NegativeInfinity);
        ys = xs;
        foreach (var point in points)
        {
            xs = new(Math.Min(xs.Min, point.X), Math.Max(xs.Max, point.X));
            ys = new(Math.Min(ys.Min, point.Y), Math.Max(ys.Max, point.Y));
        }
    }

    /// <summary>Gets the lowest and highest number that is not NaN.</summary>
    /// <param name="values">The numbers.</param>
    /// <returns>The lowest and highest.</returns>
    internal static SignalRangeY WithoutNaN(ReadOnlySpan<double> values)
    {
        // Most data has no gap, and then the fast way has the answer.
        var range = Of(values);
        if (!double.IsNaN(range.Min))
        {
            return range;
        }

        var low = double.PositiveInfinity;
        var high = double.NegativeInfinity;
        foreach (var value in values)
        {
            low = value < low ? value : low;
            high = value > high ? value : high;
        }

        return new(low, high);
    }

    /// <summary>Gets the lowest and highest number that is neither NaN nor infinite.</summary>
    /// <typeparam name="T">The type of the numbers.</typeparam>
    /// <param name="values">The numbers.</param>
    /// <returns>The lowest and highest.</returns>
    internal static SignalRangeY OfReal<T>(ReadOnlySpan<T> values)
    {
        var range = Of(values);
        if (NumericConversion.IsReal(range.Min) && NumericConversion.IsReal(range.Max))
        {
            return range;
        }

        var low = double.PositiveInfinity;
        var high = double.NegativeInfinity;
        foreach (var item in values)
        {
            var held = item;
            var value = NumericConversion.GenericToDouble(ref held);
            if (!NumericConversion.IsReal(value))
            {
                continue;
            }

            low = Math.Min(low, value);
            high = Math.Max(high, value);
        }

        return new(low, high);
    }

    /// <summary>Gets the lowest and highest number of part of a list that is neither NaN nor infinite.</summary>
    /// <typeparam name="T">The type of the numbers.</typeparam>
    /// <param name="values">The list.</param>
    /// <param name="first">The place of the first number.</param>
    /// <param name="count">The number of numbers.</param>
    /// <returns>The lowest and highest.</returns>
    internal static SignalRangeY OfReal<T>(IReadOnlyList<T> values, int first, int count)
    {
        if (count > 0 && ListSpans.TryGetSpan(values, out var span))
        {
            return OfReal(span.Slice(first, count));
        }

        var low = double.PositiveInfinity;
        var high = double.NegativeInfinity;
        for (var index = first; index < first + count; index++)
        {
            var value = NumericConversion.GenericToDouble(values, index);
            if (!NumericConversion.IsReal(value))
            {
                continue;
            }

            low = Math.Min(low, value);
            high = Math.Max(high, value);
        }

        return new(low, high);
    }

    /// <summary>Checks that no number is lower than the one before it. NaN is lower than every other number.</summary>
    /// <param name="values">The numbers.</param>
    /// <returns>Whether they are in order. No numbers are not.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool AreAscending(ReadOnlySpan<double> values) => !values.IsEmpty && NumberLanes.AreAscending(values);

    /// <summary>Checks that no number is lower than the one before it by looking at each. NaN is lower than every other number.</summary>
    /// <param name="values">The numbers.</param>
    /// <returns>Whether they are in order.</returns>
    internal static bool IsEachAscending(ReadOnlySpan<double> values)
    {
        for (var index = 1; index < values.Length; index++)
        {
            if (values[index].CompareTo(values[index - 1]) < 0)
            {
                return false;
            }
        }

        return true;
    }
}
