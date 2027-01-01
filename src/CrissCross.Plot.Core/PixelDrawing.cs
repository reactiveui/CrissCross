// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CrissCross.Plot.DataSources;

namespace CrissCross.Plot;

/// <summary>Draws lines and markers from pixels in a buffer.</summary>
internal static class PixelDrawing
{
    /// <summary>The fewest pixels that make a line.</summary>
    private const int FewestLinePixels = 2;

    /// <summary>The fewest markers for which one recorded marker is drawn again and again.</summary>
    private const int FewestRecordedMarkers = 8;

    /// <summary>How far a recorded marker can reach from its center, as a multiple of its size and lines.</summary>
    private const float RecordedReach = 2;

    /// <summary>The number of pixels a step line has for each point, apart from the last.</summary>
    private const int PixelsPerStep = 2;

    /// <summary>Connects pixels with straight lines. A pixel that is not a number leaves a gap.</summary>
    /// <param name="canvas">The canvas.</param>
    /// <param name="paint">The paint.</param>
    /// <param name="pixels">The pixels, in order.</param>
    /// <param name="lineStyle">The style of the line. Nothing is drawn when it cannot be seen.</param>
    internal static void DrawLines(SKCanvas canvas, Paint paint, ReadOnlySpan<Pixel> pixels, LineStyle lineStyle)
    {
        if (pixels.Length < FewestLinePixels || !LineStrokePaint.TryApply(canvas, paint, lineStyle))
        {
            return;
        }

        using var path = PathStrategies.Straight.CreatePath(pixels);
        canvas.DrawPath(path, paint.SKPaint);
    }

    /// <summary>Draws a marker at each pixel.</summary>
    /// <param name="canvas">The canvas.</param>
    /// <param name="paint">The paint.</param>
    /// <param name="pixels">The pixels.</param>
    /// <param name="style">The style of the markers. Nothing is drawn when they cannot be seen.</param>
    internal static void DrawMarkers(SKCanvas canvas, Paint paint, ReadOnlySpan<Pixel> pixels, MarkerStyle style)
    {
        if (!IsDrawn(style))
        {
            return;
        }

        var marker = style.CustomRenderer ?? style.Shape.CreateMarker();
        if (pixels.Length >= FewestRecordedMarkers && CanRecord(style))
        {
            DrawRecorded(canvas, paint, pixels, marker, style);
            return;
        }

        foreach (var pixel in pixels)
        {
            marker.Render(canvas, paint, pixel, style.Size, style);
        }
    }

    /// <summary>Draws a marker at each pixel, each in the next color of a color map.</summary>
    /// <param name="canvas">The canvas.</param>
    /// <param name="paint">The paint.</param>
    /// <param name="pixels">The pixels.</param>
    /// <param name="style">The style of the markers, whose colors are the same again afterwards.</param>
    /// <param name="colormap">The color map.</param>
    internal static void DrawMarkers(SKCanvas canvas, Paint paint, ReadOnlySpan<Pixel> pixels, MarkerStyle style, IColormap colormap)
    {
        if (!IsDrawn(style))
        {
            return;
        }

        var marker = style.CustomRenderer ?? style.Shape.CreateMarker();
        var fillColor = style.FillColor;
        var lineColor = style.LineColor;
        try
        {
            for (var i = 0; i < pixels.Length; i++)
            {
                style.MarkerColor = colormap.GetColor(i, pixels.Length);
                marker.Render(canvas, paint, pixels[i], style.Size, style);
            }
        }
        finally
        {
            style.FillColor = fillColor;
            style.LineColor = lineColor;
        }
    }

