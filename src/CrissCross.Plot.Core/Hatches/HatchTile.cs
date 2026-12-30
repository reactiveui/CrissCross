// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using SkiaSharp;

namespace CrissCross.Plot.Hatches;

/// <summary>Creates the tile bitmaps of hatch patterns and the shaders that repeat them.</summary>
internal static class HatchTile
{
    /// <summary>Creates a black tile with white rectangles, ready to be recolored as a mask.</summary>
    /// <param name="width">The tile width in pixels.</param>
    /// <param name="height">The tile height in pixels.</param>
    /// <param name="rectangles">The areas to paint white.</param>
    /// <returns>The tile.</returns>
    internal static SKBitmap CreateRectangleMask(int width, int height, ReadOnlySpan<SKRect> rectangles)
    {
        var bitmap = new SKBitmap(width, height);
        using var paint = new SKPaint { Color = Colors.White.ToSKColor() };
        using var canvas = new SKCanvas(bitmap);

        canvas.Clear(Colors.Black.ToSKColor());
        foreach (var rectangle in rectangles)
        {
            canvas.DrawRect(rectangle, paint);
        }

        return bitmap;
    }

    /// <summary>Creates a shader that repeats a mask tile and colors it.</summary>
    /// <param name="tile">The black and white mask tile.</param>
    /// <param name="localMatrix">How the tile is scaled and turned.</param>
    /// <param name="hatchColor">The color of the white parts.</param>
    /// <param name="backgroundColor">The color of the black parts.</param>
    /// <returns>The tiled shader.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static SKShader CreateShader(SKBitmap tile, SKMatrix localMatrix, Color hatchColor, Color backgroundColor) => SKShader.CreateBitmap(
            tile,
            SKShaderTileMode.Repeat,
            SKShaderTileMode.Repeat,
            localMatrix)
                .WithColorFilter(Drawing.GetMaskColorFilter(hatchColor, backgroundColor));
}
