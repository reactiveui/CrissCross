// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisRules;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>LockedVertical</c>.</summary>
public sealed partial class LockedVerticalPropertyTests
{
    /// <summary>Checks the rule holds its own axis at both ends, including ends changed after it was made.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task YAxis_IsHeldAtTheAskedEnds()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Views, Views, static (view, wanted) => new HoldCase(view, wanted)), static input =>
            OnLaidOutPlot(input.View, (plot, pack) =>
            {
                var rule = new LockedVertical(plot.Axes.Left, 0, 1) { YMin = input.Wanted.Left, Max = input.Wanted.Right };
                rule.Apply(pack, false);
                return ReferenceEquals(rule.YAxis, plot.Axes.Left) && Exactly.Same(rule.YAxis.Min, input.Wanted.Left)
                    && Exactly.Same(rule.YAxis.Max, input.Wanted.Right);
            }));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A view and the ends to hold.</summary>
    /// <param name="View">The view.</param>
    /// <param name="Wanted">The ends.</param>
    private readonly record struct HoldCase(AxisLimits View, AxisLimits Wanted);
}
