// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.TickGenerators.Financial;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.DateTickCases;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>MonthsAndMondays</c>.</summary>
public sealed class MonthsAndMondaysPropertyTests
{
    /// <summary>Checks each choice of price ticks against the calendar.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PriceTickChoosers_MarkTheirPeriods()
    {
        var checks = PropertyCheck.Holds(Gen.Select(DateTickCases.SampleDates, Gen.Int[1, 40].Array[2, 80], Gen.Int[0, 80], Gen.Int[0, 80], Drawn.Of), static input =>
        {
            var (start, gaps, one, other) = input;
            var dates = DateTickCases.Dates(start, gaps);
            var low = Math.Min(one, other) % dates.Length;
            var high = Math.Max(low, Math.Max(one, other) % dates.Length);
            var month = dates[0].Month;
            var monthMondays = dates[0].Month;
            var year = dates[0].Year;
            List<FinancialTick> months = [];
            List<FinancialTick> mondays = [];
            List<FinancialTick> years = [];
            for (var index = low; index <= high; index++)
            {
                var date = dates[index];
                if (date.Month != month)
                {
                    months.Add(new(index, date.Month == 1 ? date.Year.ToString() : DateLabels.FormatGregorianPeriod(new(date, TimeSpan.Zero), "MMM")));
                    month = date.Month;
                }

                if (date.Month != monthMondays)
                {
                    mondays.Add(new(index, DateLabels.FormatGregorianPeriod(new(date, TimeSpan.Zero), "MMM")));
                    monthMondays = date.Month;
                }
                else if (date.DayOfWeek == DayOfWeek.Monday && date.Day is > MiddleFrom and < MiddleTo)
                {
                    mondays.Add(new(index, date.Day.ToString()));
                }

                if (date.Year == year)
                {
                    continue;
                }

                years.Add(new(index, date.Year.ToString()));
                year = date.Year;
            }

            return DateTickCases.Same(new Months().GetTicks(dates, low, high), months) && DateTickCases.Same(new MonthsAndMondays().GetTicks(dates, low, high), mondays)
                && DateTickCases.Same(new Years().GetTicks(dates, low, high), years) && new None().GetTicks(dates, low, high).Count == 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
