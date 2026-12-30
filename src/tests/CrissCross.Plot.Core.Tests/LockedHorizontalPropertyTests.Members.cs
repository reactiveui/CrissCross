// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisRules;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>LockedHorizontal</c>.</summary>
public sealed partial class LockedHorizontalPropertyTests
{
    /// <summary>Checks the rule holds its own axis at both ends, including ends changed after it was made.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task XAxis_IsHeldAtTheAskedEnds()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Views, Views, static (view, wanted) => new HoldCase(view, wanted)), static input =>
            OnLaidOutPlot(input.View, (plot, pack) =>
            {
                var rule = new LockedHorizontal(plot.Axes.Bottom, 0, 1) { XMin = input.Wanted.Left, XMax = input.Wanted.Right };
                rule.Apply(pack, false);
                return ReferenceEquals(rule.XAxis, plot.Axes.Bottom) && Exactly.Same(rule.XAxis.Min, input.Wanted.Left)
                    && Exactly.Same(rule.XAxis.Max, input.Wanted.Right);
            }));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A view and the ends to hold.</summary>
    /// <param name="View">The view.</param>
    /// <param name="Wanted">The ends.</param>
    private readonly record struct HoldCase(AxisLimits View, AxisLimits Wanted);
}
