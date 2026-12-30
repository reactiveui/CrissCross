// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks every built in marker, arrow, hatch, palette, color map and style.</summary>
internal static class ShapeCatalogueCases
{
    /// <summary>The width and height of each picture.</summary>
    internal const int Size = 100;

    /// <summary>The largest palette or color list position tried.</summary>
    internal const int Positions = 60;

    /// <summary>The smallest length of an arrow worth drawing.</summary>
    internal const int ShortestArrow = 40;

    /// <summary>The middle of each picture.</summary>
    internal const float Middle = 50;

    /// <summary>The lowest pixel a marker is put at.</summary>
    internal const int Low = 25;

    /// <summary>The highest pixel a marker is put at.</summary>
    internal const int High = 75;

    /// <summary>The size of a marker.</summary>
    internal const float MarkerSide = 20;

    /// <summary>How far the middle of a marker may be from where it was put.</summary>
    internal const int Slack = 10;

    /// <summary>The number of bytes in a pixel.</summary>
    internal const int Channels = 4;

    /// <summary>The number of halves in a whole, which is also the place of blue in a pixel.</summary>
    internal const int Halves = 2;

    /// <summary>The lightness of the rainbow colors.</summary>
    internal const float Lightness = 0.5F;

    /// <summary>Draws one black marker.</summary>
    /// <param name="shape">The shape.</param>
    /// <param name="x">The horizontal pixel.</param>
    /// <param name="y">The vertical pixel.</param>
    /// <returns>The pixels.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static byte[] DrawMarker(MarkerShape shape, float x, float y) => Draw((canvas, paint) =>
    {
        var style = new MarkerStyle { Shape = shape, Size = MarkerSide, LineWidth = 1, FillColor = Colors.Black, LineColor = Colors.Black };
        style.Render(canvas, new(x, y), paint);
    });

    /// <summary>Draws on a clear picture.</summary>
    /// <param name="draw">The drawing.</param>
    /// <returns>The pixels.</returns>
    internal static byte[] Draw(Action<SKCanvas, Paint> draw)
    {
        using var bitmap = new SKBitmap(Size, Size, SKColorType.Rgba8888, SKAlphaType.Premul);
        using var canvas = new SKCanvas(bitmap);
        using var paint = Paint.NewDisposablePaint();
        canvas.Clear(SKColors.Transparent);
        draw(canvas, paint);
        canvas.Flush();
        return bitmap.Bytes;
    }

    /// <summary>Checks a list of colors goes round another list.</summary>
    /// <param name="colors">The colors.</param>
    /// <param name="source">The list they come from.</param>
    /// <returns>Whether they match.</returns>
    internal static bool Repeats(Color[] colors, Color[] source)
    {
        var matches = true;
        for (var i = 0; matches && i < colors.Length; i++)
        {
            matches = colors[i] == source[i % source.Length];
        }

        return matches;
    }

    /// <summary>Checks colors are evenly spread round the color wheel.</summary>
    /// <param name="colors">The colors.</param>
    /// <returns>Whether they are.</returns>
    internal static bool IsRainbow(List<Color> colors)
    {
        var matches = true;
        for (var i = 0; matches && i < colors.Count; i++)
        {
            matches = colors[i] == Color.FromHSL((float)i / colors.Count, 1, Lightness);
        }

        return matches;
    }

    /// <summary>Finds how much of a picture is drawn, and the middle of it.</summary>
    /// <param name="picture">The pixels.</param>
    /// <returns>The number of pixels drawn and the middle of the box around them.</returns>
    internal static Drawn<int, int, int> Measure(byte[] picture)
    {
        var count = 0;
        var left = Size;
        var right = 0;
        var top = Size;
        var bottom = 0;
        for (var pixel = 0; pixel < Size * Size; pixel++)
        {
            if (picture[(pixel * Channels) + Channels - 1] == 0)
            {
                continue;
            }

            var y = pixel / Size;
            var x = pixel % Size;
            count++;
            left = Math.Min(left, x);
            right = Math.Max(right, x);
            top = Math.Min(top, y);
            bottom = Math.Max(bottom, y);
        }

        return new(count, (left + right) / Halves, (top + bottom) / Halves);
    }

    /// <summary>Checks a picture has a pixel of a color.</summary>
    /// <param name="picture">The pixels.</param>
    /// <param name="color">The color.</param>
    /// <returns>Whether it is there.</returns>
    internal static bool Holds(byte[] picture, Color color)
    {
        for (var offset = 0; offset < picture.Length; offset += Channels)
        {
            if (picture[offset] == color.R && picture[offset + 1] == color.G && picture[offset + Halves] == color.B)
            {
                return true;
            }
        }

        return false;
    }
}
