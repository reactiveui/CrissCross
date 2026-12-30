// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SkiaSharp.HarfBuzz;

namespace CrissCross.Plot;

// TODO: obsolete methods in this class that create paints. Pass paints in to minimize allocations at render time.
// TODO: obsolete methods that don't take Style objects
/// <summary>Common operations using the default rendering system.</summary>
public static class Drawing
{
    /// <summary>The line width used when none is given.</summary>
    private const float DefaultLineWidth = 3;

    /// <summary>The minimum number of points required for a line path.</summary>
    private const int MinimumLinePointCount = 2;

    /// <summary>The precision scale used when measuring text paths.</summary>
    private const float PathMeasurePrecisionScale = 1F;

    /// <summary>The alpha value used for the translucent debug rectangle.</summary>
    private const byte DebugFillAlpha = 20;

    /// <summary>The radius used for the debug marker circle.</summary>
    private const float DebugMarkerRadius = 5F;

    /// <summary>The maximum value of an RGB or alpha color component.</summary>
    private const float ColorComponentMaximum = 255F;

    /// <summary>The number of degrees in a full circle.</summary>
    private const double FullCircleDegrees = 360D;

    /// <summary>The number of radii across an ellipse.</summary>
    private const double RadiusDivisor = 2D;

    /// <summary>The divisor used to center text on a path.</summary>
    private const float PathTextCenterDivisor = 4F;

    /// <summary>The strategy used to build straight line paths.</summary>
    private static readonly PathStrategies.Straight StraightLineStrategy = new();

    /// <summary>Draws a line segment, optionally applying the supplied stroke style.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="pixelLine">The line segment endpoints to render.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void DrawLine(SKCanvas canvas, Paint paint, PixelLine pixelLine) => DrawLine(canvas, paint, pixelLine.Pixel1, pixelLine.Pixel2);

    /// <summary>Draws a line segment, optionally applying the supplied stroke style.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="pt1">The first endpoint of the line segment.</param>
    /// <param name="pt2">The second endpoint of the line segment.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void DrawLine(SKCanvas canvas, Paint paint, Pixel pt1, Pixel pt2) => canvas.DrawLine(pt1.ToSKPoint(), pt2.ToSKPoint(), paint.SKPaint);

    /// <summary>Draws a line segment, optionally applying the supplied stroke style.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="pixelLine">The line segment endpoints to render.</param>
    /// <param name="lineStyle">The stroke configuration; rendering is skipped when it cannot be rendered.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void DrawLine(SKCanvas canvas, Paint paint, PixelLine pixelLine, LineStyle lineStyle) => DrawLine(canvas, paint, pixelLine.Pixel1, pixelLine.Pixel2, lineStyle);

    /// <summary>Draws a line segment, optionally applying the supplied stroke style.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="pt1">The first endpoint of the line segment.</param>
    /// <param name="pt2">The second endpoint of the line segment.</param>
    /// <param name="lineStyle">The stroke configuration; rendering is skipped when it cannot be rendered.</param>
    public static void DrawLine(SKCanvas canvas, Paint paint, Pixel pt1, Pixel pt2, LineStyle lineStyle)
    {
        if (!LineStrokePaint.TryApply(canvas, paint, lineStyle))
        {
            return;
        }

        canvas.DrawLine(pt1.ToSKPoint(), pt2.ToSKPoint(), paint.SKPaint);
    }

    /// <summary>Draws a line segment with explicit stroke color, width, antialiasing, and dash pattern.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="pt1">The first endpoint of the line segment.</param>
    /// <param name="pt2">The second endpoint of the line segment.</param>
    /// <param name="color">The stroke color assigned to the paint.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static void DrawLine(SKCanvas canvas, Paint paint, Pixel pt1, Pixel pt2, Color color) =>
        DrawLine(canvas, paint, new(pt1, pt2), color, 1, true, default);

    /// <summary>Draws a line segment with explicit stroke color, width, antialiasing, and dash pattern.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="pt1">The first endpoint of the line segment.</param>
    /// <param name="pt2">The second endpoint of the line segment.</param>
    /// <param name="color">The stroke color assigned to the paint.</param>
    /// <param name="width">The stroke width in pixels.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static void DrawLine(SKCanvas canvas, Paint paint, Pixel pt1, Pixel pt2, Color color, float width) =>
        DrawLine(canvas, paint, new(pt1, pt2), color, width, true, default);

    /// <summary>Draws a line segment with explicit stroke color, width, antialiasing, and dash pattern.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="pt1">The first endpoint of the line segment.</param>
    /// <param name="pt2">The second endpoint of the line segment.</param>
    /// <param name="color">The stroke color assigned to the paint.</param>
    /// <param name="width">The stroke width in pixels.</param>
    /// <param name="antiAlias">true to enable antialiasing; otherwise, false.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static void DrawLine(SKCanvas canvas, Paint paint, Pixel pt1, Pixel pt2, Color color, float width, bool antiAlias) =>
        DrawLine(canvas, paint, new(pt1, pt2), color, width, antiAlias, default);

    /// <summary>Draws a line segment with explicit stroke color, width, antialiasing, and dash pattern.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="line">The ends of the line.</param>
    /// <param name="color">The stroke color assigned to the paint.</param>
    /// <param name="width">The stroke width in pixels.</param>
    /// <param name="antiAlias">true to enable antialiasing; otherwise, false.</param>
    /// <param name="pattern">The dash pattern applied to the stroke.</param>
    public static void DrawLine(SKCanvas canvas, Paint paint, PixelLine line, Color color, float width, bool antiAlias, LinePattern pattern)
    {
        if (width == 0)
        {
            return;
        }

        paint.Color = color;
        paint.IsStroke = true;
        paint.IsAntialias = antiAlias;
        paint.StrokeWidth = width;
        paint.SKPathEffect = pattern.GetPathEffect();

        canvas.DrawLine(line.Pixel1.ToSKPoint(), line.Pixel2.ToSKPoint(), paint.SKPaint);
    }

