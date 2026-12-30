// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using SkiaSharp;

namespace CrissCross.Plot.Hatches;

/// <summary>Creates a checkerboard hatch pattern.</summary>
public class Checker : IHatch
{
    /// <summary>The checkerboard bitmap width and height in pixels.</summary>
    private const int TileSize = 20;

    /// <summary>The size of each checkerboard square in pixels.</summary>
    private const int SquareSize = TileSize / 2;

    /// <summary>The scale applied to the checkerboard shader.</summary>
    private const float ShaderScale = 0.5F;

    /// <summary>The reusable checkerboard bitmap.</summary>
    private static readonly SKBitmap _bmp = HatchTile.CreateRectangleMask(
        TileSize,
        TileSize,
        [new(0, 0, SquareSize, SquareSize), new(SquareSize, SquareSize, TileSize, TileSize)]);

    /// <summary>Creates the shader for this hatch pattern.</summary>
    /// <param name="backgroundColor">The background color.</param>
    /// <param name="hatchColor">The hatch color.</param>
    /// <param name="rect">The plot rectangle.</param>
    /// <returns>The tiled checkerboard shader.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public SKShader GetShader(Color backgroundColor, Color hatchColor, PixelRect rect) =>
        HatchTile.CreateShader(_bmp, SKMatrix.CreateScale(ShaderScale, ShaderScale), hatchColor, backgroundColor);
}