    /// <summary>Draws a line through pixels and a marker on each.</summary>
    /// <param name="rp">The render context.</param>
    /// <param name="pixels">The pixels.</param>
    /// <param name="connectStyle">How the pixels are joined.</param>
    /// <param name="lineStyle">The style of the line.</param>
    /// <param name="markerStyle">The style of the markers.</param>
    internal static void DrawConnected(RenderPack rp, ReadOnlySpan<Pixel> pixels, ConnectStyle connectStyle, LineStyle lineStyle, MarkerStyle markerStyle)
    {
        if (connectStyle == ConnectStyle.Straight || pixels.IsEmpty)
        {
            DrawLines(rp.Canvas, rp.Paint, pixels, lineStyle);
        }
        else
        {
            using var steps = RentedPixels.Rent((pixels.Length * PixelsPerStep) - 1);
            WriteSteps(pixels, connectStyle == ConnectStyle.StepHorizontal, steps.Pixels);
            DrawLines(rp.Canvas, rp.Paint, steps.Pixels, lineStyle);
        }

        DrawMarkers(rp.Canvas, rp.Paint, pixels, markerStyle);
    }

    /// <summary>Adds the corner of each step between pixels.</summary>
    /// <param name="pixels">The pixels, at least one.</param>
    /// <param name="right">Whether each step goes across before it goes up or down.</param>
    /// <param name="steps">Receives each pixel, with a corner between every two.</param>
    internal static void WriteSteps(ReadOnlySpan<Pixel> pixels, bool right, Span<Pixel> steps)
    {
        steps[0] = pixels[0];
        for (var i = 1; i < pixels.Length; i++)
        {
            var from = pixels[i - 1];
            var to = pixels[i];
            steps[(i * PixelsPerStep) - 1] = right ? new(to.X, from.Y) : new(from.X, to.Y);
            steps[i * PixelsPerStep] = to;
        }
    }

    /// <summary>Checks whether markers can be seen.</summary>
    /// <param name="style">The style of the markers.</param>
    /// <returns>Whether there is anything to draw.</returns>
    internal static bool IsDrawn(MarkerStyle style) => style.IsVisible && (style.Shape != MarkerShape.None || style.CustomRenderer is not null);

    /// <summary>
    /// Checks whether a marker looks the same everywhere and costs more to build than to draw again. A hatch keeps its place on
    /// the canvas, a hairline depends on its scale, and a custom marker can depend on where it is.
    /// </summary>
    /// <param name="style">The style of the markers.</param>
    /// <returns>Whether one recording can stand for every marker.</returns>
    private static bool CanRecord(MarkerStyle style) =>
        style.CustomRenderer is null
        && style.FillStyle.Hatch is null
        && !style.LineStyle.Hairline
        && !style.OutlineStyle.Hairline
        && BuildsPath(style.Shape);

    /// <summary>
    /// Checks whether a shape builds a path that can be drawn again. Circles and squares build none, and the small circle on the
    /// end of a line gets another edge when it is moved.
    /// </summary>
    /// <param name="shape">The shape.</param>
    /// <returns>Whether it does.</returns>
    private static bool BuildsPath(MarkerShape shape) => shape is not (MarkerShape.FilledCircle or MarkerShape.OpenCircle or MarkerShape.FilledSquare
        or MarkerShape.OpenSquare or MarkerShape.OpenCircleWithDot or MarkerShape.CircleWithLineLeft or MarkerShape.CircleWithLineRight);

    /// <summary>Records one marker and draws the recording at each pixel, so that its paths are built once.</summary>
    /// <param name="canvas">The canvas.</param>
    /// <param name="paint">The paint.</param>
    /// <param name="pixels">The pixels.</param>
    /// <param name="marker">The marker.</param>
    /// <param name="style">The style of the marker.</param>
    private static void DrawRecorded(SKCanvas canvas, Paint paint, ReadOnlySpan<Pixel> pixels, IMarker marker, MarkerStyle style)
    {
        // The recording is wider than the marker, so that its lines are not cut off.
        var reach = RecordedReach * (style.Size + style.LineWidth + style.OutlineWidth + 1);
        using SKPictureRecorder recorder = new();
        marker.Render(recorder.BeginRecording(new(-reach, -reach, reach, reach)), paint, new(0, 0), style.Size, style);
        using var picture = recorder.EndRecording();
        foreach (var pixel in pixels)
        {
            canvas.DrawPicture(picture, pixel.X, pixel.Y);
        }
    }
}