    /// <summary>Draws each supplied line segment with the shared line style.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="pixelLines">The line segments to render.</param>
    /// <param name="lineStyle">The stroke configuration; rendering is skipped when it cannot be rendered.</param>
    public static void DrawLines(SKCanvas canvas, Paint paint, IEnumerable<PixelLine> pixelLines, LineStyle lineStyle)
    {
        foreach (var line in pixelLines)
        {
            DrawLine(canvas, paint, line.Pixel1, line.Pixel2, lineStyle);
        }
    }

    /// <summary>Connects the ordered points and draws the resulting path.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="pixels">The ordered points that define the connected geometry.</param>
    /// <param name="lineStyle">The stroke configuration; rendering is skipped when it cannot be rendered.</param>
    public static void DrawLines(SKCanvas canvas, Paint paint, IEnumerable<Pixel> pixels, LineStyle lineStyle)
    {
        if (!lineStyle.CanBeRendered)
        {
            return;
        }

        var pixelArray = CopyPixels(pixels);
        if (pixelArray.Length < MinimumLinePointCount)
        {
            return;
        }

        LineStrokePaint.Apply(canvas, paint, lineStyle);

        using var path = StraightLineStrategy.GetPath(pixelArray);
        canvas.DrawPath(path, paint.SKPaint);
    }

    /// <summary>Draws the existing path with the supplied line style.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="path">The path or pixel sequence to render.</param>
    /// <param name="lineStyle">The stroke configuration; rendering is skipped when it cannot be rendered.</param>
    public static void DrawLines(SKCanvas canvas, Paint paint, SKPath path, LineStyle lineStyle)
    {
        if (!LineStrokePaint.TryApply(canvas, paint, lineStyle))
        {
            return;
        }

        canvas.DrawPath(path, paint.SKPaint);
    }

    /// <summary>Draws an arrow along the supplied path using its arrow style.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="path">The path or pixel sequence to render.</param>
    /// <param name="arrowStyle">The arrow stroke and marker configuration.</param>
    public static void DrawArrow(SKCanvas canvas, Paint paint, SKPath path, ArrowStyle arrowStyle)
    {
        arrowStyle.ApplyToPaint(paint);
        canvas.DrawPath(path, paint.SKPaint);
    }

    /// <summary>Assigns the shader to the paint and draws the existing path.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="path">The path or pixel sequence to render.</param>
    /// <param name="shader">The shader assigned to the paint before drawing the path.</param>
    public static void DrawPath(SKCanvas canvas, Paint paint, SKPath path, SKShader? shader)
    {
        paint.SKShader = shader;
        canvas.DrawPath(path, paint.SKPaint);
    }

    /// <summary>Strokes ordered points, optionally connecting the last point to the first.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="pixels">The ordered points that define the connected geometry.</param>
    /// <param name="lineStyle">The stroke configuration; rendering is skipped when it cannot be rendered.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static void DrawPath(SKCanvas canvas, Paint paint, IEnumerable<Pixel> pixels, LineStyle lineStyle) =>
        DrawPath(canvas, paint, pixels, lineStyle, false);

    /// <summary>Strokes ordered points, optionally connecting the last point to the first.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="pixels">The ordered points that define the connected geometry.</param>
    /// <param name="lineStyle">The stroke configuration; rendering is skipped when it cannot be rendered.</param>
    /// <param name="close">true to connect the final point to the first point; otherwise, false.</param>
    public static void DrawPath(SKCanvas canvas, Paint paint, IEnumerable<Pixel> pixels, LineStyle lineStyle, bool close)
    {
        if (!lineStyle.CanBeRendered)
        {
            return;
        }

        using SKPathBuilder builder = new();
        StrokePixels(canvas, paint, CopyPixels(pixels), lineStyle, builder, close);
    }

    /// <summary>Strokes ordered points and positions a visible label along the path.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="pixels">The ordered points that define the connected geometry.</param>
    /// <param name="lineStyle">The stroke configuration; rendering is skipped when it cannot be rendered.</param>
    /// <param name="label">The text to position along the path.</param>
    /// <param name="labelStyle">The text style; the label is omitted when it is not visible.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static void DrawPath(SKCanvas canvas, Paint paint, IEnumerable<Pixel> pixels, LineStyle lineStyle, string label, LabelStyle labelStyle) =>
        DrawPath(canvas, paint, pixels, lineStyle, label, labelStyle, false);

    /// <summary>Strokes ordered points and positions a visible label along the path.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="pixels">The ordered points that define the connected geometry.</param>
    /// <param name="lineStyle">The stroke configuration; rendering is skipped when it cannot be rendered.</param>
    /// <param name="label">The text to position along the path.</param>
    /// <param name="labelStyle">The text style; the label is omitted when it is not visible.</param>
    /// <param name="close">true to connect the final point to the first point; otherwise, false.</param>
    public static void DrawPath(SKCanvas canvas, Paint paint, IEnumerable<Pixel> pixels, LineStyle lineStyle, string label, LabelStyle labelStyle, bool close)
    {
        if (!lineStyle.CanBeRendered)
        {
            return;
        }

        var pixelArray = CopyPixels(pixels);
        if (pixelArray.Length == 0)
        {
            return;
        }

        using SKPathBuilder builder = new();
        builder.MoveTo(pixelArray[0].ToSKPoint());
        for (int i = 1; i < pixelArray.Length; i++)
        {
            var px = pixelArray[i];
            builder.LineTo(px.ToSKPoint());
        }

        if (close)
        {
            builder.LineTo(pixelArray[0].ToSKPoint());
        }

        using var path = builder.Detach();
        DrawPath(canvas, paint, path, lineStyle);

        if (!labelStyle.IsVisible)
        {
            return;
        }

        labelStyle.ApplyToPaint(paint);

        var measuredText = paint.MeasureText(label).Width;
        using SKPathMeasure pathMeasure = new(path, false, PathMeasurePrecisionScale);
        var horizontalOffset = (pathMeasure.Length / PathTextCenterDivisor) - (measuredText / PathTextCenterDivisor);
        const float verticalOffset = 0;
        DrawTextOnPath(canvas, paint, path, label, horizontalOffset, verticalOffset);
    }

