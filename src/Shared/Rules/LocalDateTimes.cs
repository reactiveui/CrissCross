// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules;

/// <summary>Turns the date and time that a control holds into one with an offset.</summary>
internal static class LocalDateTimes
{
    /// <summary>Gives a date and time the offset of a time zone. A UTC value keeps a zero offset.</summary>
    /// <param name="date">The date and time.</param>
    /// <param name="zone">The zone a value that is not UTC belongs to.</param>
    /// <returns>The value with its offset, or with a zero offset when the offset would put it outside the range of dates.</returns>
    internal static DateTimeOffset WithOffset(DateTime date, TimeZoneInfo zone)
    {
        var offset = date.Kind == DateTimeKind.Utc ? TimeSpan.Zero : zone.GetUtcOffset(date);
        var utcTicks = date.Ticks - offset.Ticks;

        return utcTicks < DateTime.MinValue.Ticks || utcTicks > DateTime.MaxValue.Ticks
            ? new(date.Ticks, TimeSpan.Zero)
            : new(date.Ticks, offset);
    }
}
