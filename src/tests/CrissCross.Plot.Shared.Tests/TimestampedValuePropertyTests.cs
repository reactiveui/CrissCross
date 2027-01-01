// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Property tests for <see cref="TimestampedValue"/>.</summary>
public sealed class TimestampedValuePropertyTests
{
    /// <summary>The furthest a clock is set from UTC, in hours.</summary>
    private const int FurthestOffsetHours = 14;

    /// <summary>Any day far enough from both ends of the calendar that an offset cannot move it past them.</summary>
    private static readonly Gen<DateOnly> Days =
        Gen.Int[DateOnly.MinValue.DayNumber + 1, DateOnly.MaxValue.DayNumber - 1].Select(DateOnly.FromDayNumber);

    /// <summary>Any time of day.</summary>
    private static readonly Gen<TimeOnly> Times = Gen.Long[0, TimeSpan.TicksPerDay - 1].Select(static ticks => new TimeOnly(ticks));

    /// <summary>Checks a value made from any day and time gives both back, and a value made from a day alone is at its first moment.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DateAndTimeOfDay_GiveBackTheDayAndTimeTheValueWasMadeFrom()
    {
        static void Check() => Gen.Select(Days, Times, Gen.Double, static (day, time, measured) => new Reading(day, time, 0, measured)).Sample(static input =>
        {
            TimestampedValue whole = new(input.Day, input.Measured);
            TimestampedValue timed = new(input.Day, input.Time, input.Measured);
            return whole.Date == input.Day && whole.TimeOfDay == TimeOnly.MinValue && whole.Timestamp.Offset == TimeSpan.Zero
                && timed.Date == input.Day && timed.TimeOfDay == input.Time && timed.Timestamp.Offset == TimeSpan.Zero
                && BitConverter.DoubleToInt64Bits(timed.Value) == BitConverter.DoubleToInt64Bits(input.Measured);
        });

        await Assert.That(Check).ThrowsNothing();
    }

    /// <summary>Checks the day and time of a value are the ones on its own clock, whatever offset that clock has.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DateAndTimeOfDay_AreReadFromTheClockOfTheTimestamp()
    {
        var readings = Gen.Select(
            Days,
            Times,
            Gen.Int[-FurthestOffsetHours, FurthestOffsetHours],
            static (day, time, hours) => new Reading(day, time, hours, 0));

        static void Check(Gen<Reading> inputs) => inputs.Sample(static input =>
        {
            DateTimeOffset moment = new(input.Day.ToDateTime(input.Time), TimeSpan.FromHours(input.Hours));
            TimestampedValue value = new(moment, input.Measured);
            return value.Date == input.Day && value.TimeOfDay == input.Time && value.Timestamp == moment;
        });

        await Assert.That(() => Check(readings)).ThrowsNothing();
    }

    /// <summary>One drawn reading.</summary>
    /// <param name="Day">The day.</param>
    /// <param name="Time">The time of day.</param>
    /// <param name="Hours">The offset of the clock from UTC, in hours.</param>
    /// <param name="Measured">The value.</param>
    private readonly record struct Reading(DateOnly Day, TimeOnly Time, int Hours, double Measured);
}
