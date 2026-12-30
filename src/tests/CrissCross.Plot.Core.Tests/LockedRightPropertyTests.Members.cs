// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisRules;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>LockedRight</c>.</summary>
public sealed class LockedRightPropertyTests
{
    /// <summary>Checks applying the rule moves only its end of its own axis, before the layout or after.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Apply_PinsItsEndOfItsAxis()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Views, Whole, Gen.Bool, static (view, end, before) => new PinCase(view, end, before)), static input =>
            OnLaidOutPlot(input.View, (plot, pack) =>
            {
                var rule = new LockedRight(plot.Axes.Bottom, input.End);
                var kept = plot.Axes.Bottom.Min;
                rule.Apply(pack, input.Before);
                return ReferenceEquals(rule.XAxis, plot.Axes.Bottom) && Exactly.Same(rule.XAxis.Max, input.End) && Exactly.Same(rule.XAxis.Min, kept);
            }));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A view and where to pin it.</summary>
    /// <param name="View">The view.</param>
    /// <param name="End">The end to pin.</param>
    /// <param name="Before">Whether the layout is still to come.</param>
    private readonly record struct PinCase(AxisLimits View, int End, bool Before);
}
