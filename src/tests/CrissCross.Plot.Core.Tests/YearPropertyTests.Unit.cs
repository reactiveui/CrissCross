// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using Year = CrissCross.Plot.TickGenerators.TimeUnits.Year;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Year</c>.</summary>
public sealed class YearPropertyTests
{
    /// <summary>Checks <c>Year</c> steps and snaps to whole units, keeping the offset of the moment.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(OtherCalendars = true)]
    public async Task NextAndSnap_MatchCalendarArithmetic()
    {
        var checks = PropertyCheck.Holds(TimeUnitChecks.Moments, static moment => TimeUnitChecks.MatchesModel(
            new Year(),
            static (when, steps) => when.AddYears(steps),
            static when => new DateTimeOffset(when.Year, 1, 1, 0, 0, 0, when.Offset),
            moment));
        await Assert.That(checks).IsGreaterThan(0);
    }
}