    /// <summary>Strokes the supplied path or pixel sequence with the selected line style.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="path">The path or pixel sequence to render.</param>
    /// <param name="lineStyle">The stroke configuration; rendering is skipped when it cannot be rendered.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void DrawPath(SKCanvas canvas, Paint paint, PixelPath path, LineStyle lineStyle) => DrawPath(canvas, paint, path.Pixels, lineStyle);

    /// <summary>Strokes the supplied path or pixel sequence with the selected line style.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="path">The path or pixel sequence to render.</param>
    /// <param name="lineStyle">The stroke configuration; rendering is skipped when it cannot be rendered.</param>
    /// <param name="text">The text to draw.</param>
    /// <param name="labelStyle">The text style; the label is omitted when it is not visible.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void DrawPath(SKCanvas canvas, Paint paint, PixelPath path, LineStyle lineStyle, string text, LabelStyle labelStyle) =>
        DrawPath(canvas, paint, path.Pixels, lineStyle, text, labelStyle);

    /// <summary>Strokes the supplied path or pixel sequence with the selected line style.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="path">The path or pixel sequence to render.</param>
    /// <param name="lineStyle">The stroke configuration; rendering is skipped when it cannot be rendered.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void DrawPath(SKCanvas canvas, Paint paint, SKPath path, LineStyle lineStyle) => DrawLines(canvas, paint, path, lineStyle);

    /// <summary>Fills the path using the supplied rectangle to configure the fill.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="pixels">The ordered points that define the connected geometry.</param>
    /// <param name="fillStyle">The fill configuration used for rendering.</param>
    /// <param name="rect">The rectangle defining the drawing area.</param>
    public static void FillPath(SKCanvas canvas, Paint paint, IEnumerable<Pixel> pixels, FillStyle fillStyle, PixelRect rect)
    {
        if (!fillStyle.CanBeRendered)
        {
            return;
        }

        var pixelArray = CopyPixels(pixels);
        if (pixelArray.Length == 0)
        {
            return;
        }

        using SKPathBuilder builder = new();
        builder.MoveTo(pixelArray[0].ToSKPoint());
        for (int i = 1; i < pixelArray.Length; i++)
        {
            var px = pixelArray[i];
            builder.LineTo(px.ToSKPoint());
        }

        using var path = builder.Detach();
        fillStyle.ApplyToPaint(paint, rect);
        canvas.DrawPath(path, paint.SKPaint);
    }

    /// <summary>Fills an existing path using its bounds to configure the fill.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="path">The path or pixel sequence to render.</param>
    /// <param name="fillStyle">The fill configuration used for rendering.</param>
    public static void FillPath(SKCanvas canvas, Paint paint, SKPath path, FillStyle fillStyle)
    {
        if (!fillStyle.CanBeRendered)
        {
            return;
        }

        fillStyle.ApplyToPaint(paint, path.GetRect().ToPixelRect());
        canvas.DrawPath(path, paint.SKPaint);
    }

    /// <summary>Fills an existing path using its bounds to configure the fill.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="path">The path or pixel sequence to render.</param>
    /// <param name="fillStyle">The fill configuration used for rendering.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void FillPath(SKCanvas canvas, Paint paint, PixelPath path, FillStyle fillStyle) => FillPath(canvas, paint, path.Pixels, fillStyle);

    /// <summary>Fills the path formed by ordered pixels, deriving its bounds for the fill.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="pixels">The ordered points that define the connected geometry.</param>
    /// <param name="fillStyle">The fill configuration used for rendering.</param>
    public static void FillPath(SKCanvas canvas, Paint paint, IEnumerable<Pixel> pixels, FillStyle fillStyle)
    {
        if (!fillStyle.IsVisible || fillStyle.Color == Colors.Transparent)
        {
            return;
        }

        var pixelArray = CopyPixels(pixels);
        if (pixelArray.Length == 0)
        {
            return;
        }

        var minimumX = pixelArray[0].X;
        var maximumX = pixelArray[0].X;
        var minimumY = pixelArray[0].Y;
        var maximumY = pixelArray[0].Y;

        using SKPathBuilder builder = new();
        builder.MoveTo(pixelArray[0].ToSKPoint());
        for (int i = 1; i < pixelArray.Length; i++)
        {
            var px = pixelArray[i];
            builder.LineTo(px.ToSKPoint());
            minimumX = Math.Min(minimumX, px.X);
            maximumX = Math.Max(maximumX, px.X);
            minimumY = Math.Min(minimumY, px.Y);
            maximumY = Math.Max(maximumY, px.Y);
        }

        using var path = builder.Detach();
        PixelRect rect = new(minimumX, maximumX, maximumY, minimumY);
        FillPath(canvas, paint, path, fillStyle, rect);
    }

    /// <summary>Fills the path using the supplied rectangle to configure the fill.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="path">The path or pixel sequence to render.</param>
    /// <param name="fillStyle">The fill configuration used for rendering.</param>
    /// <param name="rect">The rectangle defining the drawing area.</param>
    public static void FillPath(SKCanvas canvas, Paint paint, SKPath path, FillStyle fillStyle, PixelRect rect)
    {
        if (!AreaFillPaint.TryApply(paint, fillStyle, rect))
        {
            return;
        }

        canvas.DrawPath(path, paint.SKPaint);
    }

