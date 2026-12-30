// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Tests;

/// <summary>Property tests for <see cref="DateOnlyExtensions"/>.</summary>
public sealed class DateOnlyExtensionsPropertyTests
{
    /// <summary>The most dates of a sample.</summary>
    private const int MostDates = 20;

    /// <summary>Any date.</summary>
    private static readonly Gen<DateOnly> AnyDate = Gen.Int[DateOnly.MinValue.DayNumber, DateOnly.MaxValue.DayNumber].Select(DateOnly.FromDayNumber);

    /// <summary>Any time of day.</summary>
    private static readonly Gen<TimeOnly> AnyTime = Gen.Long[0, TimeSpan.TicksPerDay - 1].Select(static ticks => new TimeOnly(ticks));

    /// <summary>Checks any dates come back as they went in, each at midnight with no offset.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dates_ComeBackAsTheyWentIn()
    {
        var checks = PropertyCheck.Holds(AnyDate.Array[0, MostDates], static days =>
        {
            var moments = days.ToDateTimeOffsets();
            return moments.ToDateOnlys().AsSpan().SequenceEqual(days)
                && Array.TrueForAll(moments, static moment => moment.Offset == TimeSpan.Zero && moment.TimeOfDay == TimeSpan.Zero)
                && Array.TrueForAll(moments.ToTimeOnlys(), static time => time == TimeOnly.MinValue);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks any date and time of day make a moment that gives both back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ADateAndATime_MakeAMomentThatGivesBothBack()
    {
        var checks = PropertyCheck.Holds(Gen.Select(AnyDate, AnyTime, static (day, time) => new Moment(day, time)), static input =>
        {
            DateTimeOffset[] moment = [input.Day.ToDateTimeOffset(input.Time)];
            return moment.ToDateOnlys()[0] == input.Day
                && moment.ToTimeOnlys()[0] == input.Time
                && input.Day.ToDateTimeOffset() == input.Day.ToDateTimeOffset(TimeOnly.MinValue);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A date and a time of day on it.</summary>
    /// <param name="Day">The date.</param>
    /// <param name="Time">The time of day.</param>
    private readonly record struct Moment(DateOnly Day, TimeOnly Time);
}
