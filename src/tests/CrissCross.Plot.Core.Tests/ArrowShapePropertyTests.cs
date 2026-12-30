// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>ArrowShape</c>.</summary>
public sealed class ArrowShapePropertyTests
{
    /// <summary>The side of the picture.</summary>
    private const int Side = 200;

    /// <summary>The middle of the picture, where the tip is.</summary>
    private const int Middle = Side / 2;

    /// <summary>The distance from the tail to the tip.</summary>
    private const int Length = 60;

    /// <summary>The room past the tip that a line and its smoothing may use.</summary>
    private const int Margin = 12;

    /// <summary>Checks an arrow in any of four directions paints behind its tip and nothing well beyond it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Shapes_StopAtTheTip()
    {
        var shapes = PublicTypes.AllArrowShapes();

        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, shapes.Length - 1], Gen.Int[0, 1 + 1 + 1], Drawn.Of), input =>
        {
            var (which, turn) = input;
            var (dx, dy) = (Drawn<int, int>[])[new(1, 0), new(0, 1), new(-1, 0), new(0, -1)] is var ways ? ways[turn] : default;
            using var plot = new Plot();
            using SKBitmap bitmap = new(Side, Side);
            using SKCanvas canvas = new(bitmap);
            using RenderPack pack = new(plot, new(0, Side, Side, 0), canvas);
            ArrowStyle style = new() { ArrowheadLength = Margin + Margin, ArrowheadAxisLength = Margin + Margin, ArrowheadWidth = Margin };
            style.LineStyle.Color = Colors.Black;
            style.LineStyle.Width = 1;
            style.FillStyle.Color = Colors.Black;
            PixelLine line = new(Middle - (dx * Length), Middle - (dy * Length), Middle, Middle);

            shapes[which].Render(pack, line, style);

            return Paints(bitmap, dx, dy)
                ? true
                : throw new InvalidOperationException($"{shapes[which].GetType().Name} toward {dx},{dy} does not stop at its tip");
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks there is paint behind the tip and none further than the margin beyond it.</summary>
    /// <param name="bitmap">The picture.</param>
    /// <param name="dx">The direction across.</param>
    /// <param name="dy">The direction down.</param>
    /// <returns>Whether so.</returns>
    private static bool Paints(SKBitmap bitmap, int dx, int dy)
    {
        var behind = false;
        for (var x = 0; x < Side; x++)
        {
            for (var y = 0; y < Side; y++)
            {
                if (bitmap.GetPixel(x, y).Alpha == 0)
                {
                    continue;
                }

                var past = ((x - Middle) * dx) + ((y - Middle) * dy);
                if (past > Margin)
                {
                    return false;
                }

                behind |= past < 0;
            }
        }

        return behind;
    }
}
