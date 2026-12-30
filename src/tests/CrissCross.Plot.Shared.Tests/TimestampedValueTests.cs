// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Tests of the days and times of day that a <see cref="TimestampedValue"/> takes and gives back.</summary>
public sealed class TimestampedValueTests
{
    /// <summary>The year of the sample day.</summary>
    private const int Year = 2024;

    /// <summary>The month of the sample day.</summary>
    private const int Month = 6;

    /// <summary>The day of the sample day.</summary>
    private const int Day = 15;

    /// <summary>The hour of the sample time of day.</summary>
    private const int Hour = 13;

    /// <summary>The minute of the sample time of day.</summary>
    private const int Minute = 45;

    /// <summary>The hours of the offset of the sample moment.</summary>
    private const int OffsetHours = 9;

    /// <summary>The value measured.</summary>
    private const double Measured = 2.5;

    /// <summary>Verifies that a value measured on a day is placed at the start of that day, with no offset.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_WithADay_PlacesTheValueAtTheStartOfTheDay()
    {
        DateOnly day = new(Year, Month, Day);

        TimestampedValue value = new(day, Measured);

        await Assert.That(value.Timestamp).IsEqualTo(new(Year, Month, Day, 0, 0, 0, TimeSpan.Zero));
        await Assert.That(BitConverter.DoubleToInt64Bits(value.Value)).IsEqualTo(BitConverter.DoubleToInt64Bits(Measured));
        await Assert.That(value.Date).IsEqualTo(day);
        await Assert.That(value.TimeOfDay).IsEqualTo(TimeOnly.MinValue);
    }

    /// <summary>Verifies that a value measured at a time of day on a day is placed at that moment, with no offset.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_WithADayAndATime_PlacesTheValueAtThatMoment()
    {
        DateOnly day = new(Year, Month, Day);
        TimeOnly time = new(Hour, Minute);

        TimestampedValue value = new(day, time, Measured);

        await Assert.That(value.Timestamp).IsEqualTo(new(Year, Month, Day, Hour, Minute, 0, TimeSpan.Zero));
        await Assert.That(value.Date).IsEqualTo(day);
        await Assert.That(value.TimeOfDay).IsEqualTo(time);
    }

    /// <summary>Verifies that the day and the time of day are read from the clock time, whatever the offset is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DateAndTimeOfDay_IgnoreTheOffset()
    {
        DateTimeOffset moment = new(Year, Month, Day, Hour, Minute, 0, TimeSpan.FromHours(OffsetHours));

        TimestampedValue value = new(moment, Measured);

        await Assert.That(value.Date).IsEqualTo(new(Year, Month, Day));
        await Assert.That(value.TimeOfDay).IsEqualTo(new(Hour, Minute));
    }
}
