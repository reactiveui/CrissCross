// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CrissCross.Plot.DataSources;
#if !NETFRAMEWORK
using System.Numerics;
using System.Runtime.InteropServices;
#endif

namespace CrissCross.Plot.Compat;

/// <summary>Looks at many numbers at once. The .NET Framework looks at each one, because its vectors lose NaN.</summary>
internal static class NumberLanes
{
#if !NETFRAMEWORK
    /// <summary>The numbers of a coordinate: X, then Y.</summary>
    private const int NumbersPerCoordinate = 2;
#endif

    /// <summary>Finds the lowest and highest of some numbers.</summary>
    /// <typeparam name="T">The type of the numbers.</typeparam>
    /// <param name="values">The numbers.</param>
    /// <returns>The lowest and highest. Both are NaN when a number is.</returns>
    internal static SignalRangeY Measure<T>(ReadOnlySpan<T> values)
    {
#if !NETFRAMEWORK
        if (Vector.IsHardwareAccelerated && Vector<T>.IsSupported && values.Length >= Vector<T>.Count)
        {
            FindEnds(values, out var lowest, out var highest);
            var low = double.PositiveInfinity;
            var high = double.NegativeInfinity;
            for (var lane = 0; lane < Vector<T>.Count; lane++)
            {
                var one = lowest[lane];
                var other = highest[lane];
                low = Math.Min(low, NumericConversion.GenericToDouble(ref one));
                high = Math.Max(high, NumericConversion.GenericToDouble(ref other));
            }

            return new(low, high);
        }
#endif

        return NumberRanges.MeasureEach(values);
    }

    /// <summary>Finds the lowest and highest X and Y of some points.</summary>
    /// <param name="points">The points.</param>
    /// <param name="xs">Receives the lowest and highest X. Both are NaN when an X is.</param>
    /// <param name="ys">Receives the lowest and highest Y. Both are NaN when a Y is.</param>
    internal static void Measure(ReadOnlySpan<Coordinates> points, out SignalRangeY xs, out SignalRangeY ys)
    {
#if !NETFRAMEWORK
        var numbers = MemoryMarshal.Cast<Coordinates, double>(points);
        if (Vector.IsHardwareAccelerated && numbers.Length >= Vector<double>.Count)
        {
            // A vector holds whole points, so every other lane is an X.
            FindEnds(numbers, out var lowest, out var highest);
            xs = new(double.PositiveInfinity, double.NegativeInfinity);
            ys = xs;
            for (var lane = 0; lane < Vector<double>.Count; lane += NumbersPerCoordinate)
            {
                xs = new(Math.Min(xs.Min, lowest[lane]), Math.Max(xs.Max, highest[lane]));
                ys = new(Math.Min(ys.Min, lowest[lane + 1]), Math.Max(ys.Max, highest[lane + 1]));
            }

            return;
        }
#endif

        NumberRanges.MeasureEach(points, out xs, out ys);
    }

    /// <summary>Checks that no number is lower than the one before it. NaN is lower than every other number.</summary>
    /// <param name="values">The numbers.</param>
    /// <returns>Whether they are in order.</returns>
    internal static bool AreAscending(ReadOnlySpan<double> values)
    {
        var place = 0;
#if !NETFRAMEWORK
        while (Vector.IsHardwareAccelerated && values.Length - place > Vector<double>.Count)
        {
            Vector<double> before = new(values[place..]);
            Vector<double> after = new(values[(place + 1)..]);
            if (!Vector.LessThanOrEqualAll(before, after))
            {
                break;
            }

            place += Vector<double>.Count;
        }
#endif

        // This settles what vectors refuse, because NaN is never in order to them.
        return NumberRanges.IsEachAscending(values[place..]);
    }

#if !NETFRAMEWORK
    /// <summary>Finds the lowest and highest number of each lane.</summary>
    /// <typeparam name="T">The type of the numbers.</typeparam>
    /// <param name="values">The numbers, at least as many as fit in a vector.</param>
    /// <param name="lowest">Receives the lowest.</param>
    /// <param name="highest">Receives the highest.</param>
    private static void FindEnds<T>(ReadOnlySpan<T> values, out Vector<T> lowest, out Vector<T> highest)
    {
        // The last vector can cover numbers that were looked at before, which changes neither end.
        lowest = new(values[^Vector<T>.Count..]);
        highest = lowest;
        for (var rest = values; rest.Length >= Vector<T>.Count; rest = rest[Vector<T>.Count..])
        {
            Vector<T> next = new(rest);
            lowest = Vector.Min(lowest, next);
            highest = Vector.Max(highest, next);
        }
    }
#endif
}
