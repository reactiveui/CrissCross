// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <content>The members of <see cref="Generate"/> that make dates and times of day.</content>
public sealed partial class GenerateTests
{
    /// <summary>The year of the sample dates.</summary>
    private const int DatesYear = 2024;

    /// <summary>The month of the sample dates, whose last day is the twenty-ninth.</summary>
    private const int LeapMonth = 2;

    /// <summary>The day the sample dates start on.</summary>
    private const int LastButOneDay = 28;

    /// <summary>The hour the sample times start at.</summary>
    private const int LateHour = 23;

    /// <summary>The number of values to make.</summary>
    private const int Three = 3;

    /// <summary>The month whose first day, in the sample year, is a Saturday.</summary>
    private const int June = 6;

    /// <summary>The days from a Saturday to the Monday after it.</summary>
    private const int DaysToMonday = 2;

    /// <summary>The days from a Monday to the Friday of the same week.</summary>
    private const int FridayAfterMonday = 4;

    /// <summary>Checks dates follow the calendar across the end of a month, and none are made for a count of zero.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ConsecutiveDays_FollowTheCalendar()
    {
        DateOnly start = new(DatesYear, LeapMonth, LastButOneDay);
        DateOnly[] expected = [start, new(DatesYear, LeapMonth, LastButOneDay + 1), new(DatesYear, LeapMonth + 1, 1)];

        await Assert.That(Generate.ConsecutiveDays(Three, start)).IsEquivalentTo(expected);
        await Assert.That(Generate.ConsecutiveDays(0, start)).IsEmpty();
        await Assert.That(static () => Generate.ConsecutiveDays(Three, DateOnly.MaxValue)).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Checks times of day step by the interval and start the day again after midnight.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ConsecutiveTimes_StartTheDayAgainAfterMidnight()
    {
        TimeOnly start = new(LateHour, 0);
        TimeOnly[] expected = [start, TimeOnly.MinValue, new(1, 0)];

        await Assert.That(Generate.ConsecutiveTimes(Three, start, TimeSpan.FromHours(1))).IsEquivalentTo(expected);
        await Assert.That(Generate.ConsecutiveTimes(0, start, TimeSpan.FromHours(1))).IsEmpty();
    }

    /// <summary>Checks weekdays skip the weekend, whichever day of the weekend they are asked to start on.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ConsecutiveWeekdays_SkipTheWeekend()
    {
        // The first of June 2024 is a Saturday.
        DateOnly saturday = new(DatesYear, June, 1);
        var monday = saturday.AddDays(DaysToMonday);
        DateOnly[] expected = [monday, monday.AddDays(1), monday.AddDays(DaysToMonday)];

        var fromSaturday = Generate.ConsecutiveWeekdays(Three, saturday);
        var acrossAWeekend = Generate.ConsecutiveWeekdays(Three, monday.AddDays(FridayAfterMonday));

        await Assert.That(fromSaturday).IsEquivalentTo(expected);
        await Assert.That(acrossAWeekend[1].DayOfWeek).IsEqualTo(DayOfWeek.Monday);
        await Assert.That(Generate.ConsecutiveWeekdays(0, saturday)).IsEmpty();
    }

    /// <summary>Checks the hour, minute and second forms step by their own unit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ConsecutiveHoursMinutesAndSeconds_StepByTheirUnit()
    {
        TimeOnly start = new(1, 0);

        await Assert.That(Generate.ConsecutiveHours(Three, start)).IsEquivalentTo(Generate.ConsecutiveTimes(Three, start, TimeSpan.FromHours(1)));
        await Assert.That(Generate.ConsecutiveMinutes(Three, start)).IsEquivalentTo(Generate.ConsecutiveTimes(Three, start, TimeSpan.FromMinutes(1)));
        await Assert.That(Generate.ConsecutiveSeconds(Three, start)).IsEquivalentTo(Generate.ConsecutiveTimes(Three, start, TimeSpan.FromSeconds(1)));
    }

    /// <summary>Checks one random price bar starts on the day given, and several start on the weekdays from that day.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RandomPriceBars_StartOnTheDaysGiven()
    {
        // The first of June 2024 is a Saturday, so the bars of a market start on the Monday.
        DateOnly saturday = new(DatesYear, June, 1);
        var monday = saturday.AddDays(DaysToMonday);

        var one = Generate.RandomOHLC(saturday);
        var several = Generate.RandomOHLCs(Three, saturday);

        await Assert.That(one.DateTime).IsEqualTo(saturday.ToDateTimeOffset());
        await Assert.That(several.Count).IsEqualTo(Three);
        await Assert.That(several[0].DateTime).IsEqualTo(monday.ToDateTimeOffset());
    }
}
