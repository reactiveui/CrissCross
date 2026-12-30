// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="PickerTimes"/>.</summary>
public sealed class PickerTimesTests
{
    /// <summary>The days from the start of the range to its end.</summary>
    private const int RangeDays = 2;

    /// <summary>The time now.</summary>
    private static readonly DateTime _now = new(2026, 3, 10, 14, 20, 0, DateTimeKind.Unspecified);

    /// <summary>Checks a time of today that has passed moves to the next full hour, and others are kept.</summary>
    /// <param name="daysAhead">The chosen day, counted from today.</param>
    /// <param name="hour">The chosen hour.</param>
    /// <param name="minute">The chosen minute.</param>
    /// <param name="expectedHour">The expected hour.</param>
    /// <param name="expectedMinute">The expected minute.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0, 9, 0, 15, 0)]
    [Arguments(0, 16, 45, 16, 45)]
    [Arguments(1, 9, 0, 9, 0)]
    public async Task NotInThePast_MovesAPassedTimeOfToday(int daysAhead, int hour, int minute, int expectedHour, int expectedMinute)
    {
        var date = new DateTime(_now.Year, _now.Month, _now.Day, 0, 0, 0, _now.Kind).AddDays(daysAhead);

        await Assert.That(PickerTimes.NotInThePast(date, new(hour, minute, 0), _now)).IsEqualTo(date + new TimeSpan(expectedHour, expectedMinute, 0));
    }

    /// <summary>Checks a date is limited to its range, and a range that ends before it starts gives its start.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Limit_KeepsTheDateInTheRange()
    {
        DateTimeOffset start = new(_now, TimeSpan.Zero);
        var end = start.AddDays(RangeDays);

        await Assert.That(PickerTimes.Limit(start.AddDays(-1), start, end)).IsEqualTo(start);
        await Assert.That(PickerTimes.Limit(start.AddDays(1), start, end)).IsEqualTo(start.AddDays(1));
        await Assert.That(PickerTimes.Limit(end.AddDays(1), start, end)).IsEqualTo(end);

        // The ends are given the wrong way round.
        var first = end;
        var last = start;
        await Assert.That(PickerTimes.Limit(start.AddDays(1), first, last)).IsEqualTo(first);
    }
}
