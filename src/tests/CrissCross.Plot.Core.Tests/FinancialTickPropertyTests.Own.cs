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
    /// <summary>Checks a yearly tick is labelled with the year of the date it marks.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Label_NamesTheYearOfItsDate()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, Ten], static input =>
        {
            var start = new DateTimeOffset(Ten * Reach * Two, Two * Six, 1, 0, 0, 0, TimeSpan.Zero);
            DateTimeOffset[] dates = [start, start.AddYears(input)];
            var ticks = new CrissCross.Plot.TickGenerators.Financial.Years().GetTicks(dates, 0, 1);
            return ticks.Count == 1 && ticks[0].Label == dates[1].Year.ToString(System.Globalization.CultureInfo.CurrentCulture);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
