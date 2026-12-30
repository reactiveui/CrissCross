// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Hatches;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the hatch tiles and their shaders.</summary>
public sealed class HatchTileTests
{
    /// <summary>The side of the tiles drawn.</summary>
    private const int Side = 16;

    /// <summary>A tile with no rectangles is black.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateRectangleMask_WithoutRectangles_IsBlack()
    {
        using var tile = HatchTile.CreateRectangleMask(Side, Side, []);

        await Assert.That(Array.TrueForAll(tile.Pixels, static p => p == SKColors.Black)).IsTrue();
    }

    /// <summary>The shader repeats the tile, with the hatch color for white and the background for black.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateShader_ColorsAndRepeatsTheTile()
    {
        const int Half = Side / 2;
        using var tile = HatchTile.CreateRectangleMask(Side, Side, [new(0, 0, Half, Half)]);
        using var shader = HatchTile.CreateShader(tile, SKMatrix.Identity, Colors.Red, Colors.Blue);
        var pixels = ScratchSurface.Draw((canvas, _) =>
        {
            using var paint = new SKPaint { Shader = shader };
            canvas.DrawRect(new(0, 0, ScratchSurface.Side, ScratchSurface.Side), paint);
        });

        using (Assert.Multiple())
        {
            await Assert.That(ScratchSurface.At(pixels, 1, 1)).IsEqualTo(SKColors.Red);
            await Assert.That(ScratchSurface.At(pixels, Half + 1, 1)).IsEqualTo(SKColors.Blue);
            await Assert.That(ScratchSurface.At(pixels, Side + 1, Side + 1)).IsEqualTo(SKColors.Red);
        }
    }
}
