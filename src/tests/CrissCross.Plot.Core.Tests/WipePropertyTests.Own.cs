// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Wipe</c>.</summary>
public sealed partial class WipePropertyTests
{
    /// <summary>Checks the view draws its own streamer's data, its runs together holding the points, and drawing paints them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StreamerGetSegmentsAndRender_DrawTheDataInTwoRuns()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[Two, Six], static input =>
        {
            using var plot = new Plot();
            var streamer = plot.Add.DataStreamer(Ten);
            for (var i = 0; i < Ten + input; i++)
            {
                streamer.Add(i % Three);
            }

            var view = new CrissCross.Plot.DataViews.Wipe(streamer, true);
            plot.Axes.SetLimits(0, Ten, -1, Three);
            _ = OwnCases.Bytes(plot);
            var segments = 0;
            var painted = AxisDrawingChecks.Painted(pack =>
            {
                pack.CalculateLayout();
                foreach (var segment in view.GetSegments(pack))
                {
                    segments += segment.Length;
                }

                view.Render(pack);
            });
            return ReferenceEquals(view.Streamer, streamer) && segments >= Ten && painted.Count > 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
