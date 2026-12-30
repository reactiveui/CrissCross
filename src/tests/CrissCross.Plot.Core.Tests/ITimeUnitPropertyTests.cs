// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CrissCross.Plot.TickGenerators;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.FamilyCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>ITimeUnit</c>.</summary>
public sealed class ITimeUnitPropertyTests
{
    /// <summary>Checks a unit of time counts forwards, and snapping goes to the start of the unit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(OtherCalendars = true)]
    public async Task TimeUnits_CountAndSnap()
    {
        var checks = PropertyCheck.Holds(
            Gen.Select(Gen.Int[0, FamilyCases.Units.Length - 1], Gen.Int[0, MaximumDays], Gen.Long[0, TimeSpan.TicksPerDay - 1], Gen.Int[1, FamilyCases.MaximumSteps], Drawn.Of),
            static input =>
            {
                var (which, day, tick, steps) = input;
                var unit = FamilyCases.Units[which];
                DateTimeOffset date = new(FamilyCases.First.AddDays(day).AddTicks(tick), TimeSpan.Zero);
                var start = unit.Snap(date);
                var next = unit.Next(start, steps);
                return start <= date
                    && unit.Next(start, 1) > date
                    && unit.Snap(start) == start
                    && next > start
                    && unit.Snap(next) == next
                    && unit.MinSize > TimeSpan.Zero
                    && unit.Divisors.Count > 0
                    && date.ToString(unit.GetDateTimeFormatString(), CultureInfo.InvariantCulture).Length > 0;
            });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
