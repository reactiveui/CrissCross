// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="PickerDayAndTime"/>.</summary>
public sealed class PickerDayAndTimePropertyTests
{
    /// <summary>The furthest a time zone is from Coordinated Universal Time, in hours.</summary>
    private const int FurthestHours = 12;

    /// <summary>The first year tried, which leaves room for any offset.</summary>
    private const int FirstYear = 2;

    /// <summary>The last year tried, which leaves room for any offset.</summary>
    private const int LastYear = 9_998;

    /// <summary>Makes a day, a time of day and the offset of a time zone.</summary>
    private static readonly Gen<Chosen> Choices = Gen.Select(
        Gen.Int[new DateOnly(FirstYear, 1, 1).DayNumber, new DateOnly(LastYear, 1, 1).DayNumber],
        Gen.Long[0, TimeSpan.TicksPerDay - 1],
        Gen.Int[-FurthestHours, FurthestHours],
        static (day, ticks, hours) => new Chosen(DateOnly.FromDayNumber(day), new(ticks), hours));

    /// <summary>Checks a day and a time of day that are set are the ones read back, in any time zone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DayAndTime_ComeBackAsTheyWereSet() =>
        await Assert.That(static () => Choices.Sample(
            static chosen =>
            {
                var zone = TimeZoneInfo.CreateCustomTimeZone("zone", TimeSpan.FromHours(chosen.Hours), "zone", "zone");
                var onTheDay = PickerDayAndTime.WithDay(null, chosen.Day, zone);
                var atTheTime = PickerDayAndTime.WithTime(onTheDay, chosen.Time, chosen.Day, zone);

                return PickerDayAndTime.DayOf(atTheTime) == chosen.Day
                    && PickerDayAndTime.TimeOf(atTheTime) == chosen.Time
                    && PickerDayAndTime.TimeOf(PickerDayAndTime.WithDay(atTheTime, chosen.Day.AddDays(1), zone)) == chosen.Time;
            })).ThrowsNothing();

    /// <summary>Checks the last day of a range is the day read back, covered to its last moment, and keeps a time of day it already has.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LastDay_ComesBackAndIsCoveredToItsEnd() =>
        await Assert.That(static () => Choices.Sample(
            static chosen =>
            {
                var zone = TimeZoneInfo.CreateCustomTimeZone("zone", TimeSpan.FromHours(chosen.Hours), "zone", "zone");
                var wholeDay = PickerDayAndTime.WithLastDay(null, chosen.Day, zone);
                var atTheTime = PickerDayAndTime.WithTime(wholeDay, chosen.Time, chosen.Day, zone);
                var moved = PickerDayAndTime.WithLastDay(atTheTime, chosen.Day.AddDays(1), zone);

                return PickerDayAndTime.DayOf(wholeDay) == chosen.Day
                    && PickerDayAndTime.TimeOf(wholeDay) == TimeOnly.MaxValue
                    && PickerDayAndTime.DayOf(moved) == chosen.Day.AddDays(1)
                    && PickerDayAndTime.TimeOf(moved) == chosen.Time;
            })).ThrowsNothing();

    /// <summary>A day, a time of day and the hours of a time zone.</summary>
    /// <param name="Day">The day.</param>
    /// <param name="Time">The time of day.</param>
    /// <param name="Hours">The hours that the time zone is ahead of Coordinated Universal Time.</param>
    private readonly record struct Chosen(DateOnly Day, TimeOnly Time, int Hours);
}
