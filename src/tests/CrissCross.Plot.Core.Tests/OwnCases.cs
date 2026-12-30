// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Inputs and picture checks shared by properties of single types.</summary>
internal static class OwnCases
{
    /// <summary>The furthest a span starts or moves.</summary>
    private const int Far = 100;

    /// <summary>The smallest span that the pointer rectangle fits inside.</summary>
    private const int Narrowest = 10;

    /// <summary>Half the side of the pointer's rectangle.</summary>
    private const double Touch = 0.25;

    /// <summary>How far a signal can place a point from its own pixel: it draws whole columns.</summary>
    private const int Column = 2;

    /// <summary>Makes spans and how far to drag them.</summary>
    /// <returns>The generator.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static Gen<DragCase> Drags() => Gen.Select(
        Gen.Int[-Far, Far],
        Gen.Int[Narrowest, Far],
        Gen.Int[-Far, Far],
        static (low, size, shift) => new DragCase(low, size, shift));

    /// <summary>Gets the pointer's rectangle around a point.</summary>
    /// <param name="x">The place across.</param>
    /// <param name="y">The place up.</param>
    /// <returns>The rectangle.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static CoordinateRect At(double x, double y) => new(x - Touch, x + Touch, y - Touch, y + Touch);

    /// <summary>Checks a picture has a pixel of exactly a color.</summary>
    /// <param name="picture">The picture.</param>
    /// <param name="color">The color.</param>
    /// <returns>Whether it has.</returns>
    internal static bool Shows(Image picture, Color color)
    {
        using var bitmap = SKBitmap.Decode(picture.GetImageBytes());
        var wanted = color.ToSKColor();
        for (var x = 0; x < bitmap.Width; x++)
        {
            for (var y = 0; y < bitmap.Height; y++)
            {
                if (bitmap.GetPixel(x, y) == wanted)
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>Gets the bytes of the plot's picture.</summary>
    /// <param name="plot">The plot.</param>
    /// <returns>The bytes.</returns>
    internal static byte[] Bytes(Plot plot)
    {
        using var picture = plot.GetImage(MemberCases.PictureSide, MemberCases.PictureSide);
        return picture.GetImageBytes();
    }

    /// <summary>Gets the colors at the middles of a grid of cells filling the data area, row by row from the top.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="cells">The cells across and down.</param>
    /// <returns>The colors.</returns>
    internal static SKColor[] Colors(Plot plot, int cells)
    {
        using var bitmap = SKBitmap.Decode(Bytes(plot));
        var area = plot.LastRender.DataRect;
        var colors = new SKColor[cells * cells];
        for (var i = 0; i < colors.Length; i++)
        {
            var column = i % cells;
            var row = i / cells;
            var across = area.Left + (area.Width * ((column + column + 1F) / (cells + cells)));
            var down = area.Top + (area.Height * ((row + row + 1F) / (cells + cells)));
            colors[i] = bitmap.GetPixel((int)across, (int)down);
        }

        return colors;
    }

    /// <summary>Checks pixels include one, within the width a signal column can move it.</summary>
    /// <param name="pixels">The pixels.</param>
    /// <param name="wanted">The one looked for.</param>
    /// <returns>Whether they do.</returns>
    internal static bool Contains(ReadOnlySpan<Pixel> pixels, Pixel wanted)
    {
        foreach (var pixel in pixels)
        {
            if (Math.Abs(pixel.X - wanted.X) < Column && Math.Abs(pixel.Y - wanted.Y) < Column)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Checks two plots draw the same picture.</summary>
    /// <param name="first">One plot.</param>
    /// <param name="second">The other.</param>
    /// <returns>Whether they do.</returns>
    internal static bool SamePicture(Plot first, Plot second)
    {
        using var one = first.GetImage(MemberCases.PictureSide, MemberCases.PictureSide);
        using var other = second.GetImage(MemberCases.PictureSide, MemberCases.PictureSide);
        return one.GetImageBytes().AsSpan().SequenceEqual(other.GetImageBytes());
    }

    /// <summary>A span and how far to drag it.</summary>
    /// <param name="Low">The low edge.</param>
    /// <param name="Size">The width.</param>
    /// <param name="Shift">The distance dragged.</param>
    internal readonly record struct DragCase(int Low, int Size, int Shift);
}
