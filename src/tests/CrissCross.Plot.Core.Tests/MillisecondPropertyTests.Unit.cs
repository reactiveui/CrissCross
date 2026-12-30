// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using Millisecond = CrissCross.Plot.TickGenerators.TimeUnits.Millisecond;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Millisecond</c>.</summary>
public sealed class MillisecondPropertyTests
{
    /// <summary>Checks <c>Millisecond</c> steps and snaps to whole units, keeping the offset of the moment.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task NextAndSnap_MatchCalendarArithmetic()
    {
        var checks = PropertyCheck.Holds(TimeUnitChecks.Moments, static moment => TimeUnitChecks.MatchesModel(
            new Millisecond(),
            static (when, steps) => when.AddMilliseconds(steps),
            static when => TimeUnitChecks.Truncate(when, TimeSpan.FromMilliseconds(1)),
            moment));
        await Assert.That(checks).IsGreaterThan(0);
    }
}
