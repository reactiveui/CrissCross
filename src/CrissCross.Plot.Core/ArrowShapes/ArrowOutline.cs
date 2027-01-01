// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.ArrowShapes;

/// <summary>Draws an arrow outline that is described with its tip at the origin.</summary>
internal static class ArrowOutline
{
    /// <summary>The rotation applied to align the outline with its line.</summary>
    private const float QuarterTurnDegrees = 90F;

    /// <summary>Moves an outline to the end of a line, turns it along the line, then fills and strokes it.</summary>
    /// <param name="rp">The render pack providing the canvas and paint.</param>
    /// <param name="pixelLine">The line whose second end is the tip of the arrow.</param>
    /// <param name="arrowStyle">The fill and line styles of the arrow.</param>
    /// <param name="pixels">The corners of the outline, with the tip at the origin and the base to the right.</param>
    internal static void DrawAtTip(RenderPack rp, PixelLine pixelLine, ArrowStyle arrowStyle, ReadOnlySpan<Pixel> pixels)
    {
        using var path = PathStrategies.Straight.CreatePath(pixels);
        rp.CanvasState.Save();
        rp.CanvasState.Translate(pixelLine.Pixel2);
        rp.CanvasState.RotateDegrees(pixelLine.AngleDegrees + QuarterTurnDegrees);

        Drawing.FillPath(rp.Canvas, rp.Paint, path, arrowStyle.FillStyle, path.Bounds.ToPixelRect());
        Drawing.DrawLines(rp.Canvas, rp.Paint, path, arrowStyle.LineStyle);

        rp.CanvasState.Restore();
    }
}
