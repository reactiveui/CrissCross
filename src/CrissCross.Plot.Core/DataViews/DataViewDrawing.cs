// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.DataViews;

/// <summary>Draws what a view of a data streamer shows.</summary>
internal static class DataViewDrawing
{
    /// <summary>Draws a segment with the line and markers of the streamer.</summary>
    /// <param name="rp">The render.</param>
    /// <param name="pixels">The pixels of the segment. A single pixel is not drawn.</param>
    /// <param name="streamer">The streamer.</param>
    internal static void Draw(RenderPack rp, ReadOnlySpan<Pixel> pixels, Plottables.DataStreamer streamer)
    {
        if (pixels.Length <= 1)
        {
            return;
        }

        PixelDrawing.DrawLines(rp.Canvas, rp.Paint, pixels, streamer.LineStyle);
        PixelDrawing.DrawMarkers(rp.Canvas, rp.Paint, pixels, streamer.MarkerStyle);
    }
}
