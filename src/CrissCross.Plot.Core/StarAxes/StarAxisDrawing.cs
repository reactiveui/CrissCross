// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.StarAxes;

/// <summary>Draws the spokes of a star axis and sets up the canvas its rings are drawn in.</summary>
public static class StarAxisDrawing
{
    /// <summary>The number of half turns in a full turn.</summary>
    private const int FullTurnMultiplier = 2;

    /// <summary>Draws evenly spaced spokes around the origin.</summary>
    /// <param name="rp">The current render pack.</param>
    /// <param name="axes">The coordinate axes.</param>
    /// <param name="lineStyle">The style of the spokes.</param>
    /// <param name="spokeLength">The length of each spoke in pixels.</param>
    /// <param name="numSpokes">The number of spokes.</param>
    /// <param name="rotationDegrees">The rotation of the spokes.</param>
    public static void RenderSpokes(RenderPack rp, IAxes axes, LineStyle lineStyle, double spokeLength, int numSpokes, float rotationDegrees)
    {
        ArgumentExceptionHelper.ThrowIfNull(rp);
        ArgumentExceptionHelper.ThrowIfNull(axes);

        var sweepAngle = FullTurnMultiplier * Math.PI / numSpokes;
        var origin = axes.GetPixel(Coordinates.Origin);

        using SKAutoCanvasRestore restore = new(rp.Canvas);
        rp.Canvas.Translate(origin.X, origin.Y);
        rp.Canvas.RotateDegrees(rotationDegrees);

        for (var i = 0; i < numSpokes; i++)
        {
            var theta = (i * sweepAngle) + (sweepAngle / FullTurnMultiplier);
            var x = (float)(spokeLength * Math.Cos(theta));
            var y = (float)(spokeLength * Math.Sin(theta));
            Drawing.DrawLine(rp.Canvas, rp.Paint, new(0, 0, x, y), lineStyle);
        }
    }

    /// <summary>Draws the spokes, then moves and turns the canvas so that rings can be drawn around the origin.</summary>
    /// <param name="star">The star axis that draws its spokes.</param>
    /// <param name="rp">The current render pack.</param>
    /// <param name="axes">The coordinate axes.</param>
    /// <param name="maxSpokeLength">The spoke length as a share of the unit length.</param>
    /// <param name="numSpokes">The number of spokes.</param>
    /// <param name="rotationDegrees">The rotation of the axis.</param>
    /// <param name="maxRadius">The radius of the outer ring in pixels.</param>
    /// <returns>A scope that restores the canvas.</returns>
    public static SKAutoCanvasRestore OpenRingFrame(
        ISpokedStarAxis star,
        RenderPack rp,
        IAxes axes,
        double maxSpokeLength,
        int numSpokes,
        float rotationDegrees,
        out double maxRadius)
    {
        ArgumentExceptionHelper.ThrowIfNull(star);
        ArgumentExceptionHelper.ThrowIfNull(rp);
        ArgumentExceptionHelper.ThrowIfNull(axes);

        var origin = axes.GetPixel(Coordinates.Origin);
        var minX = Math.Abs(axes.GetPixelX(1) - origin.X);
        var minY = Math.Abs(axes.GetPixelY(1) - origin.Y);
        maxRadius = Math.Min(minX, minY) * maxSpokeLength;

        star.RenderSpokes(rp, axes, maxRadius, numSpokes, rotationDegrees);

        SKAutoCanvasRestore frame = new(rp.Canvas);
        rp.Canvas.Translate(origin.X, origin.Y);
        rp.Canvas.RotateDegrees(rotationDegrees);
        return frame;
    }
}
