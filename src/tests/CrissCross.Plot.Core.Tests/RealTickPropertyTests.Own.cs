// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>RealTick</c>.</summary>
public sealed partial class RealTickPropertyTests
{
    /// <summary>Checks the limits box the circle, and the part drawn and the place of its text follow the angles.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LimitsStartAngleSweepAngleAndLabelAngle_ShapeTheCircle()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, Ten], static input =>
        {
            var chart = new SmithChartAxis();
            var tick = chart.AddRealTick(input * OneHalf);
            var limits = tick.Limits;
            var boxed = Math.Abs(limits.Right - 1) < Near && Math.Abs(limits.Right - limits.Left - (tick.Radius * Two)) < Near && Math.Abs(limits.Top - limits.Bottom - (tick.Radius * Two)) < Near;
            using var plot = new Plot();
            _ = plot.Add.Plottable(chart);
            tick.LineColor = Colors.Black;
            var whole = OwnCases.Bytes(plot);
            tick.SweepAngle = Angle.FromDegrees(Reach);
            var part = OwnCases.Bytes(plot);
            tick.StartAngle = Angle.FromDegrees(Reach);
            var turned = OwnCases.Bytes(plot);
            tick.LabelText = "w";
            var labelled = OwnCases.Bytes(plot);
            tick.LabelAngle = Angle.FromDegrees(Reach);
            var moved = OwnCases.Bytes(plot);
            return boxed && !whole.AsSpan().SequenceEqual(part) && !part.AsSpan().SequenceEqual(turned) && !turned.AsSpan().SequenceEqual(labelled) && !labelled.AsSpan().SequenceEqual(moved);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a resistance circle draws its own text and only the part of the circle asked for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SweptRealTick_DrawsItsArcAndText()
    {
        var chart = new SmithChartAxis();
        var tick = chart.AddRealTick(1);
        using var plot = new Plot();
        _ = plot.Add.Plottable(chart);
        var whole = OwnCases.Bytes(plot);
        tick.SweepAngle = Angle.FromDegrees(Reach);
        var part = OwnCases.Bytes(plot);
        tick.LabelText = "r";
        var labelled = OwnCases.Bytes(plot);

        await Assert.That(part.AsSpan().SequenceEqual(whole)).IsFalse();
        await Assert.That(labelled.AsSpan().SequenceEqual(part)).IsFalse();
    }
}
