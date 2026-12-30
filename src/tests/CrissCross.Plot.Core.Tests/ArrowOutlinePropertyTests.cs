// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.ArrowShapes;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks that an arrow outline is moved to the tip of its line and turned along it.</summary>
public sealed class ArrowOutlinePropertyTests
{
    /// <summary>The degrees in half a turn.</summary>
    private const double HalfTurn = 180;

    /// <summary>The middle of the picture, where the tip is put.</summary>
    private const float Middle = Side / 2F;

    /// <summary>The length of the line the arrow ends.</summary>
    private const float LineLength = 36;

    /// <summary>The side of the picture.</summary>
    private const int Side = 100;

    /// <summary>The length of the arrow.</summary>
    private const float Length = 24;

    /// <summary>Half the width of the arrow at its back.</summary>
    private const float HalfWidth = 6;

    /// <summary>The distance from the tip to the point looked at.</summary>
    private const float Probe = 12;

    /// <summary>A point inside the outline, on the line side of the tip, is filled, and the far side is not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DrawAtTip_LaysTheOutlineBackAlongTheLine() =>
        await Assert.That(PropertyCheck.Holds(Gen.Int[0, 359], static degrees =>
        {
            var radians = degrees * Math.PI / HalfTurn;
            var x = (float)Math.Cos(radians);
            var y = (float)Math.Sin(radians);
            PixelLine line = new(Middle + (x * LineLength), Middle + (y * LineLength), Middle, Middle);
            var style = new ArrowStyle();
            style.FillStyle.Color = Colors.Black;
            style.LineStyle.Width = 1;
            using var bitmap = new SKBitmap(Side, Side);
            using (var canvas = new SKCanvas(bitmap))
            {
                canvas.Clear(SKColors.White);
                using var plot = new Plot();
                using var rp = new RenderPack(plot, new(0, Side, Side, 0), canvas);
                Pixel[] pixels = [new(0, 0), new(Length, HalfWidth), new(Length, -HalfWidth), new(0, 0)];
                ArrowOutline.DrawAtTip(rp, line, style, pixels);
            }

            var behind = bitmap.GetPixel((int)Math.Round(Middle + (x * Probe)), (int)Math.Round(Middle + (y * Probe)));
            var ahead = bitmap.GetPixel((int)Math.Round(Middle - (x * Probe)), (int)Math.Round(Middle - (y * Probe)));
            return behind != SKColors.White && ahead == SKColors.White;
        })).IsGreaterThan(0);
}
