// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Markers;

/// <summary>Draws the markers built on an equilateral triangle that points up or down.</summary>
internal static class EquilateralTriangleMarker
{
    /// <summary>The divisor used to calculate the triangle's radius from its side length.</summary>
    private const double RadiusDivisor = 1.732D;

    /// <summary>The factor used to calculate the horizontal vertex offset.</summary>
    private const double HorizontalOffsetFactor = 0.866D;

    /// <summary>The divisor used to calculate half of the triangle's radius.</summary>
    private const float HalfDivisor = 2F;

    /// <summary>Draws a filled triangle and its outline.</summary>
    /// <param name="canvas">The canvas to draw on.</param>
    /// <param name="paint">The paint used for drawing.</param>
    /// <param name="center">The center of the triangle.</param>
    /// <param name="size">The length of each side in pixels.</param>
    /// <param name="markerStyle">The fill and outline styles.</param>
    /// <param name="direction">The screen direction of the lone vertex: -1 is up and 1 is down.</param>
    internal static void DrawFilled(SKCanvas canvas, Paint paint, Pixel center, float size, MarkerStyle markerStyle, float direction)
    {
        using var path = CreatePath(center, size, direction);
        PixelRect rect = new(center, GetRadius(size));
        Drawing.FillPath(canvas, paint, path, markerStyle.FillStyle, rect);
        Drawing.DrawPath(canvas, paint, path, markerStyle.OutlineStyle);
    }

    /// <summary>Draws only the sides of a triangle.</summary>
    /// <param name="canvas">The canvas to draw on.</param>
    /// <param name="paint">The paint used for drawing.</param>
    /// <param name="center">The center of the triangle.</param>
    /// <param name="size">The length of each side in pixels.</param>
    /// <param name="markerStyle">The style whose line is used.</param>
    /// <param name="direction">The screen direction of the lone vertex: -1 is up and 1 is down.</param>
    internal static void DrawOpen(SKCanvas canvas, Paint paint, Pixel center, float size, MarkerStyle markerStyle, float direction)
    {
        using var path = CreatePath(center, size, direction);
        Drawing.DrawPath(canvas, paint, path, markerStyle.LineStyle);
    }

    /// <summary>Draws the three lines from the center to the vertices of a triangle.</summary>
    /// <param name="canvas">The canvas to draw on.</param>
    /// <param name="paint">The paint used for drawing.</param>
    /// <param name="center">The center of the triangle.</param>
    /// <param name="size">The length of each side of the inscribing triangle in pixels.</param>
    /// <param name="markerStyle">The style whose line is used.</param>
    /// <param name="direction">The screen direction of the lone vertex: -1 is up and 1 is down.</param>
    internal static void DrawSpokes(SKCanvas canvas, Paint paint, Pixel center, float size, MarkerStyle markerStyle, float direction)
    {
        var radius = GetRadius(size);
        var horizontalOffset = GetHorizontalOffset(radius);
        var baseY = center.Y - (direction * (radius / HalfDivisor));

        using SKPathBuilder builder = new();

        // Lone vertex
        builder.MoveTo(center.X, center.Y);
        builder.LineTo(center.X, center.Y + (direction * radius));

        // Left vertex
        builder.MoveTo(center.X, center.Y);
        builder.LineTo(center.X - horizontalOffset, baseY);

        // Right vertex
        builder.MoveTo(center.X, center.Y);
        builder.LineTo(center.X + horizontalOffset, baseY);

        using var path = builder.Detach();
        Drawing.DrawPath(canvas, paint, path, markerStyle.LineStyle);
    }

    /// <summary>Gets the distance from the center of a triangle to its vertices.</summary>
    /// <param name="size">The length of each side.</param>
    /// <returns>The radius.</returns>
    internal static float GetRadius(float size) => (float)(size / RadiusDivisor); // size / sqrt(3)

    /// <summary>Creates the closed outline of a triangle.</summary>
    /// <param name="center">The center of the triangle.</param>
    /// <param name="size">The length of each side.</param>
    /// <param name="direction">The screen direction of the lone vertex: -1 is up and 1 is down.</param>
    /// <returns>A path that the caller disposes.</returns>
    internal static SKPath CreatePath(Pixel center, float size, float direction)
    {
        var radius = GetRadius(size);
        var horizontalOffset = GetHorizontalOffset(radius);
        var baseY = center.Y - (direction * (radius / HalfDivisor));

        SKPoint[] points =
        [
            new(center.X, center.Y + (direction * radius)),
            new(center.X + horizontalOffset, baseY),
            new(center.X - horizontalOffset, baseY)
        ];

        using SKPathBuilder builder = new();
        builder.AddPoly(points);
        return builder.Detach();
    }

    /// <summary>Gets the horizontal distance from the center to the vertices of the flat side.</summary>
    /// <param name="radius">The distance from the center to the vertices.</param>
    /// <returns>The horizontal offset.</returns>
    private static float GetHorizontalOffset(float radius) => (float)(radius * HorizontalOffsetFactor); // r * sqrt(3)/2
}
