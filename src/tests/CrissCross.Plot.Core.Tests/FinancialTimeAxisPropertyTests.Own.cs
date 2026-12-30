// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>FinancialTimeAxis</c>.</summary>
public sealed partial class FinancialTimeAxisPropertyTests
{
    /// <summary>Checks the axis labels the dates it was given: other dates draw other labels.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DateTimes_AreTheDatesItLabels()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, Ten], static input =>
        {
            using var plot = new Plot();
            var start = new DateTimeOffset(Ten * Reach * Two, 1, 1, 0, 0, 0, TimeSpan.Zero);
            var dates = new DateTimeOffset[Reach];
            for (var i = 0; i < dates.Length; i++)
            {
                dates[i] = start.AddDays(i);
            }

            var axis = new FinancialTimeAxis(dates);
            _ = plot.Add.Plottable(axis);
            plot.Axes.SetLimits(0, Reach, 0, 1);
            var first = OwnCases.Bytes(plot);
            for (var i = 0; i < dates.Length; i++)
            {
                axis.DateTimes[i] = dates[i].AddMonths(input);
            }

            return ReferenceEquals(axis.DateTimes, dates) && !OwnCases.Bytes(plot).AsSpan().SequenceEqual(first);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