    /// <summary>Draws text along a path at the specified offsets.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="path">The path or pixel sequence to render.</param>
    /// <param name="text">The text to draw.</param>
    /// <param name="horizontalOffset">The horizontal offset along the path in pixels.</param>
    /// <param name="verticalOffset">The vertical offset from the path in pixels.</param>
    public static void DrawTextOnPath(SKCanvas canvas, Paint paint, SKPath path, string text, float horizontalOffset, float verticalOffset)
    {
        if (string.IsNullOrEmpty(text))
        {
            return;
        }

        canvas.DrawTextOnPath(text, path, horizontalOffset, verticalOffset, paint.SKTextAlign, paint.SKFont, paint.SKPaint);
    }

    /// <summary>Fills a rectangle when the fill style is visible.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="rect">The rectangle defining the drawing area.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="fillStyle">The fill configuration used for rendering.</param>
    public static void FillRectangle(SKCanvas canvas, PixelRect rect, Paint paint, FillStyle fillStyle)
    {
        if (!AreaFillPaint.TryApply(paint, fillStyle, rect))
        {
            return;
        }

        canvas.DrawRect(rect.ToSKRect(), paint.SKPaint);
    }

    /// <summary>Draws a rounded rectangle using the current paint settings.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="rect">The rectangle defining the drawing area.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="radiusX">The horizontal corner radius in pixels.</param>
    /// <param name="radiusY">The vertical corner radius in pixels.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void DrawRoundRectangle(SKCanvas canvas, PixelRect rect, Paint paint, float radiusX, float radiusY) =>
        canvas.DrawRoundRect(rect.ToSKRect(), radiusX, radiusY, paint.SKPaint);

    /// <summary>Strokes a rectangle when the line style can be rendered.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="rect">The rectangle defining the drawing area.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="lineStyle">The stroke configuration; rendering is skipped when it cannot be rendered.</param>
    public static void DrawRectangle(SKCanvas canvas, PixelRect rect, Paint paint, LineStyle lineStyle)
    {
        if (!LineStrokePaint.TryApply(canvas, paint, lineStyle))
        {
            return;
        }

        canvas.DrawRect(rect.ToSKRect(), paint.SKPaint);
    }

    /// <summary>Draws a rectangle, diagonals, and an optional point marker with a translucent fill.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="rect">The rectangle defining the drawing area.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static void DrawDebugRectangle(SKCanvas canvas, Paint paint, PixelRect rect) =>
        DrawDebugRectangle(canvas, paint, rect, null, null, DefaultLineWidth);

    /// <summary>Draws a rectangle, diagonals, and an optional point marker with a translucent fill.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="rect">The rectangle defining the drawing area.</param>
    /// <param name="point">The optional point marked inside the rectangle.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static void DrawDebugRectangle(SKCanvas canvas, Paint paint, PixelRect rect, Pixel? point) =>
        DrawDebugRectangle(canvas, paint, rect, point, null, DefaultLineWidth);

    /// <summary>Draws a rectangle, diagonals, and an optional point marker with a translucent fill.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="rect">The rectangle defining the drawing area.</param>
    /// <param name="point">The optional point marked inside the rectangle.</param>
    /// <param name="color">The optional stroke color; magenta is used when omitted.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static void DrawDebugRectangle(SKCanvas canvas, Paint paint, PixelRect rect, Pixel? point, Color? color) =>
        DrawDebugRectangle(canvas, paint, rect, point, color, DefaultLineWidth);

    /// <summary>Draws a rectangle, diagonals, and an optional point marker with a translucent fill.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="rect">The rectangle defining the drawing area.</param>
    /// <param name="point">The optional point marked inside the rectangle.</param>
    /// <param name="color">The optional stroke color; magenta is used when omitted.</param>
    /// <param name="lineWidth">The debug outline width in pixels.</param>
    public static void DrawDebugRectangle(SKCanvas canvas, Paint paint, PixelRect rect, Pixel? point, Color? color, float lineWidth)
    {
        point ??= Pixel.NaN;
        color ??= Colors.Magenta;

        paint.Color = color.Value;
        paint.IsStroke = true;
        paint.StrokeWidth = lineWidth;
        paint.IsAntialias = true;

        canvas.DrawRect(rect.ToSKRect(), paint.SKPaint);
        canvas.DrawLine(rect.BottomLeft.ToSKPoint(), rect.TopRight.ToSKPoint(), paint.SKPaint);
        canvas.DrawLine(rect.TopLeft.ToSKPoint(), rect.BottomRight.ToSKPoint(), paint.SKPaint);

        canvas.DrawCircle(point.Value.ToSKPoint(), DebugMarkerRadius, paint.SKPaint);

        paint.IsStroke = false;
        paint.Color = paint.Color.WithAlpha(DebugFillAlpha);
        canvas.DrawRect(rect.ToSKRect(), paint.SKPaint);
    }

    /// <summary>Strokes a circle when its line style can be rendered.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="center">The center point of the circle.</param>
    /// <param name="radius">The circle radius in pixels.</param>
    /// <param name="lineStyle">The stroke configuration; rendering is skipped when it cannot be rendered.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    public static void DrawCircle(SKCanvas canvas, Pixel center, float radius, LineStyle lineStyle, Paint paint)
    {
        if (!LineStrokePaint.TryApply(canvas, paint, lineStyle))
        {
            return;
        }

        canvas.DrawCircle(center.ToSKPoint(), radius, paint.SKPaint);
    }

    /// <summary>Fills a circle when the fill style is visible.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="center">The center point of the circle.</param>
    /// <param name="radius">The circle radius in pixels.</param>
    /// <param name="fillStyle">The fill configuration used for rendering.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    public static void FillCircle(SKCanvas canvas, Pixel center, float radius, FillStyle fillStyle, Paint paint)
    {
        if (!fillStyle.IsVisible)
        {
            return;
        }

        if (fillStyle.Color == Colors.Transparent)
        {
            return;
        }

        PixelRect rect = new(center, radius);
        fillStyle.ApplyToPaint(paint, rect);
        canvas.DrawCircle(center.ToSKPoint(), radius, paint.SKPaint);
    }

