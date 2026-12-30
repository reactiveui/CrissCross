// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using Minute = CrissCross.Plot.TickGenerators.TimeUnits.Minute;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Minute</c>.</summary>
public sealed class MinutePropertyTests
{
    /// <summary>Checks <c>Minute</c> steps and snaps to whole units, keeping the offset of the moment.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(OtherCalendars = true)]
    public async Task NextAndSnap_MatchCalendarArithmetic()
    {
        var checks = PropertyCheck.Holds(TimeUnitChecks.Moments, static moment => TimeUnitChecks.MatchesModel(
            new Minute(),
            static (when, steps) => when.AddMinutes(steps),
            static when => TimeUnitChecks.Truncate(when, TimeSpan.FromMinutes(1)),
            moment));
        await Assert.That(checks).IsGreaterThan(0);
    }
}
