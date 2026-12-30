// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using DataStreamerXY = CrissCross.Plot.Plottables.DataStreamerXY;

namespace CrissCross.Plot.Core.Tests;

/// <content>The points of a streaming plot that are given by day and by time of day.</content>
public sealed partial class DataStreamerXYPropertyTests
{
    /// <summary>The most days added in one run.</summary>
    private const int MostDays = 20;

    /// <summary>The first year that an axis shows as a date.</summary>
    private const int FirstShownYearOfDays = 100;

    /// <summary>The hour of the sample time of day.</summary>
    private const int SixInTheMorning = 6;

    /// <summary>The part of a day that has passed at the sample time of day.</summary>
    private const double QuarterOfADay = 0.25;

    /// <summary>Makes days that an axis can show.</summary>
    private static readonly Gen<DateOnly> ShownDays =
        Gen.Int[new DateOnly(FirstShownYearOfDays, 1, 1).DayNumber, DateOnly.MaxValue.DayNumber].Select(DateOnly.FromDayNumber);

    /// <summary>Checks points given by day span from the start of the earliest day to the start of the latest.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Add_AnyDays_SpanFromTheEarliestToTheLatest()
    {
        var checks = PropertyCheck.Holds(ShownDays.Array[1, MostDays], static days =>
        {
            DataStreamerXY streamer = new(days.Length);
            var earliest = days[0];
            var latest = days[0];
            foreach (var day in days)
            {
                streamer.Add(day, 0);
                earliest = day < earliest ? day : earliest;
                latest = day > latest ? day : latest;
            }

            var limits = streamer.GetAxisLimits();
            return ExactComparison.AreSameValue(limits.Left, NumericConversion.ToNumber(earliest))
                && ExactComparison.AreSameValue(limits.Right, NumericConversion.ToNumber(latest));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a point given by time of day is placed at the part of the day that has passed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Add_ATimeOfDay_IsPlacedAtThePartOfTheDayThatHasPassed()
    {
        DataStreamerXY streamer = new(1);

        streamer.Add(new TimeOnly(SixInTheMorning, 0), 1);
        var limits = streamer.GetAxisLimits();

        await Assert.That(ExactComparison.AreSameValue(limits.Left, QuarterOfADay)).IsTrue();
        await Assert.That(ExactComparison.AreSameValue(limits.Right, QuarterOfADay)).IsTrue();
    }
}
