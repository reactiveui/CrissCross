// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Radar</c>.</summary>
public sealed partial class RadarPropertyTests
{
    /// <summary>Checks an added series is drawn, and updating the limits keeps the view square around the middle.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SeriesAndUpdateAxisLimits_ShowEachSeries()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, Five], static input =>
        {
            using var plot = new Plot();
            var radar = plot.Add.Radar([1, Two, Three]);
            var before = OwnCases.Bytes(plot);
            radar.Series.Add(new() { Values = [input + Three, input + Two, input + 1], FillColor = Colors.Black });
            var after = OwnCases.Bytes(plot);
            radar.UpdateAxisLimits(plot);
            _ = OwnCases.Bytes(plot);
            var render = plot.LastRender;
            return radar.Series.Count == Two && !before.AsSpan().SequenceEqual(after) && Math.Abs(render.PxPerUnitX - render.PxPerUnitY) < 1;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
