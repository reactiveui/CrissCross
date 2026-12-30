// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks what arrow shapes and hatches paint.</summary>
internal static class ShapeChecks
{
    /// <summary>The side of the figure.</summary>
    private const int Side = 120;

    /// <summary>The shortest arrow.</summary>
    private const int Shortest = 30;

    /// <summary>The longest arrow.</summary>
    private const int Longest = 50;

    /// <summary>How far a shape can reach from its line.</summary>
    private const int Head = 40;

    /// <summary>Gets arrows from the middle of the figure in any direction.</summary>
    internal static Gen<PixelLine> Lines { get; } = Gen.Select(
        Gen.Int[Shortest, Longest],
        Gen.Int[0, MemberCases.FullTurn - 1],
        static (length, degrees) =>
        {
            var radians = degrees * Math.PI / (MemberCases.FullTurn / (1D + 1D));
            const float Middle = Side / (1F + 1F);
            return new PixelLine(Middle, Middle, Middle + (float)(length * Math.Cos(radians)), Middle + (float)(length * Math.Sin(radians)));
        });

    /// <summary>Checks a shape paints something, all of it near its line.</summary>
    /// <param name="line">The line from base to tip.</param>
    /// <param name="draw">Draws the shape.</param>
    /// <returns>Whether it does.</returns>
    internal static bool ArrowStaysByItsLine(PixelLine line, Action<RenderPack, PixelLine, ArrowStyle> draw)
    {
        ArrowStyle style = new() { LineColor = Colors.Black, LineWidth = 1, FillColor = Colors.Black };
        var painted = AxisDrawingChecks.Painted(pack => draw(pack, line, style));
        foreach (var point in painted)
        {
            if (DistanceFrom(line, point) > Head)
            {
                return false;
            }
        }

        return painted.Count > 0;
    }

    /// <summary>Checks a hatch is made of its two colors.</summary>
    /// <param name="shader">Makes the pattern.</param>
    /// <returns>Whether it is.</returns>
    internal static bool ShowsBothColors(Func<Color, Color, PixelRect, SKShader> shader)
    {
        using SKBitmap bitmap = new(Side, Side);
        using SKCanvas canvas = new(bitmap);
        using var pattern = shader(Colors.Blue, Colors.Red, new(0, Side, Side, 0));
        using SKPaint paint = new() { Shader = pattern };
        canvas.DrawRect(0, 0, Side, Side, paint);
        var background = false;
        var hatch = false;
        for (var x = 0; x < Side; x++)
        {
            for (var y = 0; y < Side; y++)
            {
                var color = bitmap.GetPixel(x, y);
                background |= color == Colors.Blue.ToSKColor();
                hatch |= color == Colors.Red.ToSKColor();
            }
        }

        return background && hatch;
    }

    /// <summary>Gets how far a point is from a line between two points.</summary>
    /// <param name="line">The line.</param>
    /// <param name="point">The point.</param>
    /// <returns>The distance.</returns>
    private static double DistanceFrom(in PixelLine line, Pixel point)
    {
        var alongX = line.Pixel2.X - line.Pixel1.X;
        var alongY = line.Pixel2.Y - line.Pixel1.Y;
        var share = Math.Clamp((((point.X - line.Pixel1.X) * alongX) + ((point.Y - line.Pixel1.Y) * alongY)) / ((alongX * alongX) + (alongY * alongY)), 0F, 1F);
        var across = point.X - line.Pixel1.X - (share * alongX);
        var up = point.Y - line.Pixel1.Y - (share * alongY);
        return Math.Sqrt((across * across) + (up * up));
    }
}
