// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using Decisecond = CrissCross.Plot.TickGenerators.TimeUnits.Decisecond;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Decisecond</c>.</summary>
public sealed class DecisecondPropertyTests
{
    /// <summary>The milliseconds in the unit.</summary>
    private const int Length = 100;

    /// <summary>Checks <c>Decisecond</c> steps and snaps to whole units, keeping the offset of the moment.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task NextAndSnap_MatchCalendarArithmetic()
    {
        var checks = PropertyCheck.Holds(TimeUnitChecks.Moments, static moment => TimeUnitChecks.MatchesModel(
            new Decisecond(),
            static (when, steps) => when.AddMilliseconds(Length * steps),
            static when => TimeUnitChecks.Truncate(when, TimeSpan.FromMilliseconds(Length)),
            moment));
        await Assert.That(checks).IsGreaterThan(0);
    }
}
