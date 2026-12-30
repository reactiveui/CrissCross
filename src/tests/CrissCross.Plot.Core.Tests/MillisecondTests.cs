// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.TickGenerators;
using CrissCross.Plot.TickGenerators.TimeUnits;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>Millisecond</c>.</summary>
public sealed class MillisecondTests
{
    /// <summary>Checks an interval that is far too small for the axis stops at the tick limit.</summary>
    /// <param name="hasMinorTicks">Whether the small interval is for the minor ticks.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task DateInterval_StopsAtTheLimit(bool hasMinorTicks)
    {
        DateTimeFixedInterval generator = hasMinorTicks ? new(new Year(), 1, new Millisecond()) : new(new Millisecond());
        generator.MaxTickCount = TickGeneratorCases.MaximumSteps;
        var ticks = TickGeneratorCases.Regenerate(generator, new(TickGeneratorCases.FirstDay.ToOADate(), TickGeneratorCases.FirstDay.AddYears(1).ToOADate()));

        await Assert.That(ticks.Length).IsLessThanOrEqualTo(TickGeneratorCases.MaximumSteps);
    }
}
