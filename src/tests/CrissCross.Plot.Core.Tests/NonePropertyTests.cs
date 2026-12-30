// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.TickGenerators;
using CrissCross.Plot.TickGenerators.Financial;
using CrissCross.Plot.TickGenerators.TimeUnits;
using CrissCross.Tests;
using CsCheck;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>None</c>.</summary>
public sealed class NonePropertyTests
{
    /// <summary>Checks every date tick maker converts dates, and a source of financial ticks gives them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DateTickMakers_ConvertDates()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, SharedLibraryContractCases.Most], static count =>
        {
            var dates = SharedLibraryContractCases.Days();
            var first = dates[0];
            DateTimeAutomatic timed = new() { LabelFormatter = static date => $"d{date.Day}" };
            var ok = timed.LabelFormatter(first) == "d1";
            Day day = new();
            foreach (var maker in new IDateTimeTickGenerator[] { timed, new DateTimeFixedInterval(day), new DateTimeManual() })
            {
                var converted = 0;
                foreach (var value in maker.ConvertToCoordinateSpace(dates))
                {
                    converted += value >= first.ToOADate() - SharedLibraryContractCases.Tolerance ? 1 : 0;
                }

                ok &= converted == dates.Length;
            }

            foreach (var source in new IFinancialTickGenerator[] { new None() })
            {
                ok &= source.GetTicks(dates, 0, count - 1) is not null;
            }

            return ok;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
