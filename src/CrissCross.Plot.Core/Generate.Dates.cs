// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !NETFRAMEWORK
using System.Runtime.CompilerServices;

namespace CrissCross.Plot;

/// <content>The sample data made of days with no time, and of times with no day. Those types exist only on modern .NET.</content>
public static partial class Generate
{
    /// <summary>Returns consecutive days beginning at the supplied day.</summary>
    /// <param name="count">Number of days to generate.</param>
    /// <param name="start">The first day.</param>
    /// <returns>The generated days.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The days run past the last day of the calendar.</exception>
    public static DateOnly[] ConsecutiveDays(int count, DateOnly start)
    {
        var dates = new DateOnly[count];
        for (var i = 0; i < dates.Length; i++)
        {
            dates[i] = start.AddDays(i);
        }

        return dates;
    }

    /// <summary>Returns consecutive weekdays beginning at or after the supplied day.</summary>
    /// <param name="count">Number of days to generate.</param>
    /// <param name="start">The day to start at. A Saturday or Sunday moves on to the Monday.</param>
    /// <returns>The generated days.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The days run past the last day of the calendar.</exception>
    public static DateOnly[] ConsecutiveWeekdays(int count, DateOnly start)
    {
        var dates = new DateOnly[count];
        FillWeekdays(dates, start, static date => date.DayOfWeek, static date => date.AddDays(1));
        return dates;
    }

    /// <summary>Returns evenly spaced times of day beginning at the supplied time. A time that passes midnight starts the day again.</summary>
    /// <param name="count">Number of times to generate.</param>
    /// <param name="start">The first time of day.</param>
    /// <param name="step">The interval between consecutive times.</param>
    /// <returns>The generated times of day.</returns>
    public static TimeOnly[] ConsecutiveTimes(int count, TimeOnly start, TimeSpan step)
    {
        var times = new TimeOnly[count];
        for (var i = 0; i < times.Length; i++)
        {
            times[i] = start;
            start = start.Add(step);
        }

        return times;
    }

    /// <summary>Returns times of day one hour apart, beginning at the supplied time.</summary>
    /// <param name="count">Number of times to generate.</param>
    /// <param name="start">The first time of day.</param>
    /// <returns>The generated times of day.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TimeOnly[] ConsecutiveHours(int count, TimeOnly start) => ConsecutiveTimes(count, start, TimeSpan.FromHours(1));

    /// <summary>Returns times of day one minute apart, beginning at the supplied time.</summary>
    /// <param name="count">Number of times to generate.</param>
    /// <param name="start">The first time of day.</param>
    /// <returns>The generated times of day.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TimeOnly[] ConsecutiveMinutes(int count, TimeOnly start) => ConsecutiveTimes(count, start, TimeSpan.FromMinutes(1));

    /// <summary>Returns times of day one second apart, beginning at the supplied time.</summary>
    /// <param name="count">Number of times to generate.</param>
    /// <param name="start">The first time of day.</param>
    /// <returns>The generated times of day.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TimeOnly[] ConsecutiveSeconds(int count, TimeOnly start) => ConsecutiveTimes(count, start, TimeSpan.FromSeconds(1));

    /// <summary>Generates a random open-high-low-close value for one day.</summary>
    /// <param name="date">The day the value starts on.</param>
    /// <returns>The generated value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static OHLC RandomOHLC(DateOnly date) => RandomOHLC().WithDate(date);

    /// <summary>Generates random open-high-low-close values, one for each weekday from a first day.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="startDate">The day to start at. A Saturday or Sunday moves on to the Monday.</param>
    /// <returns>The generated values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static List<OHLC> RandomOHLCs(int count, DateOnly startDate) => RandomOHLCs(count, startDate.ToDateTimeOffset());
}
#endif
