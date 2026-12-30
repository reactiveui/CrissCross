// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="PickerDayAndTime"/>.</summary>
public sealed class PickerDayAndTimeTests
{
    /// <summary>The year of the sample day.</summary>
    private const int Year = 2026;

    /// <summary>The month of the sample day.</summary>
    private const int Month = 3;

    /// <summary>The day of the sample day.</summary>
    private const int Day = 14;

    /// <summary>The hour of the sample time of day.</summary>
    private const int Hour = 9;

    /// <summary>The hour of the later sample time of day.</summary>
    private const int LaterHour = 18;

    /// <summary>The minute of the sample time of day.</summary>
    private const int Minute = 30;

    /// <summary>The hours that the sample time zone is ahead of Coordinated Universal Time.</summary>
    private const int ZoneHours = 5;

    /// <summary>The offset of the sample time zone.</summary>
    private static readonly TimeSpan Offset = TimeSpan.FromHours(ZoneHours);

    /// <summary>A time zone that is five hours ahead all year.</summary>
    private static readonly TimeZoneInfo Zone = TimeZoneInfo.CreateCustomTimeZone("ahead", Offset, "ahead", "ahead");

    /// <summary>Checks the day and the time of day are the clock time of the moment shown, and are missing with no selection.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DayOfAndTimeOf_ReadTheClockTime()
    {
        DateTimeOffset shown = new(Year, Month, Day, Hour, Minute, 0, Offset);

        await Assert.That(PickerDayAndTime.DayOf(shown)).IsEqualTo(new DateOnly(Year, Month, Day));
        await Assert.That(PickerDayAndTime.TimeOf(shown)).IsEqualTo(new TimeOnly(Hour, Minute));
        await Assert.That(PickerDayAndTime.DayOf(null)).IsNull();
        await Assert.That(PickerDayAndTime.TimeOf(null)).IsNull();
    }

    /// <summary>Checks a new day keeps the time of day, starts at midnight with no selection, and no day clears the selection.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WithDay_KeepsTheTimeOfDay()
    {
        DateTimeOffset shown = new(Year, Month, Day, Hour, Minute, 0, Offset);
        DateOnly next = new(Year, Month, Day + 1);
        DateTimeOffset movedDay = new(Year, Month, Day + 1, Hour, Minute, 0, Offset);
        DateTimeOffset newDay = new(Year, Month, Day + 1, 0, 0, 0, Offset);

        await Assert.That(PickerDayAndTime.WithDay(shown, next, Zone)).IsEqualTo(movedDay);
        await Assert.That(PickerDayAndTime.WithDay(null, next, Zone)).IsEqualTo(newDay);
        await Assert.That(PickerDayAndTime.WithDay(shown, null, Zone)).IsNull();
    }

    /// <summary>Checks a new last day keeps the time of day, covers the whole day with no end, and no day clears the end.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WithLastDay_KeepsTheTimeOfDayOrCoversTheDay()
    {
        DateTimeOffset shown = new(Year, Month, Day, Hour, Minute, 0, Offset);
        DateOnly next = new(Year, Month, Day + 1);
        DateTimeOffset movedDay = new(Year, Month, Day + 1, Hour, Minute, 0, Offset);
        DateTimeOffset wholeDay = new(next.ToDateTime(TimeOnly.MaxValue), Offset);

        await Assert.That(PickerDayAndTime.WithLastDay(shown, next, Zone)).IsEqualTo(movedDay);
        await Assert.That(PickerDayAndTime.WithLastDay(null, next, Zone)).IsEqualTo(wholeDay);
        await Assert.That(PickerDayAndTime.WithLastDay(shown, null, Zone)).IsNull();
    }

    /// <summary>Checks a new time of day keeps the day, uses today with no selection, and no time means midnight.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WithTime_KeepsTheDay()
    {
        DateTimeOffset shown = new(Year, Month, Day, Hour, Minute, 0, Offset);
        DateOnly today = new(Year, Month, 1);
        TimeOnly evening = new(LaterHour, 0);
        DateTimeOffset movedTime = new(Year, Month, Day, LaterHour, 0, 0, Offset);
        DateTimeOffset onToday = new(Year, Month, 1, LaterHour, 0, 0, Offset);
        DateTimeOffset atMidnight = new(Year, Month, Day, 0, 0, 0, Offset);

        await Assert.That(PickerDayAndTime.WithTime(shown, evening, today, Zone)).IsEqualTo(movedTime);
        await Assert.That(PickerDayAndTime.WithTime(null, evening, today, Zone)).IsEqualTo(onToday);
        await Assert.That(PickerDayAndTime.WithTime(shown, null, today, Zone)).IsEqualTo(atMidnight);
        await Assert.That(PickerDayAndTime.WithTime(null, null, today, Zone)).IsNull();
    }
}
