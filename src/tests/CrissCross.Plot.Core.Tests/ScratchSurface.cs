// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>A small white square that one drawing call is made on, so that its pixels can be looked at.</summary>
internal static class ScratchSurface
{
    /// <summary>The width and height of the square.</summary>
    internal const int Side = 64;

    /// <summary>The middle of the square, which lies on the boundary between pixels.</summary>
    internal const float Middle = Side / 2F;

    /// <summary>How far a channel of two pixels may differ and still look the same.</summary>
    private const int Tolerance = 48;

    /// <summary>Draws on a new square.</summary>
    /// <param name="draw">The drawing.</param>
    /// <returns>The pixels, row by row.</returns>
    internal static SKColor[] Draw(Action<SKCanvas, Paint> draw)
    {
        using var bitmap = new SKBitmap(Side, Side);
        using (var canvas = new SKCanvas(bitmap))
        {
            canvas.Clear(SKColors.White);
            using var paint = Paint.NewDisposablePaint();
            draw(canvas, paint);
        }

        return bitmap.Pixels;
    }

    /// <summary>Gets a pixel.</summary>
    /// <param name="pixels">The pixels, row by row.</param>
    /// <param name="column">The column.</param>
    /// <param name="row">The row.</param>
    /// <returns>The pixel.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static SKColor At(SKColor[] pixels, int column, int row) => pixels[(row * Side) + column];

    /// <summary>Counts the pixels that are not white.</summary>
    /// <param name="pixels">The pixels.</param>
    /// <returns>The count.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int Ink(SKColor[] pixels) => Array.FindAll(pixels, static p => p != SKColors.White).Length;

    /// <summary>Counts the pixels of one picture that do not look like their mirror images in another.</summary>
    /// <param name="first">The first picture.</param>
    /// <param name="second">The second picture.</param>
    /// <param name="flipColumns">Whether the mirror swaps left and right, rather than top and bottom.</param>
    /// <returns>The count.</returns>
    internal static int CountNotMirrored(SKColor[] first, SKColor[] second, bool flipColumns)
    {
        var count = 0;
        for (var row = 0; row < Side; row++)
        {
            for (var column = 0; column < Side; column++)
            {
                var other = flipColumns ? At(second, Side - 1 - column, row) : At(second, column, Side - 1 - row);
                var pixel = At(first, column, row);
                var differs = Math.Abs(pixel.Red - other.Red) > Tolerance
                    || Math.Abs(pixel.Green - other.Green) > Tolerance
                    || Math.Abs(pixel.Blue - other.Blue) > Tolerance;
                count += differs ? 1 : 0;
            }
        }

        return count;
    }

    /// <summary>Makes a marker style with black lines, a red fill and a blue outline.</summary>
    /// <returns>The style.</returns>
    internal static MarkerStyle CreateMarkerStyle()
    {
        const float LineWidth = 2;
        return new() { LineStyle = new() { Width = LineWidth, Color = Colors.Black }, FillStyle = new() { Color = Colors.Red }, OutlineStyle = new() { Width = 1, Color = Colors.Blue } };
    }
}
