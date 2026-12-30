// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Markers;

/// <summary>Draws the markers that are built from straight lines, alone or with a shape on them.</summary>
internal static class LineMarkerDrawing
{
    /// <summary>The divisor used to calculate half of a size.</summary>
    private const float HalfDivisor = 2F;

    /// <summary>The divisor used to calculate the radius of a circle on a line from the marker size.</summary>
    private const float CircleRadiusDivisor = 4F;

    /// <summary>The fraction of the marker size used for the height of a triangle on a line.</summary>
    private const float TriangleHeightFraction = 0.8F;

    /// <summary>The fraction of the marker size used for the width of a triangle on a line.</summary>
    private const float TriangleWidthFraction = 0.5F;

    /// <summary>Draws a horizontal and a vertical line that cross at the center.</summary>
    /// <param name="canvas">The canvas to draw on.</param>
    /// <param name="paint">The paint used for drawing.</param>
    /// <param name="center">Where the lines cross.</param>
    /// <param name="offset">The distance from the center to each end.</param>
    /// <param name="lineStyle">The style of the lines.</param>
    internal static void DrawPlus(SKCanvas canvas, Paint paint, Pixel center, float offset, LineStyle lineStyle)
    {
        using SKPathBuilder builder = new();
        builder.MoveTo(center.X + offset, center.Y);
        builder.LineTo(center.X - offset, center.Y);
        builder.MoveTo(center.X, center.Y + offset);
        builder.LineTo(center.X, center.Y - offset);

        using var path = builder.Detach();
        Drawing.DrawPath(canvas, paint, path, lineStyle);
    }

    /// <summary>Draws a horizontal line with a circle on one of its ends.</summary>
    /// <param name="canvas">The canvas to draw on.</param>
    /// <param name="paint">The paint used for drawing.</param>
    /// <param name="center">The middle of the line.</param>
    /// <param name="size">The marker size in pixels.</param>
    /// <param name="markerStyle">The style of the line and the circle.</param>
    /// <param name="circleOnRight">Whether the circle is on the right end instead of the left.</param>
    internal static void DrawCircleOnLine(SKCanvas canvas, Paint paint, Pixel center, float size, MarkerStyle markerStyle, bool circleOnRight)
    {
        var radius = size / HalfDivisor;
        DrawHorizontalLine(canvas, paint, center, radius, markerStyle.LineStyle);

        var circleCenter = circleOnRight ? center.MovedRight(radius) : center.MovedLeft(radius);
        var circleRadius = size / CircleRadiusDivisor;
        Drawing.FillCircle(canvas, circleCenter, circleRadius, markerStyle.FillStyle, paint);
        Drawing.DrawCircle(canvas, circleCenter, circleRadius, markerStyle.OutlineStyle, paint);
    }

    /// <summary>Draws a horizontal line with a triangle at one of its ends, pointing toward the other end.</summary>
    /// <param name="canvas">The canvas to draw on.</param>
    /// <param name="paint">The paint used for drawing.</param>
    /// <param name="center">The middle of the line.</param>
    /// <param name="size">The marker size in pixels.</param>
    /// <param name="markerStyle">The style of the line and the triangle.</param>
    /// <param name="triangleOnRight">Whether the triangle is at the right end instead of the left.</param>
    internal static void DrawTriangleOnLine(SKCanvas canvas, Paint paint, Pixel center, float size, MarkerStyle markerStyle, bool triangleOnRight)
    {
        var halfWidth = size / HalfDivisor;
        DrawHorizontalLine(canvas, paint, center, halfWidth, markerStyle.LineStyle);

        var triangleHeight = size * TriangleHeightFraction;
        var triangleWidth = size * TriangleWidthFraction;
        var distance = halfWidth - (triangleWidth / HalfDivisor);
        var centerOfTriangle = triangleOnRight ? center.MovedRight(distance) : center.MovedLeft(distance);

        var left = centerOfTriangle.X - (triangleWidth / HalfDivisor);
        var right = centerOfTriangle.X + (triangleWidth / HalfDivisor);
        var top = centerOfTriangle.Y - (triangleHeight / HalfDivisor);
        var bottom = centerOfTriangle.Y + (triangleHeight / HalfDivisor);

        var baseX = triangleOnRight ? right : left;
        var tipX = triangleOnRight ? left : right;
        SKPoint[] points = [new(baseX, top), new(tipX, centerOfTriangle.Y), new(baseX, bottom)];

        using SKPathBuilder builder = new();
        builder.AddPoly(points);
        using var path = builder.Detach();

        PixelRect rect = new(left, right, bottom, top);
        Drawing.FillPath(canvas, paint, path, markerStyle.FillStyle, rect);
        Drawing.DrawPath(canvas, paint, path, markerStyle.OutlineStyle);
    }

    /// <summary>Draws a horizontal line through the center.</summary>
    /// <param name="canvas">The canvas to draw on.</param>
    /// <param name="paint">The paint used for drawing.</param>
    /// <param name="center">The middle of the line.</param>
    /// <param name="halfWidth">The distance from the center to each end.</param>
    /// <param name="lineStyle">The style of the line.</param>
    internal static void DrawHorizontalLine(SKCanvas canvas, Paint paint, Pixel center, float halfWidth, LineStyle lineStyle)
    {
        using SKPathBuilder builder = new();
        builder.MoveTo(center.X + halfWidth, center.Y);
        builder.LineTo(center.X - halfWidth, center.Y);
        using var path = builder.Detach();
        Drawing.DrawPath(canvas, paint, path, lineStyle);
    }
}
