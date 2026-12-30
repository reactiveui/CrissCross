// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CrissCross.Plot.TickGenerators;
using CrissCross.Plot.TickGenerators.TimeUnits;
using CsCheck;
using static CrissCross.Plot.Core.Tests.TickGeneratorCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Day</c>.</summary>
public sealed partial class DayPropertyTests
{
    /// <summary>Checks daily ticks start where they are told, and hourly ticks fill the gaps without covering a day.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DateInterval_GivesDaysAndHours() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, TickGeneratorCases.MaximumSteps], Gen.Int[1, TickGeneratorCases.MaximumSteps], Drawn.Of).Sample(static input =>
        {
            var (startHour, hours) = input;
            const int HoursPerDay = 24;
            const int MinorHours = 6;
            var start = TickGeneratorCases.FirstDay.AddHours(startHour);
            DateTimeFixedInterval generator = new(new Day(), 1, new Hour(), MinorHours, new Day().Snap) { LabelFormatter = static date => date.ToString("dd", CultureInfo.InvariantCulture) };
            var ticks = TickGeneratorCases.Regenerate(generator, new(start.ToOADate(), start.AddHours(hours).ToOADate()));
            var expected = 0;
            for (var hour = startHour; hour <= startHour + hours; hour++)
            {
                if (hour % MinorHours != 0)
                {
                    continue;
                }

                expected++;
                var date = TickGeneratorCases.FirstDay.AddHours(hour);
                var isDay = hour % HoursPerDay == 0;
                var match = Array.Find(ticks, tick => Math.Abs(tick.Position - date.ToOADate()) < TickGeneratorCases.Tolerance);
                if (match.IsMajor != isDay || (isDay && match.Label != date.ToString("dd", CultureInfo.InvariantCulture)))
                {
                    return false;
                }
            }

            return ticks.Length == expected;
        })).ThrowsNothing();

    /// <summary>Checks a price axis marks each new day with its number, or with the month when that is new too.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PriceDays_AreMarkedWhenTheyChange() =>
        await Assert.That(static () => Gen.Select(Gen.OneOf(0, 1, DaysInNovember), Gen.Int[0, 2].Array[0, LaterGaps], Drawn.Of).Sample(static input =>
        {
            var (firstGap, gaps) = input;
            var dates = MakeDates([firstGap, .. gaps]);
            var ticks = RegeneratePrices(new(dates), new(0, dates.Length - 1));
            return HasTickPerChange(ticks, dates, static date => date, static (date, isNewMonth) => isNewMonth ? DateLabels.Format(new(date, TimeSpan.Zero), "MMM") : date.Day.ToString());
        })).ThrowsNothing();
}
