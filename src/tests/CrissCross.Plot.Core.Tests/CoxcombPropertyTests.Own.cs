// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Plot.StarAxes;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Coxcomb</c>.</summary>
public sealed partial class CoxcombPropertyTests
{
    /// <summary>Checks turning the chart or changing its web redraws it, and its limits keep the circles round.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RotationStarAxisAndUpdateAxisLimits_ShapeTheChart()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, Ten], static input =>
        {
            using var plot = new Plot();
            var chart = plot.Add.Coxcomb([1D, input, Three]);
            var first = OwnCases.Bytes(plot);
            chart.Rotation = Angle.FromDegrees(input * Ten);
            var turned = OwnCases.Bytes(plot);
            chart.StarAxis = new PolygonalStarAxis();
            var webbed = OwnCases.Bytes(plot);
            chart.UpdateAxisLimits(plot);
            _ = OwnCases.Bytes(plot);
            var render = plot.LastRender;
            return !first.AsSpan().SequenceEqual(turned) && !turned.AsSpan().SequenceEqual(webbed) && Math.Abs(render.PxPerUnitX - render.PxPerUnitY) < 1;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