    /// <summary>Strokes an oval when the line style can be rendered.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="lineStyle">The stroke configuration; rendering is skipped when it cannot be rendered.</param>
    /// <param name="rect">The rectangle defining the drawing area.</param>
    public static void DrawOval(SKCanvas canvas, Paint paint, LineStyle lineStyle, PixelRect rect)
    {
        if (!LineStrokePaint.TryApply(canvas, paint, lineStyle))
        {
            return;
        }

        canvas.DrawOval(rect.ToSKRect(), paint.SKPaint);
    }

    /// <summary>Fills an oval when the fill style is visible.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="fillStyle">The fill configuration used for rendering.</param>
    /// <param name="rect">The rectangle defining the drawing area.</param>
    public static void FillOval(SKCanvas canvas, Paint paint, FillStyle fillStyle, PixelRect rect)
    {
        if (!AreaFillPaint.TryApply(paint, fillStyle, rect))
        {
            return;
        }

        canvas.DrawOval(rect.ToSKRect(), paint.SKPaint);
    }

    /// <summary>Draws an open arc using the supplied start and sweep angles in degrees.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="lineStyle">The stroke configuration; rendering is skipped when it cannot be rendered.</param>
    /// <param name="rect">The rectangle defining the drawing area.</param>
    /// <param name="startAngle">The starting angle in degrees.</param>
    /// <param name="sweepAngle">The angular sweep in degrees.</param>
    public static void DrawArc(SKCanvas canvas, Paint paint, LineStyle lineStyle, PixelRect rect, float startAngle, float sweepAngle)
    {
        if (!LineStrokePaint.TryApply(canvas, paint, lineStyle))
        {
            return;
        }

        canvas.DrawArc(rect.ToSKRect(), startAngle, sweepAngle, false, paint.SKPaint);
    }

    /// <summary>Draws an arc whose angles are corrected for the ellipse aspect ratio.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="lineStyle">The stroke configuration; rendering is skipped when it cannot be rendered.</param>
    /// <param name="rect">The rectangle defining the drawing area.</param>
    /// <param name="startAngle">The starting angle in degrees.</param>
    /// <param name="sweepAngle">The angular sweep in degrees.</param>
    public static void DrawEllipticalArc(SKCanvas canvas, Paint paint, LineStyle lineStyle, PixelRect rect, float startAngle, float sweepAngle)
    {
        if (!lineStyle.CanBeRendered)
        {
            return;
        }

        var corrected = CorrectEllipseAngle(Angle.FromDegrees(startAngle), Angle.FromDegrees(sweepAngle), rect);
        DrawArc(canvas, paint, lineStyle, rect, (float)corrected.Start.Degrees, (float)corrected.Sweep.Degrees);
    }

    /// <summary>Strokes the region between outer and inner ellipses over an angular sweep.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="lineStyle">The stroke configuration; rendering is skipped when it cannot be rendered.</param>
    /// <param name="rect">The rectangle defining the drawing area.</param>
    /// <param name="innerRect">The rectangle defining the inner ellipse.</param>
    /// <param name="startAngle">The starting angle in degrees.</param>
    /// <param name="sweepAngle">The angular sweep in degrees.</param>
    public static void DrawAnnularSector(
        SKCanvas canvas,
        Paint paint,
        LineStyle lineStyle,
        PixelRect rect,
        PixelRect innerRect,
        float startAngle,
        float sweepAngle)
    {
        if (!LineStrokePaint.TryApply(canvas, paint, lineStyle))
        {
            return;
        }

        using var path = GetEllipticalAnnularSector(rect, innerRect, startAngle, sweepAngle);
        canvas.DrawPath(path, paint.SKPaint);
    }

    /// <summary>Fills the region between outer and inner ellipses over an angular sweep.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="fillStyle">The fill configuration used for rendering.</param>
    /// <param name="rect">The rectangle defining the drawing area.</param>
    /// <param name="innerRect">The rectangle defining the inner ellipse.</param>
    /// <param name="startAngle">The starting angle in degrees.</param>
    /// <param name="sweepAngle">The angular sweep in degrees.</param>
    public static void FillAnnularSector(SKCanvas canvas, Paint paint, FillStyle fillStyle, PixelRect rect, PixelRect innerRect, float startAngle, float sweepAngle)
    {
        if (!AreaFillPaint.TryApply(paint, fillStyle, rect))
        {
            return;
        }

        using var path = GetEllipticalAnnularSector(rect, innerRect, startAngle, sweepAngle);
        canvas.DrawPath(path, paint.SKPaint);
    }

    /// <summary>Strokes the outer and inner boundaries of an elliptical annulus.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="lineStyle">The stroke configuration; rendering is skipped when it cannot be rendered.</param>
    /// <param name="outerRect">The rectangle defining the outer ellipse.</param>
    /// <param name="innerRect">The rectangle defining the inner ellipse.</param>
    public static void DrawEllipticalAnnulus(SKCanvas canvas, Paint paint, LineStyle lineStyle, PixelRect outerRect, PixelRect innerRect)
    {
        if (!LineStrokePaint.TryApply(canvas, paint, lineStyle))
        {
            return;
        }

        canvas.DrawOval(outerRect.ToSKRect(), paint.SKPaint);
        canvas.DrawOval(innerRect.ToSKRect(), paint.SKPaint);
    }

    /// <summary>Fills an elliptical ring by subtracting its inner oval from the outer oval.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="fillStyle">The fill configuration used for rendering.</param>
    /// <param name="outerRect">The rectangle defining the outer ellipse.</param>
    /// <param name="innerRect">The rectangle defining the inner ellipse.</param>
    public static void FillEllipticalAnnulus(SKCanvas canvas, Paint paint, FillStyle fillStyle, PixelRect outerRect, PixelRect innerRect)
    {
        if (!fillStyle.IsVisible)
        {
            return;
        }

        if (fillStyle.Color == Colors.Transparent)
        {
            return;
        }

        CanvasState canvasState = new(canvas);
        canvasState.Save();
        fillStyle.ApplyToPaint(paint, outerRect);

        using SKPathBuilder builder = new() { FillType = SKPathFillType.EvenOdd };
        builder.AddOval(outerRect.ToSKRect());
        builder.AddOval(innerRect.ToSKRect());
        using var path = builder.Detach();

        canvas.DrawPath(path, paint.SKPaint);

        canvasState.Restore();
    }

