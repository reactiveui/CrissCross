// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Year = CrissCross.Plot.TickGenerators.TimeUnits.Year;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests for <c>Year</c>.</summary>
public sealed class YearTests
{
    /// <summary>The first year the unit supports.</summary>
    private const int FirstYear = 100;

    /// <summary>A month within a year.</summary>
    private const int Month = 6;

    /// <summary>A day within a month.</summary>
    private const int Day = 12;

    /// <summary>A moment in the first supported year is not moved to its start by a step that stays in that year.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Next_KeepsAMomentOfTheFirstYear()
    {
        DateTimeOffset moment = new(FirstYear, Month, Day, 0, 0, 0, TimeSpan.Zero);
        var unit = new Year();

        await Assert.That(unit.Next(moment, 0)).IsEqualTo(moment);
    }

    /// <summary>A step to before the first supported year stops at its start.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Next_StopsAtTheStartOfTheFirstYear()
    {
        DateTimeOffset moment = new(FirstYear, Month, Day, 0, 0, 0, TimeSpan.Zero);
        DateTimeOffset start = new(FirstYear, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var unit = new Year();

        await Assert.That(unit.Next(moment, -1)).IsEqualTo(start);
    }
}
