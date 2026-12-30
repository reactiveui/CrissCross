// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the canvas area for any size, move and scale.</summary>
public sealed class CanvasClipPropertyTests
{
    /// <summary>Scales that divide whole numbers exactly, mirrored ones included.</summary>
    private static readonly Gen<float> _scales = Gen.OneOf(-4F, -2F, -1F, -0.5F, 0.5F, 1F, 2F, 4F);

    /// <summary>A canvas size, a move and a scale.</summary>
    private static readonly Gen<Drawn<int, int, int, int, float, float>> _inputs =
        Gen.Select(Gen.Int[1, 100], Gen.Int[1, 100], Gen.Int[-50, 50], Gen.Int[-50, 50], _scales, _scales, Drawn.Of);

    /// <summary>The area is the device size with the move and the scale undone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InCanvasUnits_UndoesTheTransform() =>
        await Assert.That(PropertyCheck.Holds(_inputs, static input =>
        {
            var (width, height, x, y, scaleX, scaleY) = input;
            using var bitmap = new SKBitmap(width, height);
            using var canvas = new SKCanvas(bitmap);
            canvas.Translate(x, y);
            canvas.Scale(scaleX, scaleY);

            var nearX = -x / scaleX;
            var farX = (width - x) / scaleX;
            var nearY = -y / scaleY;
            var farY = (height - y) / scaleY;
            PixelRect expected = new(Math.Min(nearX, farX), Math.Max(nearX, farX), Math.Max(nearY, farY), Math.Min(nearY, farY));
            return CanvasClip.InCanvasUnits(canvas).Equals(expected);
        })).IsGreaterThan(0);
}
