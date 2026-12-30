// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisRules;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>SnapToTicksY</c>.</summary>
public sealed partial class SnapToTicksYPropertyTests
{
    /// <summary>Checks zooming out widens the kept axis to whole tick values that hold the view asked for, leaving the other direction alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task YAxis_IsTheAxisSnapped()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, Reach], static input =>
        {
            using var plot = new Plot();
            var rule = new SnapToTicksY(plot.Axes.Left);
            plot.Axes.Rules.Add(rule);
            plot.Axes.SetLimits(0, Ten, 0, Ten);
            _ = OwnCases.Bytes(plot);
            plot.Axes.SetLimits(0, input + OneHalf, -input - OneHalf, Ten + input + OneHalf);
            _ = OwnCases.Bytes(plot);
            var limits = plot.Axes.GetLimits();
            return ReferenceEquals(rule.YAxis, plot.Axes.Left) && limits.Bottom <= -input - OneHalf && limits.Top >= Ten + input + OneHalf
                && Exactly.Same(limits.Bottom, Math.Round(limits.Bottom)) && Exactly.Same(limits.Top, Math.Round(limits.Top)) && Exactly.Same(limits.Right, input + OneHalf);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
