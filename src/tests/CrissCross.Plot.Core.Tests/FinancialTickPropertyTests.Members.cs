// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>FinancialTick</c>.</summary>
public sealed partial class FinancialTickPropertyTests
{
    /// <summary>Checks a tick marks the date where the year changes, by its place in the list.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Index_PointsAtTheFirstDateOfEachYear()
    {
        var checks = PropertyCheck.Holds(Gen.Int[Two, Reach], static input =>
        {
            var dates = new DateTimeOffset[input * Ten];
            var start = new DateTimeOffset(Ten * Reach * Two, 1, 1, 0, 0, 0, TimeSpan.Zero);
            for (var i = 0; i < dates.Length; i++)
            {
                dates[i] = start.AddDays(i * Reach);
            }

            var ticks = new CrissCross.Plot.TickGenerators.Financial.Years().GetTicks(dates, 0, dates.Length - 1);
            var right = ticks.Count > 0;
            foreach (var tick in ticks)
            {
                right &= tick.Index >= 0 && tick.Index < dates.Length && (tick.Index == 0 || dates[tick.Index].Year != dates[tick.Index - 1].Year);
            }

            return right;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
