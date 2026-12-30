// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>PolarAxisSpoke</c>.</summary>
public sealed partial class PolarAxisSpokePropertyTests
{
    /// <summary>Checks a spoke's text is painted and changing it redraws the chart.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LabelText_IsDrawnAtTheSpoke()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, Ten], static input =>
        {
            using var plot = new Plot();
            var polar = new PolarAxis();
            var spoke = new PolarAxisSpoke(Angle.FromDegrees(input * Ten), Five) { LabelText = "a" };
            polar.Spokes.Add(spoke);
            _ = plot.Add.Plottable(polar);
            plot.Axes.SetLimits(-Ten, Ten, -Ten, Ten);
            var first = OwnCases.Bytes(plot);
            spoke.LabelText = "mm";
            return !OwnCases.Bytes(plot).AsSpan().SequenceEqual(first);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
