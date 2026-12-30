// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.TickGeneratorCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>Months</c>.</summary>
public sealed class MonthsTests
{
    /// <summary>Checks a longer price axis marks each new month, even when a year passes between two prices.</summary>
    /// <param name="firstGap">The days between the first two prices.</param>
    /// <param name="secondGap">The days between the last two prices.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(60, 1)]
    [Arguments(1, 60)]
    [Arguments(366, 40)]
    public async Task PriceMonths_AreMarkedWhenTheyChange(int firstGap, int secondGap)
    {
        var dates = MakeDates([firstGap, secondGap]);
        var ticks = RegeneratePrices(new(dates), new(0, dates.Length - 1));

        await Assert.That(HasTickPerChange(
            ticks,
            dates,
            static date => new(date.Year, date.Month, 1, 0, 0, 0, DateTimeKind.Unspecified),
            static (date, _) => DateLabels.FormatGregorianPeriod(new(date, TimeSpan.Zero), "MMM"))).IsTrue();
    }
}