    /// <summary>Draws a pie-shaped arc with angles corrected for the ellipse aspect ratio.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="lineStyle">The stroke configuration; rendering is skipped when it cannot be rendered.</param>
    /// <param name="rect">The rectangle defining the drawing area.</param>
    /// <param name="startAngle">The starting angle in degrees.</param>
    /// <param name="sweepAngle">The angular sweep in degrees.</param>
    public static void DrawSector(SKCanvas canvas, Paint paint, LineStyle lineStyle, PixelRect rect, float startAngle, float sweepAngle)
    {
        if (LineStrokePaint.TryApply(canvas, paint, lineStyle))
        {
            DrawArcSector(canvas, paint, rect, startAngle, sweepAngle);
        }
    }

    /// <summary>Fills a pie-shaped region with angles corrected for the ellipse aspect ratio.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="fillStyle">The fill configuration used for rendering.</param>
    /// <param name="rect">The rectangle defining the drawing area.</param>
    /// <param name="startAngle">The starting angle in degrees.</param>
    /// <param name="sweepAngle">The angular sweep in degrees.</param>
    public static void FillSector(SKCanvas canvas, Paint paint, FillStyle fillStyle, PixelRect rect, float startAngle, float sweepAngle)
    {
        if (AreaFillPaint.TryApply(paint, fillStyle, rect))
        {
            DrawArcSector(canvas, paint, rect, startAngle, sweepAngle);
        }
    }

    /// <summary>Renders one marker when the marker style is visible.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="pixel">The pixel position at which to render the marker.</param>
    /// <param name="style">The marker configuration; rendering is skipped when it is not visible.</param>
    public static void DrawMarker(SKCanvas canvas, Paint paint, Pixel pixel, MarkerStyle style)
    {
        if (!style.IsVisible)
        {
            return;
        }

        var marker = style.CustomRenderer ?? style.Shape.CreateMarker();

        marker.Render(canvas, paint, pixel, style.Size, style);
    }

    /// <summary>Renders a marker at each supplied pixel when the marker style is visible.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="pixels">The ordered points that define the connected geometry.</param>
    /// <param name="style">The marker configuration; rendering is skipped when it is not visible.</param>
    public static void DrawMarkers(SKCanvas canvas, Paint paint, IEnumerable<Pixel> pixels, MarkerStyle style)
    {
        if (!style.IsVisible || (style.Shape == MarkerShape.None && style.CustomRenderer is null))
        {
            return;
        }

        var marker = style.CustomRenderer ?? style.Shape.CreateMarker();

        foreach (var pixel in pixels)
        {
            marker.Render(canvas, paint, pixel, style.Size, style);
        }
    }

    /// <summary>Renders markers for the ordered pixels, assigning a colormap color to each index.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="pixels">The ordered points that define the connected geometry.</param>
    /// <param name="style">The marker configuration; rendering is skipped when it is not visible.</param>
    /// <param name="colormap">The color map used to assign a color to each marker index.</param>
    public static void DrawMarkers(SKCanvas canvas, Paint paint, IReadOnlyList<Pixel> pixels, MarkerStyle style, IColormap colormap)
    {
        if (!style.IsVisible || (style.Shape == MarkerShape.None && style.CustomRenderer is null))
        {
            return;
        }

        var marker = style.CustomRenderer ?? style.Shape.CreateMarker();
        var fillColor = style.FillColor;
        var lineColor = style.LineColor;
        try
        {
            for (int i = 0; i < pixels.Count; i++)
            {
                style.MarkerColor = colormap.GetColor(i, pixels.Count);
                marker.Render(canvas, paint, pixels[i], style.Size, style);
            }
        }
        finally
        {
            style.FillColor = fillColor;
            style.LineColor = lineColor;
        }
    }

    /// <summary>Creates a bitmap containing ARGB pixel values.</summary>
    /// <param name="argbs">The ARGB pixel values, whose colors are not multiplied by their alpha.</param>
    /// <param name="width">The bitmap width.</param>
    /// <param name="height">The bitmap height.</param>
    /// <returns>The bitmap containing the supplied pixels.</returns>
    /// <exception cref="ArgumentNullException">There are no pixel values.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The width or height is negative.</exception>
    /// <exception cref="ArgumentException">The pixel values are too few to fill the bitmap.</exception>
    public static SKBitmap BitmapFromArgbs(uint[] argbs, int width, int height)
    {
        ArgumentExceptionHelper.ThrowIfNull(argbs);
        ArgumentOutOfRangeExceptionHelper.ThrowIfNegative(width);
        ArgumentOutOfRangeExceptionHelper.ThrowIfNegative(height);

        // Skia reads width times height values from the pinned array without knowing its length.
        if ((long)width * height > argbs.Length)
        {
            throw new ArgumentException("The pixel values are too few to fill a bitmap of this size.", nameof(argbs));
        }

        var handle = GCHandle.Alloc(argbs, GCHandleType.Pinned);

        // We need to specify a colour type for platforms where BGRA is not the default
        // BGRA is the SKia name for ARGB, the ambiguity in naming comes from endianness
        var imageInfo = new SKImageInfo(width, height, SKColorType.Bgra8888, SKAlphaType.Unpremul);
        var bmp = new SKBitmap();
        _ = bmp.InstallPixels(
            info: imageInfo,
            pixels: handle.AddrOfPinnedObject(),
            rowBytes: imageInfo.RowBytes,
            releaseProc: (_, _) => handle.Free());

        return bmp;
    }

