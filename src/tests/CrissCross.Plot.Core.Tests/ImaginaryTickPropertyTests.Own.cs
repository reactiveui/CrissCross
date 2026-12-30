// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>ImaginaryTick</c>.</summary>
public sealed partial class ImaginaryTickPropertyTests
{
    /// <summary>Checks the arc of a reactance runs between two points of the unit circle, and its own text moves with its angle.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StartAngleSweepAngleAndLabelAngle_PlaceTheCurve()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, Ten], static input =>
        {
            var chart = new SmithChartAxis();
            var tick = chart.AddImaginaryTick(input);
            var from = tick.Origin.X + (tick.Radius * Math.Cos(tick.StartAngle.Radians));
            var fromUp = tick.Origin.Y + (tick.Radius * Math.Sin(tick.StartAngle.Radians));
            var end = tick.StartAngle + tick.SweepAngle;
            var to = tick.Origin.X + (tick.Radius * Math.Cos(end.Radians));
            var toUp = tick.Origin.Y + (tick.Radius * Math.Sin(end.Radians));
            var onCircle = Math.Abs(Math.Sqrt((from * from) + (fromUp * fromUp)) - 1) < OneHalf / Reach && Math.Abs(Math.Sqrt((to * to) + (toUp * toUp)) - 1) < OneHalf / Reach;
            using var plot = new Plot();
            _ = plot.Add.Plottable(chart);
            plot.Axes.SetLimits(-Two, Two, -Two, Two);
            tick.LabelText = "w";
            var first = OwnCases.Bytes(plot);
            tick.LabelAngle = Angle.FromDegrees(Reach);
            return onCircle && !OwnCases.Bytes(plot).AsSpan().SequenceEqual(first);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
