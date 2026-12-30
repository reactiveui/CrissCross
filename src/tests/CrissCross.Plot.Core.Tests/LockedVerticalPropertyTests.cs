// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisRules;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.LimitCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>LockedVertical</c>.</summary>
public sealed partial class LockedVerticalPropertyTests
{
    /// <summary>Checks each lock holds its own end and no other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Locks_HoldOnlyTheirEnd()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(LimitCases.SampleEnds, LimitCases.SampleEnds, LimitCases.SampleEnds, Gen.Enum<LimitCases.Lock>(), Drawn.Of), static input =>
        {
            var (across, up, whole, which) = input;

            // Held between whole numbers, so a lock never leaves an axis without a span.
            var held = Drawn.Of(whole.First + (1 / LimitCases.Half), whole.Second + (1 / LimitCases.Half));
            using var plot = new Plot();
            plot.Axes.SetLimits(across.First, across.Second, up.First, up.Second);
            var x = plot.Axes.Bottom;
            var y = plot.Axes.Left;
            var centerX = (held.First + held.Second) / LimitCases.Half;
            var shift = centerX - ((across.First + across.Second) / LimitCases.Half);
            var lift = centerX - ((up.First + up.Second) / LimitCases.Half);
            Drawn<IAxisRule, double, double, double, double> chosen = which switch
            {
                LimitCases.Lock.Left => new(new LockedLeft(x, held.First), held.First, across.Second, up.First, up.Second),
                LimitCases.Lock.Right => new(new LockedRight(x, held.First), across.First, held.First, up.First, up.Second),
                LimitCases.Lock.Bottom => new(new LockedBottom(y, held.First), across.First, across.Second, held.First, up.Second),
                LimitCases.Lock.Top => new(new LockedTop(y, held.First), across.First, across.Second, up.First, held.First),
                LimitCases.Lock.Horizontal => new(new LockedHorizontal(x, held.First, held.Second), held.First, held.Second, up.First, up.Second),
                LimitCases.Lock.Vertical => new(new LockedVertical(y, held.First, held.Second), across.First, across.Second, held.First, held.Second),
                LimitCases.Lock.CenterX => new(new LockedCenterX(x, centerX), across.First + shift, across.Second + shift, up.First, up.Second),
                _ => new(new LockedCenterY(y, centerX), across.First, across.Second, up.First + lift, up.Second + lift),
            };
            plot.Axes.Rules.Add(chosen.First);
            _ = plot.GetImage(LimitCases.Width, LimitCases.Height);
            return Are(plot.Axes.GetLimits(), chosen.Second, chosen.Third, chosen.Fourth, chosen.Fifth);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
