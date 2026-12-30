// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Phasor</c>.</summary>
public sealed partial class PhasorPropertyTests
{
    /// <summary>Checks a different arrow shape changes the picture, and the same shape again does not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ArrowShape_ShapesEachArrow()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, Five], static input =>
        {
            using var plot = new Plot();
            var phasor = plot.Add.Phasor();
            phasor.Points.Add(new(input, Angle.FromDegrees(input * Ten)));
            plot.Axes.SetLimits(-Ten, Ten, -Ten, Ten);
            var single = OwnCases.Bytes(plot);
            phasor.ArrowShape = new CrissCross.Plot.ArrowShapes.Single();
            var same = OwnCases.Bytes(plot);
            phasor.ArrowShape = new CrissCross.Plot.ArrowShapes.SingleLine();
            return single.AsSpan().SequenceEqual(same) && !OwnCases.Bytes(plot).AsSpan().SequenceEqual(single);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