    /// <summary>Creates a color filter that maps gray values between two colors.</summary>
    /// <param name="foreground">The foreground color.</param>
    /// <returns>The SkiaSharp color filter.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static SKColorFilter GetMaskColorFilter(Color foreground) =>
        GetMaskColorFilter(foreground, null);

    /// <summary>Creates a color filter that maps gray values between two colors.</summary>
    /// <param name="foreground">The foreground color.</param>
    /// <param name="background">The optional background color.</param>
    /// <returns>The SkiaSharp color filter.</returns>
    public static SKColorFilter GetMaskColorFilter(Color foreground, Color? background)
    {
        // This function and the math is explained here: https://bclehmann.github.io/2022/11/06/UnmaskingWithSKColorFilter.html
        background ??= Colors.Black;

        float redDifference = foreground.Red - background.Value.Red;
        float greenDifference = foreground.Green - background.Value.Green;
        float blueDifference = foreground.Blue - background.Value.Blue;
        float alphaDifference = foreground.Alpha - background.Value.Alpha;

        // See https://learn.microsoft.com/en-us/xamarin/xamarin-forms/user-interface/graphics/skiasharp/effects/color-filters
        // for an explanation of this matrix
        // Essentially, this matrix maps all gray colors to a line from `background.Value` to `foreground`.
        // Black and white are at the extremes on this line,
        // so they get mapped to `background.Value` and `foreground` respectively
        var mat = new float[]
        {
                redDifference / ColorComponentMaximum, 0, 0, 0, background.Value.Red / ColorComponentMaximum,
                0, greenDifference / ColorComponentMaximum, 0, 0, background.Value.Green / ColorComponentMaximum,
                0, 0, blueDifference / ColorComponentMaximum, 0, background.Value.Blue / ColorComponentMaximum,
                alphaDifference / ColorComponentMaximum,
                0,
                0,
                0,
                background.Value.Alpha / ColorComponentMaximum,
            };

        return SKColorFilter.CreateColorMatrix(mat);
    }

    /// <summary>Creates an RGBA premultiplied surface.</summary>
    /// <param name="width">The surface width.</param>
    /// <param name="height">The surface height.</param>
    /// <returns>The newly created SkiaSharp surface.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SKSurface CreateSurface(int width, int height) => CreateSurface(width, height, null);

    /// <summary>Creates a drawing surface of a size, within limits of its own.</summary>
    /// <param name="width">The width in pixels.</param>
    /// <param name="height">The height in pixels.</param>
    /// <param name="limits">The limits, or <see langword="null"/> to follow <see cref="PlotResourceLimits.Default"/>.</param>
    /// <returns>The surface.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The surface would have too many pixels.</exception>
    public static SKSurface CreateSurface(int width, int height, PlotResourceLimits? limits)
    {
        (limits ?? PlotResourceLimits.Default).ThrowIfTooManyPixels(width, height, nameof(width));
        SKImageInfo imageInfo = new(
            width: width,
            height: height,
            colorType: SKColorType.Rgba8888,
            alphaType: SKAlphaType.Premul);

        return Surfaces.Create(imageInfo);
    }

    /// <summary>Encodes the surface as a PNG file at the specified path.</summary>
    /// <param name="surface">The surface used by the drawing operation.</param>
    /// <param name="filename">The destination file path.</param>
    public static void SavePng(SKSurface surface, string filename)
    {
        using Image image = new(surface);
        _ = image.SavePng(filename);
    }

    /// <summary>Draws the bitmap into the target rectangle using the paint sampling and alpha settings.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="image">The image source to draw.</param>
    /// <param name="target">The destination rectangle for the image.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    public static void DrawImage(SKCanvas canvas, SKBitmap image, PixelRect target, Paint paint)
    {
        paint.Color = Colors.Black; // must be solid or image is semitransparent
        using Image img = new(image);
        DrawImage(canvas, img, target, paint);
    }

    /// <summary>Draws the Skia image into the target rectangle using the paint sampling and alpha settings.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="image">The image source to draw.</param>
    /// <param name="target">The destination rectangle for the image.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    public static void DrawImage(SKCanvas canvas, SKImage image, PixelRect target, Paint paint)
    {
        paint.Color = Colors.Black; // must be solid or image is semitransparent
        canvas.DrawImage(image, target.ToSKRect(), paint.SKSamplingOptions, paint.SKPaint);
    }

    /// <summary>Draws the image wrapper into the target rectangle using the paint sampling and alpha settings.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="image">The image source to draw.</param>
    /// <param name="target">The destination rectangle for the image.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    public static void DrawImage(SKCanvas canvas, Image image, PixelRect target, Paint paint)
    {
        paint.Color = Colors.Black; // must be solid or image is semitransparent
        canvas.DrawImage(image.SKImage, target.ToSKRect(), paint.SKSamplingOptions, paint.SKPaint);
    }

    /// <summary>Draws text with the paint font and alignment at the supplied baseline position.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="text">The text to draw.</param>
    /// <param name="px">The text baseline position.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void DrawText(SKCanvas canvas, string text, Pixel px, Paint paint) =>
        canvas.DrawText(text, px.X, px.Y, paint.SKTextAlign, paint.SKFont, paint.SKPaint);

    /// <summary>Shapes and draws text with the supplied shaper and paint settings.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="shaper">The text shaper used to shape glyph runs.</param>
    /// <param name="text">The text to draw.</param>
    /// <param name="px">The text baseline position.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void DrawShapedText(SKCanvas canvas, SKShaper shaper, string text, Pixel px, Paint paint) =>
        canvas.DrawShapedText(shaper, text, px.X, px.Y, paint.SKTextAlign, paint.SKFont, paint.SKPaint);

