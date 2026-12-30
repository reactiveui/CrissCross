// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Ellipse</c>.</summary>
public sealed partial class EllipsePropertyTests
{
    /// <summary>Checks a part of an ellipse looks different when it starts elsewhere, sweeps further or is turned, and a turned quarter turn and back is the same.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StartAngleSweepAngleAndRotation_TurnTheShape()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, Three], static input =>
        {
            using var plot = new Plot();
            var ellipse = new Ellipse { RadiusX = Five, RadiusY = Two, SweepAngle = Angle.FromDegrees(input * Reach * OneHalf), LineColor = Colors.Black };
            _ = plot.Add.Plottable(ellipse);
            plot.Axes.SetLimits(-Ten, Ten, -Ten, Ten);
            var first = OwnCases.Bytes(plot);
            ellipse.StartAngle = Angle.FromDegrees(Reach);
            var started = OwnCases.Bytes(plot);
            ellipse.SweepAngle = Angle.FromDegrees((input * Reach * OneHalf) + Ten);
            var swept = OwnCases.Bytes(plot);
            ellipse.Rotation = Angle.FromDegrees(Reach * OneHalf);
            var turned = OwnCases.Bytes(plot);
            ellipse.Rotation = Angle.FromDegrees(0);
            var back = OwnCases.Bytes(plot);
            return !first.AsSpan().SequenceEqual(started) && !started.AsSpan().SequenceEqual(swept) && !swept.AsSpan().SequenceEqual(turned) && back.AsSpan().SequenceEqual(swept);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
