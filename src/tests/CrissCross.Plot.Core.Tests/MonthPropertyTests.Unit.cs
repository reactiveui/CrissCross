// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using Month = CrissCross.Plot.TickGenerators.TimeUnits.Month;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Month</c>.</summary>
public sealed class MonthPropertyTests
{
    /// <summary>Checks <c>Month</c> steps and snaps to whole units, keeping the offset of the moment.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(OtherCalendars = true)]
    public async Task NextAndSnap_MatchCalendarArithmetic()
    {
        var checks = PropertyCheck.Holds(TimeUnitChecks.Moments, static moment => TimeUnitChecks.MatchesModel(
            new Month(),
            static (when, steps) => when.AddMonths(steps),
            static when => new DateTimeOffset(when.Year, when.Month, 1, 0, 0, 0, when.Offset),
            moment));
        await Assert.That(checks).IsGreaterThan(0);
    }
}
