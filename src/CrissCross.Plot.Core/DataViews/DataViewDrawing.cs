// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.DataViews;

/// <summary>Draws what a view of a data streamer shows.</summary>
internal static class DataViewDrawing
{
    /// <summary>Draws each segment with the line and markers of the streamer.</summary>
    /// <param name="rp">The render.</param>
    /// <param name="segments">The pixels of each segment.</param>
    /// <param name="streamer">The streamer.</param>
    internal static void Draw(RenderPack rp, IReadOnlyList<Pixel[]> segments, Plottables.DataStreamer streamer)
    {
        for (var index = 0; index < segments.Count; index++)
        {
            Drawing.DrawLines(rp.Canvas, rp.Paint, segments[index], streamer.LineStyle);
            Drawing.DrawMarkers(rp.Canvas, rp.Paint, segments[index], streamer.MarkerStyle);
        }
    }
}
