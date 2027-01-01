// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !NETFRAMEWORK
using System.Numerics;
using System.Runtime.CompilerServices;

namespace CrissCross.Plot;

/// <content>Full optimization, and arithmetic through the operators of a number type.</content>
public static partial class NumericConversion
{
    /// <summary>The method implementation options used by numeric conversion methods.</summary>
    internal const MethodImplOptions ImplOptions = MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining;

    /// <summary>
    /// Adds two values with the operator of <typeparamref name="T"/>. Nothing is compiled at run time, so a number type
    /// of your own works in a trimmed or ahead of time compiled app.
    /// </summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="a">The first value.</param>
    /// <param name="b">The second value.</param>
    /// <returns>The sum. Built-in whole numbers wrap around on overflow.</returns>
    [MethodImpl(ImplOptions)]
    public static T AddValues<T>(T a, T b)
        where T : IAdditionOperators<T, T, T> => a + b;

    /// <summary>Multiplies two values with the operator of <typeparamref name="T"/>, with nothing compiled at run time.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="a">The first value.</param>
    /// <param name="b">The second value.</param>
    /// <returns>The product. Built-in whole numbers wrap around on overflow.</returns>
    [MethodImpl(ImplOptions)]
    public static T MultiplyValues<T>(T a, T b)
        where T : IMultiplyOperators<T, T, T> => a * b;

    /// <summary>Subtracts with the operator of <typeparamref name="T"/>, with nothing compiled at run time.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="a">The value to subtract from.</param>
    /// <param name="b">The value to subtract.</param>
    /// <returns>The difference. Built-in whole numbers wrap around on overflow.</returns>
    [MethodImpl(ImplOptions)]
    public static T SubtractValues<T>(T a, T b)
        where T : ISubtractionOperators<T, T, T> => a - b;

    /// <summary>Compares two values with the operator of <typeparamref name="T"/>, with nothing compiled at run time.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="a">The first value.</param>
    /// <param name="b">The second value.</param>
    /// <returns><see langword="true"/> when <paramref name="a"/> is less than or equal to <paramref name="b"/>.</returns>
    [MethodImpl(ImplOptions)]
    public static bool IsLessThanOrEqual<T>(T a, T b)
        where T : IComparisonOperators<T, T, bool> => a <= b;

    /// <summary>Converts a date into a number that can be plotted on a date axis: the number of its first moment.</summary>
    /// <param name="value">The date.</param>
    /// <returns>The OLE Automation date, which counts days from 30 December 1899. Dates before year 100 are returned as 1 January of year 100.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double ToNumber(DateOnly value) => NumberOfClockTime(value.ToDateTime(TimeOnly.MinValue));

    /// <summary>Converts a time of day into a number that can be plotted: the part of a day that has passed.</summary>
    /// <param name="value">The time of day.</param>
    /// <returns>
    /// A number from zero up to, but not including, one. Added to the number of a date from 30 December 1899 on,
    /// it gives that time on that date.
    /// </returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double ToNumber(TimeOnly value) => (double)value.Ticks / TimeSpan.TicksPerDay;

    /// <summary>Converts a number from a date axis into the date it falls on.</summary>
    /// <param name="value">The OLE Automation date.</param>
    /// <returns>The date. A number outside the range of dates gives the first day of year 100 or of year 9999.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static DateOnly ToDateOnly(double value) => DateOnly.FromDateTime(ToDateTime(value).DateTime);

    /// <summary>Converts a number from a date axis into the time of day it falls on.</summary>
    /// <param name="value">The OLE Automation date. Only the part of a day counts.</param>
    /// <returns>The time of day. A number that is not finite gives midnight.</returns>
    public static TimeOnly ToTimeOnly(double value)
    {
        if (!double.IsFinite(value))
        {
            return TimeOnly.MinValue;
        }

        // The whole days are the date. What is left is rounded to a tick and kept inside the day. An OLE Automation
        // date before day zero is negative, and its time of day is still the size of the part after the point.
        var ticks = (long)Math.Round(Math.Abs(value - Math.Truncate(value)) * TimeSpan.TicksPerDay);
        return new(Math.Min(TimeSpan.TicksPerDay - 1, ticks));
    }
}
#endif