    /// <summary>Strokes ordered points with a path builder that the caller can use again for its next line.</summary>
    /// <param name="canvas">The canvas that receives the drawing operation.</param>
    /// <param name="paint">The mutable paint whose Skia settings are used for rendering.</param>
    /// <param name="pixels">The ordered points that define the connected geometry.</param>
    /// <param name="lineStyle">The stroke configuration; rendering is skipped when it cannot be rendered.</param>
    /// <param name="builder">The empty path builder, which is empty again afterwards.</param>
    /// <param name="close">true to connect the final point to the first point; otherwise, false.</param>
    internal static void StrokePixels(SKCanvas canvas, Paint paint, Pixel[] pixels, LineStyle lineStyle, SKPathBuilder builder, bool close)
    {
        if (!lineStyle.CanBeRendered || pixels.Length == 0)
        {
            return;
        }

        builder.MoveTo(pixels[0].ToSKPoint());
        for (int i = 1; i < pixels.Length; i++)
        {
            builder.LineTo(pixels[i].ToSKPoint());
        }

        if (close)
        {
            builder.LineTo(pixels[0].ToSKPoint());
        }

        using var path = builder.Detach();
        DrawPath(canvas, paint, path, lineStyle);
    }

    /// <summary>Corrects ellipse angles for the supplied rectangle.</summary>
    /// <param name="startAngle">The starting angle.</param>
    /// <param name="sweepAngle">The sweep angle.</param>
    /// <param name="rect">The ellipse rectangle.</param>
    /// <returns>The corrected start and sweep angles.</returns>
    private static ArcAngles CorrectEllipseAngle(Angle startAngle, Angle sweepAngle, PixelRect rect)
    {
        Angle Correct(Angle angle)
        {
            // Calculate the coordinates on the circle
            var x = Math.Cos(angle.Radians);
            var y = Math.Sin(angle.Radians);

            // Map back to the ellipse and use atan2 to calculate the corrected angle
            var correctAngle =
                Angle.FromRadians(Math.Atan2(y * rect.Width, x * rect.Height));

            // Atan2 drops full turns. The correction is less than a quarter turn, so the nearest number of turns is the right one.
            var turns = Math.Round((angle.Degrees - correctAngle.Degrees) / FullCircleDegrees);
            return Angle.FromDegrees(correctAngle.Degrees + (turns * FullCircleDegrees));
        }

        var start = startAngle;
        var end = start + sweepAngle;
        var correctedStart = Correct(start);
        var correctedEnd = Correct(end);
        return new(correctedStart, correctedEnd - correctedStart);
    }

    /// <summary>Creates the path for an elliptical annular sector.</summary>
    /// <param name="outerRect">The outer ellipse rectangle.</param>
    /// <param name="innerRect">The inner ellipse rectangle.</param>
    /// <param name="startAngle">The starting angle.</param>
    /// <param name="sweepAngle">The sweep angle.</param>
    /// <returns>The sector path.</returns>
    private static SKPath GetEllipticalAnnularSector(PixelRect outerRect, PixelRect innerRect, float startAngle, float sweepAngle)
    {
        // An arc of a full turn is empty, so a whole ring is made from two ovals.
        if (Math.Abs(sweepAngle) >= FullCircleDegrees)
        {
            using SKPathBuilder ring = new() { FillType = SKPathFillType.EvenOdd };
            ring.AddOval(outerRect.ToSKRect());
            ring.AddOval(innerRect.ToSKRect());
            return ring.Detach();
        }

        var corrected = CorrectEllipseAngle(Angle.FromDegrees(startAngle), Angle.FromDegrees(sweepAngle), outerRect);
        var start = (float)corrected.Start.Degrees;
        var sweep = (float)corrected.Sweep.Degrees;

        static SKPoint GetPointOnEllipse(double centerX, double centerY, double a, double b, Angle theta)
        {
            var x = centerX + (a * Math.Cos(theta.Radians));
            var y = centerY + (b * Math.Sin(theta.Radians));
            return new((float)x, (float)y);
        }

        var innerArcEndPoint = GetPointOnEllipse(
            innerRect.Center.X,
            innerRect.Center.Y,
            innerRect.Width / RadiusDivisor,
            innerRect.Height / RadiusDivisor,
            corrected.Start + corrected.Sweep);

        var outerArcStartPoint = GetPointOnEllipse(
            outerRect.Center.X,
            outerRect.Center.Y,
            outerRect.Width / RadiusDivisor,
            outerRect.Height / RadiusDivisor,
            corrected.Start);

        using SKPathBuilder builder = new();
        builder.MoveTo(outerArcStartPoint);
        builder.ArcTo(outerRect.ToSKRect(), start, sweep, false);
        builder.LineTo(innerArcEndPoint);
        builder.ArcTo(innerRect.ToSKRect(), start + sweep, -sweep, false);
        builder.LineTo(outerArcStartPoint);
        builder.Close();
        return builder.Detach();
    }

    /// <summary>Copies a pixel sequence to an array, reusing an existing array when possible.</summary>
    /// <param name="pixels">The pixel sequence to copy.</param>
    /// <returns>An array containing the supplied pixels.</returns>
    private static Pixel[] CopyPixels(IEnumerable<Pixel> pixels) =>
        pixels is Pixel[] pixelArray ? pixelArray : [.. pixels];

    /// <summary>Draws a wedge of an ellipse with a paint that is ready, correcting its angles for the shape.</summary>
    /// <param name="canvas">The canvas.</param>
    /// <param name="paint">The paint.</param>
    /// <param name="rect">The rectangle holding the ellipse.</param>
    /// <param name="startAngle">The angle the wedge starts at, in degrees.</param>
    /// <param name="sweepAngle">The angle the wedge covers, in degrees.</param>
    private static void DrawArcSector(SKCanvas canvas, Paint paint, PixelRect rect, float startAngle, float sweepAngle)
    {
        var corrected = CorrectEllipseAngle(Angle.FromDegrees(startAngle), Angle.FromDegrees(sweepAngle), rect);
        canvas.DrawArc(rect.ToSKRect(), (float)corrected.Start.Degrees, (float)corrected.Sweep.Degrees, true, paint.SKPaint);
    }
}
