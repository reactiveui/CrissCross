// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.TickGenerators;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Tests;

/// <summary>Properties of <c>DateInteropExtensions</c>.</summary>
public sealed partial class DateInteropExtensionsPropertyTests
{
    /// <summary>Checks plain dates are placed where the same dates with their offset would be, and keep their clock time.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(OtherCalendars = true)]
    public async Task ConvertToCoordinateSpaceAndGetTicks_TakeLocalDates()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, 40_000].Array[1, Six], static input =>
        {
            var days = (int[])input.Clone();
            Array.Sort(days);
            var start = new DateTime(1970, 1, 1, 12, 0, 0, DateTimeKind.Utc);
            var dates = Array.ConvertAll(days, day => start.AddDays(day));
            var offsets = dates.ToDateTimeOffsets();
            using var plot = new Plot();
            var axis = plot.Axes.DateTimeTicksBottom();
            var generator = (IDateTimeTickGenerator)axis.TickGenerator;
            var placed = new List<double>(axis.ConvertToCoordinateSpace((IEnumerable<DateTime>)dates));
            var alsoPlaced = new List<double>(generator.ConvertToCoordinateSpace((IEnumerable<DateTime>)dates));
            var right = offsets.Length == dates.Length && placed.Count == dates.Length && alsoPlaced.Count == dates.Length
                && offsets.ToDateTimes().AsSpan().SequenceEqual(dates);
            for (var i = 0; right && i < dates.Length; i++)
            {
                right = offsets[i].UtcDateTime == dates[i] && Math.Abs(placed[i] - dates[i].ToOADate()) < Near && Math.Abs(alsoPlaced[i] - placed[i]) < Near;
            }

            var monthly = new TickGenerators.Financial.Months();
            var ticks = monthly.GetTicks(dates, 0, dates.Length - 1);
            var expected = monthly.GetTicks(offsets, 0, dates.Length - 1);
            right &= ticks.Count == expected.Count;
            for (var i = 0; right && i < ticks.Count; i++)
            {
                right = ticks[i].Equals(expected[i]);
            }

            return right;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
