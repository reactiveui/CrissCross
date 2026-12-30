// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>A drawn plot with a plain data area ten pixels to the unit, ready to be looked at pixel by pixel.</summary>
internal sealed class Picture
{
    /// <summary>The pixels around the data area.</summary>
    public const int Margin = 40;

    /// <summary>The side of the data area.</summary>
    public const int Data = 200;

    /// <summary>The side of the whole picture.</summary>
    public const int Side = Data + Margin + Margin;

    /// <summary>The furthest the view reaches from the middle, in units.</summary>
    public const double Reach = 10;

    /// <summary>The pixels in one unit.</summary>
    public const int Unit = 10;

    /// <summary>How far a channel may be from a color and still count as it.</summary>
    private const int Tolerance = 60;

    /// <summary>The pixels, row by row.</summary>
    private readonly SKColor[] _pixels;

    /// <summary>Initializes a new instance of the <see cref="Picture"/> class.</summary>
    /// <param name="pixels">The pixels.</param>
    private Picture(SKColor[] pixels) => _pixels = pixels;

    /// <summary>Makes a plot with nothing but its data area.</summary>
    /// <returns>The plot.</returns>
    internal static Plot Blank()
    {
        var plot = new Plot();
        plot.HideGrid();
        plot.Layout.Frameless();
        plot.Layout.Fixed(new PixelPadding(Margin));
        plot.Axes.SetLimits(-Reach, Reach, -Reach, Reach);
        return plot;
    }

    /// <summary>Draws a plot.</summary>
    /// <param name="plot">The plot.</param>
    /// <returns>The picture.</returns>
    internal static Picture Of(Plot plot)
    {
        using var surface = Drawing.CreateSurface(Side, Side);
        plot.Render(surface.Canvas, Side, Side);
        using var image = surface.Snapshot();
        using var bitmap = SKBitmap.FromImage(image);
        return new(bitmap.Pixels);
    }

    /// <summary>Finds the box round the pixels of a color.</summary>
    /// <param name="color">The color.</param>
    /// <returns>The count and the box, which is empty when the count is zero.</returns>
    internal Drawn<int, int, int, int, int> Find(Color color)
    {
        var count = 0;
        var left = int.MaxValue;
        var right = int.MinValue;
        var top = int.MaxValue;
        var bottom = int.MinValue;
        for (var index = 0; index < _pixels.Length; index++)
        {
            if (!Is(_pixels[index], color))
            {
                continue;
            }

            var x = index % Side;
            var y = index / Side;
            count++;
            left = Math.Min(left, x);
            right = Math.Max(right, x);
            top = Math.Min(top, y);
            bottom = Math.Max(bottom, y);
        }

        return new(count, left, right, top, bottom);
    }

    /// <summary>Gets the pixel at a column and row of the picture.</summary>
    /// <param name="column">The column.</param>
    /// <param name="row">The row.</param>
    /// <returns>The pixel.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal SKColor At(int column, int row) => _pixels[(row * Side) + column];

    /// <summary>Gets whether the pixel at a place in a blank plot is a color.</summary>
    /// <param name="x">The place across, in units.</param>
    /// <param name="y">The place up, in units.</param>
    /// <param name="color">The color.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    internal bool Shows(double x, double y, Color color)
    {
        var column = Margin + (int)Math.Round((x + Reach) * Unit);
        var row = Margin + (int)Math.Round((Reach - y) * Unit);
        return Is(_pixels[(row * Side) + column], color);
    }

    /// <summary>Counts the pixels of a color outside the data area.</summary>
    /// <param name="color">The color.</param>
    /// <returns>The count.</returns>
    internal int Outside(Color color)
    {
        var count = 0;
        for (var index = 0; index < _pixels.Length; index++)
        {
            var inside = index % Side is >= Margin - 1 and <= Margin + Data && index / Side is >= Margin - 1 and <= Margin + Data;
            count += !inside && Is(_pixels[index], color) ? 1 : 0;
        }

        return count;
    }

    /// <summary>Counts the pixels that differ from another picture.</summary>
    /// <param name="other">The other.</param>
    /// <returns>The count.</returns>
    internal int Differences(Picture other)
    {
        var count = 0;
        for (var index = 0; index < _pixels.Length; index++)
        {
            count += _pixels[index] != other._pixels[index] ? 1 : 0;
        }

        return count;
    }

    /// <summary>Gets whether a pixel is a color.</summary>
    /// <param name="pixel">The pixel.</param>
    /// <param name="color">The color.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    private static bool Is(SKColor pixel, Color color) =>
        Math.Abs(pixel.Red - color.R) <= Tolerance && Math.Abs(pixel.Green - color.G) <= Tolerance && Math.Abs(pixel.Blue - color.B) <= Tolerance;
}
