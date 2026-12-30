// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !NETFRAMEWORK
using System;

namespace CrissCross.ControlRules;

/// <summary>
/// The day and the time of day of a picker's selection. A picker stores one moment in time; these rules let it also be
/// read and set as a day and as a time of day. The moment is read as the picker shows it, so each UI framework gives
/// the moment on the clock that it draws.
/// </summary>
internal static class PickerDayAndTime
{
    /// <summary>Gets the day of a selection, by its clock time.</summary>
    /// <param name="shown">The selected moment as the picker shows it, or null when nothing is selected.</param>
    /// <returns>The day, or null when nothing is selected.</returns>
    internal static DateOnly? DayOf(DateTimeOffset? shown) => shown is { } moment ? DateOnly.FromDateTime(moment.DateTime) : null;

    /// <summary>Gets the time of day of a selection, by its clock time.</summary>
    /// <param name="shown">The selected moment as the picker shows it, or null when nothing is selected.</param>
    /// <returns>The time of day, or null when nothing is selected.</returns>
    internal static TimeOnly? TimeOf(DateTimeOffset? shown) => shown is { } moment ? TimeOnly.FromDateTime(moment.DateTime) : null;

    /// <summary>Moves a selection to another day and keeps its time of day.</summary>
    /// <param name="shown">The selected moment as the picker shows it, or null when nothing is selected, which starts the day at midnight.</param>
    /// <param name="day">The day to select, or null to select nothing.</param>
    /// <param name="zone">The time zone whose clock the day is on.</param>
    /// <returns>The new selection.</returns>
    internal static DateTimeOffset? WithDay(DateTimeOffset? shown, DateOnly? day, TimeZoneInfo zone) =>
        day is { } chosen ? LocalDateTimes.WithOffset(chosen.ToDateTime(TimeOf(shown) ?? TimeOnly.MinValue), zone) : null;

    /// <summary>Moves the end of a range to another day and keeps its time of day.</summary>
    /// <param name="shown">The end of the range as the picker shows it, or null when the range has no end, which covers the day to its last moment.</param>
    /// <param name="day">The last day of the range, or null for a range with no end.</param>
    /// <param name="zone">The time zone whose clock the day is on.</param>
    /// <returns>The new end of the range.</returns>
    internal static DateTimeOffset? WithLastDay(DateTimeOffset? shown, DateOnly? day, TimeZoneInfo zone) =>
        day is { } chosen ? LocalDateTimes.WithOffset(chosen.ToDateTime(TimeOf(shown) ?? TimeOnly.MaxValue), zone) : null;

    /// <summary>Moves a selection to another time of day and keeps its day.</summary>
    /// <param name="shown">The selected moment as the picker shows it, or null when nothing is selected.</param>
    /// <param name="time">The time of day to select, or null for midnight.</param>
    /// <param name="today">The day that a time is put on when nothing is selected.</param>
    /// <param name="zone">The time zone whose clock the time is on.</param>
    /// <returns>The new selection. Nothing stays selected when there is neither a selection nor a time.</returns>
    internal static DateTimeOffset? WithTime(DateTimeOffset? shown, TimeOnly? time, DateOnly today, TimeZoneInfo zone) =>
        shown is null && time is null
            ? null
            : LocalDateTimes.WithOffset((DayOf(shown) ?? today).ToDateTime(time ?? TimeOnly.MinValue), zone);
}
#endif
