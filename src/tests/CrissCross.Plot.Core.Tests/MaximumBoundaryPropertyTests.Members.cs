// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisRules;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>MaximumBoundary</c>.</summary>
public sealed partial class MaximumBoundaryPropertyTests
{
    /// <summary>Checks applying the rule resizes and moves each axis only as far as the limits need, keeping its direction.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Apply_HoldsBothAxesToTheLimits()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Views, Views, static (view, limits) => new BoundCase(view, limits)), static input =>
            OnLaidOutPlot(input.View, (plot, pack) =>
            {
                var rule = new MaximumBoundary(plot.Axes.Bottom, plot.Axes.Left, AxisLimits.Default) { Limits = input.Limits };
                var across = plot.Axes.Bottom.Range;
                var up = plot.Axes.Left.Range;
                rule.Apply(pack, false);
                return rule.Limits == input.Limits && Bounded(across, plot.Axes.Bottom.Range, input.Limits.XRange)
                    && Bounded(up, plot.Axes.Left.Range, input.Limits.YRange);
            }));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks one axis was held to its limits.</summary>
    /// <param name="was">Its range before.</param>
    /// <param name="now">Its range after.</param>
    /// <param name="limit">Its limits.</param>
    /// <returns>Whether it was.</returns>
    private static bool Bounded(in CoordinateRange was, in CoordinateRange now, in CoordinateRange limit) =>
        now.Min >= limit.Min - Near && now.Max <= limit.Max + Near && now.IsInverted == was.IsInverted
            && Math.Abs(Math.Abs(now.Span) - Math.Min(Math.Abs(was.Span), Math.Abs(limit.Span))) < Near;

    /// <summary>A view and the limits it is held to.</summary>
    /// <param name="View">The view.</param>
    /// <param name="Limits">The limits.</param>
    private readonly record struct BoundCase(AxisLimits View, AxisLimits Limits);
}
