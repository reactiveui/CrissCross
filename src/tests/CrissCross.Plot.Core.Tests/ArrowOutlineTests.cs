// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.ArrowShapes;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the drawing of an arrow outline at the tip of a line.</summary>
public sealed class ArrowOutlineTests
{
    /// <summary>The side of the picture.</summary>
    private const int Side = 100;

    /// <summary>The middle of the picture, where the tip is put.</summary>
    private const int Middle = Side / 2;

    /// <summary>The distance from the tip to the pixel looked at.</summary>
    private const int Probe = 12;

    /// <summary>The arrow lies back along the line it ends, whichever way the line runs.</summary>
    /// <param name="fromX">The side of the tip the line comes from, across.</param>
    /// <param name="fromY">The side of the tip the line comes from, down.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(-1, 0)]
    [Arguments(1, 0)]
    [Arguments(0, -1)]
    [Arguments(0, 1)]
    public async Task DrawAtTip_FillsBehindTheTip(int fromX, int fromY)
    {
        using var bitmap = Draw(fromX, fromY);

        using (Assert.Multiple())
        {
            await Assert.That(bitmap.GetPixel(Middle + (fromX * Probe), Middle + (fromY * Probe))).IsEqualTo(SKColors.Black);
            await Assert.That(bitmap.GetPixel(Middle - (fromX * Probe), Middle - (fromY * Probe))).IsEqualTo(SKColors.White);
        }
    }

    /// <summary>The canvas is left as it was found.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DrawAtTip_RestoresTheCanvas()
    {
        using var bitmap = new SKBitmap(Side, Side);
        using var canvas = new SKCanvas(bitmap);
        using var plot = new Plot();
        using var rp = new RenderPack(plot, new(0, Side, Side, 0), canvas);
        var before = canvas.TotalMatrix;
        Pixel[] pixels = [new(0, 0), new(Probe, Probe), new(Probe, -Probe)];

        ArrowOutline.DrawAtTip(rp, new(0, 0, Middle, Middle), new(), pixels);

        await Assert.That(canvas.TotalMatrix).IsEqualTo(before);
    }

    /// <summary>Draws a black arrow at the end of a line that arrives at the middle of a white picture.</summary>
    /// <param name="fromX">The side of the tip the line comes from, across.</param>
    /// <param name="fromY">The side of the tip the line comes from, down.</param>
    /// <returns>The picture.</returns>
    private static SKBitmap Draw(int fromX, int fromY)
    {
        const int Length = 24;
        const int HalfWidth = 6;
        var bitmap = new SKBitmap(Side, Side);
        using var canvas = new SKCanvas(bitmap);
        canvas.Clear(SKColors.White);
        using var plot = new Plot();
        using var rp = new RenderPack(plot, new(0, Side, Side, 0), canvas);
        var style = new ArrowStyle();
        style.FillStyle.Color = Colors.Black;
        style.LineStyle.Width = 1;
        Pixel[] pixels = [new(0, 0), new(Length, HalfWidth), new(Length, -HalfWidth), new(0, 0)];
        PixelLine line = new(Middle + (fromX * Length), Middle + (fromY * Length), Middle, Middle);

        ArrowOutline.DrawAtTip(rp, line, style, pixels);
        return bitmap;
    }
}
