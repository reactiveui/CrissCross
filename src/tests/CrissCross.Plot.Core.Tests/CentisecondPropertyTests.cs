// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CrissCross.Plot.TickGenerators;
using CrissCross.Plot.TickGenerators.TimeUnits;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.EdgeCases;
using static CrissCross.Plot.Core.Tests.TimeUnitCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Centisecond</c>.</summary>
public sealed partial class CentisecondPropertyTests
{
    /// <summary>Checks time labels use a 24 hour clock under a culture that does.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures("de-DE", "fr-FR", "ja-JP", "tr-TR", "")]
    public async Task TimeLabels_UseTheLongClockOfTheCulture() =>
        await Assert.That(PropertyCheck.Holds(Gen.Int[HalfDay + 1, LastHour], static hour => LabelsShow(hour, "HH", hour))).IsGreaterThan(0);

    /// <summary>Checks time labels use a 12 hour clock under a culture that does.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures("en-US", "en-AU", "en-IN")]
    public async Task TimeLabels_UseTheShortClockOfTheCulture() =>
        await Assert.That(PropertyCheck.Holds(Gen.Int[HalfDay + 1, LastHour], static hour => LabelsShow(hour, "hh", hour - HalfDay))).IsGreaterThan(0);

    /// <summary>Checks the smallest size of each unit is the shortest step it ever takes, or less.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MinSize_IsTheShortestStepOfTheUnit()
    {
        var checks = PropertyCheck.Holds(
            Gen.DateTime[new DateTime(1900, 1, 1, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2200, 1, 1, 0, 0, 0, DateTimeKind.Unspecified)],
            static start =>
            {
                ITimeUnit[] fixedUnits = [new Millisecond(), new Centisecond(), new Decisecond(), new Second(), new Minute(), new Hour(), new Day()];
                TimeSpan[] lengths =
                [
                    TimeSpan.FromMilliseconds(1), TimeSpan.FromMilliseconds(TimeUnitCases.Ten), TimeSpan.FromMilliseconds(TimeUnitCases.Hundred),
                    TimeSpan.FromSeconds(1), TimeSpan.FromMinutes(1), TimeSpan.FromHours(1), TimeSpan.FromDays(1),
                ];
                for (var i = 0; i < fixedUnits.Length; i++)
                {
                    if (fixedUnits[i].MinSize != lengths[i] || fixedUnits[i].Next(start, 1) - start != lengths[i])
                    {
                        return false;
                    }
                }

                // A month is at least four weeks, and a year at least 365 days.
                Month month = new();
                Year year = new();
                return month.MinSize == TimeSpan.FromDays(ShortestMonth) && month.Next(start, 1) - start >= month.MinSize
                    && year.MinSize == TimeSpan.FromDays(ShortestYear) && year.Next(start, 1) - start >= year.MinSize;
            });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the divisors rise from one and fit the next larger unit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Divisors_RiseFromOne_AndFitTheNextUnit()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, 1_000], static at =>
            Divides(new Millisecond(), TimeUnitCases.Ten, at) && Divides(new Centisecond(), TimeUnitCases.Ten, at) && Divides(new Decisecond(), TimeUnitCases.Ten, at)
            && Divides(new Second(), Sixty, at) && Divides(new Minute(), Sixty, at) && Divides(new Hour(), HoursPerDay, at)
            && Divides(new Month(), MonthsPerYear, at) && TimeUnitCases.Rises(new Day().Divisors, at) && TimeUnitCases.Rises(new Year().Divisors, at));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the units under a second format an hour on the expected clock.</summary>
    /// <param name="hour">An hour of the afternoon.</param>
    /// <param name="clock">The format of the hour.</param>
    /// <param name="shown">The number the clock shows for the hour.</param>
    /// <returns>Whether they do.</returns>
    private static bool LabelsShow(int hour, string clock, int shown)
    {
        DateTime moment = new(2020, 1, 1, hour, 1, 1, DateTimeKind.Unspecified);
        ITimeUnit[] units = [new Centisecond(), new Decisecond(), new Millisecond()];
        var expected = shown.ToString("00", CultureInfo.InvariantCulture);
        var ok = true;
        foreach (var unit in units)
        {
            ok &= unit.GetDateTimeFormatString().Contains(clock, StringComparison.Ordinal)
                && DateLabels.Format(new(moment, TimeSpan.Zero), unit.GetDateTimeFormatString()).Contains(expected, StringComparison.Ordinal);
        }

        Year year = new();
        return ok && year.Next(moment, -moment.Year).Year >= 1 && year.Advance(moment, 0) is null;
    }
}
