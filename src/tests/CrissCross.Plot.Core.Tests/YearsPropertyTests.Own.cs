// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Years</c>.</summary>
public sealed class YearsPropertyTests
{
    /// <summary>Checks a tick at every place the year changes, and nowhere else.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(OtherCalendars = true)]
    public async Task GetTicks_MarksEachNewYear()
    {
        var checks = PropertyCheck.Holds(Gen.Int[Ten, Reach].Array[1, Ten], static input =>
        {
            var dates = new DateTimeOffset[input.Length + 1];
            dates[0] = new(Ten * Reach * Two, 1, 1, 0, 0, 0, TimeSpan.Zero);
            for (var i = 0; i < input.Length; i++)
            {
                dates[i + 1] = dates[i].AddDays(input[i] * Five);
            }

            var ticks = new CrissCross.Plot.TickGenerators.Financial.Years().GetTicks(dates, 0, dates.Length - 1);
            var next = 0;
            var right = true;
            for (var i = 1; right && i < dates.Length; i++)
            {
                if (dates[i].Year == dates[i - 1].Year)
                {
                    continue;
                }

                right = next < ticks.Count && ticks[next].Index == i && ticks[next].Label == dates[i].Year.ToString(System.Globalization.CultureInfo.CurrentCulture);
                next++;
            }

            return right && next == ticks.Count;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
