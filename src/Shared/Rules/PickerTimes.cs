// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.CompilerServices;

namespace CrissCross.ControlRules;

/// <summary>Holds the rules of the date and time pickers that choose from a list of hours and minutes.</summary>
internal static class PickerTimes
{
    /// <summary>Joins a day and a time, moving a time of today that has passed to the next full hour.</summary>
    /// <param name="day">The day.</param>
    /// <param name="time">The time.</param>
    /// <param name="now">The local time now.</param>
    /// <returns>The date and time.</returns>
    internal static DateTime NotInThePast(DateTime day, TimeSpan time, DateTime now)
    {
        // Ticks, because .NET Framework has no date-only or time-only type.
        DateTime start = new(day.Year, day.Month, day.Day, 0, 0, 0, day.Kind);
        var passed = start.Ticks / TimeSpan.TicksPerDay == now.Ticks / TimeSpan.TicksPerDay && time.Ticks < now.Ticks % TimeSpan.TicksPerDay;
        return passed ? start.AddHours(now.Hour + 1) : start + time;
    }

    /// <summary>Limits a date to a range.</summary>
    /// <param name="date">The date.</param>
    /// <param name="start">The first date of the range. It wins over an earlier end.</param>
    /// <param name="end">The last date of the range.</param>
    /// <returns>The date in the range.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static DateTimeOffset Limit(DateTimeOffset date, DateTimeOffset start, DateTimeOffset end)
    {
        if (date < start || end < start)
        {
            return start;
        }

        return date > end ? end : date;
    }
}
