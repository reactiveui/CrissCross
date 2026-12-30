// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisRules;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>LockedCenterX</c>.</summary>
public sealed class LockedCenterXPropertyTests
{
    /// <summary>Checks applying the rule centers its axis where asked, keeping its span and direction.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Apply_MovesTheCenterAndKeepsTheSpan()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Views, Whole, static (view, center) => new CenterCase(view, center)), static input =>
            OnLaidOutPlot(input.View, (plot, pack) =>
            {
                var rule = new LockedCenterX(plot.Axes.Bottom, input.Center);
                var span = plot.Axes.Bottom.Range.Span;
                rule.Apply(pack, false);
                var range = rule.XAxis.Range;
                return ReferenceEquals(rule.XAxis, plot.Axes.Bottom) && Math.Abs(range.Center - input.Center) < Near && Math.Abs(range.Span - span) < Near;
            }));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A view and where to center it.</summary>
    /// <param name="View">The view.</param>
    /// <param name="Center">The center.</param>
    private readonly record struct CenterCase(AxisLimits View, int Center);
}
