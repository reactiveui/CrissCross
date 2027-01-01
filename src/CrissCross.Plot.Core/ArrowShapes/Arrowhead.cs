// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.ArrowShapes;

/// <summary>Draws a filled arrowhead at the end of a line.</summary>
public class Arrowhead : IArrowShape
{
    /// <summary>The divisor used to calculate half of the arrowhead width.</summary>
    private const float HalfDivisor = 2F;

    /// <summary>Renders this arrow shape for the specified line and style.</summary>
    /// <param name="rp">The render pack providing the canvas and paint.</param>
    /// <param name="pixelLine">The line that determines the arrow position and direction.</param>
    /// <param name="arrowStyle">The dimensions and drawing styles for the arrow.</param>
    public void Render(RenderPack rp, PixelLine pixelLine, ArrowStyle arrowStyle)
    {
        // origin is the tip, base extends to the right
        ReadOnlySpan<Pixel> pixels = [
            new(0, 0),
            new(arrowStyle.ArrowheadLength, arrowStyle.ArrowheadWidth / HalfDivisor),
            new(arrowStyle.ArrowheadAxisLength, 0),
            new(arrowStyle.ArrowheadAxisLength, 0),
            new(arrowStyle.ArrowheadLength, -arrowStyle.ArrowheadWidth / HalfDivisor),
            new(0, 0),
        ];

        ArrowOutline.DrawAtTip(rp, pixelLine, arrowStyle, pixels);
    }
}
