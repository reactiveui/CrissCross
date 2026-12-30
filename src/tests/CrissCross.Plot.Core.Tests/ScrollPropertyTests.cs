// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataViews;
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Scroll</c>.</summary>
public sealed class ScrollPropertyTests
{
    /// <summary>Checks both ways of showing a stream draw and report their segments.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StreamerViews_ShowTheStream()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[1, PartCases.Most], Gen.Bool, Drawn.Of), static input =>
        {
            var (count, forwards) = input;
            using var plot = new Plot();
            var streamer = plot.Add.DataStreamer(PartCases.Most);
            for (var index = 0; index < count; index++)
            {
                streamer.Add(index);
            }

            // The drawing gives the streamer its axes.
            plot.RenderInMemory(PartCases.Side, PartCases.Side);
            Wipe wipe = new(streamer, forwards) { BlankFraction = 1.0 / PartCases.Most };
            Scroll scroll = new(streamer, forwards);
            var ok = ReferenceEquals(wipe.Streamer, streamer) && ReferenceEquals(scroll.Streamer, streamer) && PartCases.Near(wipe.BlankFraction, 1.0 / PartCases.Most);
            foreach (var view in new IDataStreamerView[] { wipe, scroll })
            {
                ok &= ReferenceEquals(view.Streamer, streamer);
                using var surface = Drawing.CreateSurface(PartCases.Side, PartCases.Side);
                using RenderPack pack = new(plot, new(0, PartCases.Side, PartCases.Side, 0), surface.Canvas);
                pack.CalculateLayout();
                view.Render(pack);
            }

            using var drawing = Drawing.CreateSurface(PartCases.Side, PartCases.Side);
            using RenderPack last = new(plot, new(0, PartCases.Side, PartCases.Side, 0), drawing.Canvas);
            last.CalculateLayout();

            // One point is not yet a line.
            var lines = count > 1 ? 1 : 0;
            return ok && wipe.GetSegments(last).Count >= 1 && scroll.GetSegments(last).Count == lines;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
