// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.TickGenerators;
using CrissCross.Plot.TickGenerators.Financial;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.AxisAndPanelCases;
using static CrissCross.Plot.Core.Tests.DateTickCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Months</c>.</summary>
public sealed class MonthsPropertyTests
{
    /// <summary>Checks a price axis with room for every tick marks days over a short view, months over a longer one and years beyond.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PriceAxis_ChoosesDaysOrMonths()
    {
        var checks = PropertyCheck.Holds(
            Gen.Select(
            DateTickCases.SampleDates,
            Gen.Int[0, 30].Array[2, 90],
            Gen.Int[-DateTickCases.Most, 90],
            Gen.Int[-DateTickCases.Most, 100],
            Gen.Bool,
            Drawn.Of),
            static input =>
        {
            var (start, gaps, low, high, exact) = input;
            var dates = DateTickCases.Dates(Midnight(start), gaps);
            if (exact)
            {
                // A view of exactly the span where the choice changes.
                dates[^1] = dates[0].AddDays(gaps[0] % Either == 0 ? ShortSpan : LongSpan);
                low = 0;
                high = dates.Length - 1;
            }

            FinancialTickGenerator generator = new(dates);
            using var paint = Paint.NewDisposablePaint();
            generator.Regenerate(new(0, dates.Length - 1), Edge.Bottom, new(RoomForEveryTick), paint, new());
            generator.Regenerate(new(low, high), Edge.Bottom, new(RoomForEveryTick), paint, new());
            var from = Math.Max(0, Math.Min(low, high));
            var to = Math.Min(dates.Length - 1, Math.Max(low, high));
            var span = from < to ? (dates[to] - dates[from]).TotalDays : LongSpan;
            List<Tick> expected = [];

            // Dates out of order can put one month name twice in a row, and the second then says its year.
            var shown = string.Empty;
            for (var index = Math.Max(1, from); from < to && index <= to; index++)
            {
                var date = dates[index];
                var before = dates[index - 1];
                var sameMonth = date.Month == before.Month && date.Year == before.Year;
                if (span >= LongSpan)
                {
                    if (date.Year != before.Year)
                    {
                        expected.Add(Tick.Major(index, DateLabels.FormatGregorianPeriod(new(date, TimeSpan.Zero), "yyyy")));
                    }
                }
                else if (!sameMonth)
                {
                    var month = DateLabels.FormatGregorianPeriod(new(date, TimeSpan.Zero), "MMM");
                    expected.Add(Tick.Major(index, month == shown ? $"{month} {DateLabels.FormatGregorianPeriod(new(date, TimeSpan.Zero), "yyyy")}" : month));
                    shown = month;
                }
                else if (span < ShortSpan && date.Day != before.Day)
                {
                    var day = date.Day.ToString();
                    expected.Add(Tick.Major(index, day == shown ? $"{day} {DateLabels.FormatGregorianPeriod(new(date, TimeSpan.Zero), "yyyy")}" : day));
                    shown = day;
                }
            }

            return generator.Ticks.AsSpan().SequenceEqual(expected.ToArray());
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks each financial tick chooser marks the first day of each new month or year, and mid month Mondays.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(OtherCalendars = true)]
    public async Task FinancialTicks_MarkNewPeriods()
    {
        var inputs =
            from start in Gen.Int[1, AxisAndPanelCases.Days * Decade]
            from count in Gen.Int[1, AxisAndPanelCases.Days]
            from first in Gen.Int[0, count - 1]
            from last in Gen.Int[first, count - 1]
            select Drawn.Of(start, count, first, last);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var dates = new DateTime[input.Second];
            for (var i = 0; i < dates.Length; i++)
            {
                dates[i] = DateTime.FromOADate(input.First + i);
            }

            return AxisAndPanelCases.Same(new Months().GetTicks(dates, input.Third, input.Fourth), MonthStarts(dates, input.Third, input.Fourth))
                && AxisAndPanelCases.Same(new MonthsAndMondays().GetTicks(dates, input.Third, input.Fourth), MonthsWithMondays(dates, input.Third, input.Fourth))
                && AxisAndPanelCases.Same(new Years().GetTicks(dates, input.Third, input.Fourth), YearStarts(dates, input.Third, input.Fourth));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
