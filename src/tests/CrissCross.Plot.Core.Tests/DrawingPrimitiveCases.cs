// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Buffers.Binary;
using CrissCross.Plot.IO;
using CsCheck;
using SkiaSharp;
using SkiaSharp.HarfBuzz;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the drawing helpers, line styles, paints, legend items and the bitmap header.</summary>
internal static class DrawingPrimitiveCases
{
    /// <summary>The side of the canvas drawn on.</summary>
    internal const int Size = 64;

    /// <summary>The largest corner of a generated shape.</summary>
    internal const int Corner = 20;

    /// <summary>The smallest width and height of a generated shape.</summary>
    internal const int Least = 12;

    /// <summary>The width of a generated line.</summary>
    internal const float Width = 3;

    /// <summary>A sweep that covers most of a turn.</summary>
    internal const float Sweep = 270;

    /// <summary>The number of halves in a whole, and the side of the small bitmap.</summary>
    internal const int Halves = 2;

    /// <summary>The largest rounding error allowed.</summary>
    internal const float Tolerance = 0.001F;

    /// <summary>Makes a rectangle well inside the canvas.</summary>
    internal static readonly Gen<PixelRect> Rect = Gen.Select(Gen.Int[2, Corner], Gen.Int[2, Corner], Gen.Int[Least, Corner * 2], Gen.Int[Least, Corner * 2], Drawn.Of)
        .Select(static input => new PixelRect(input.First, input.First + input.Third, input.Second + input.Fourth, input.Second));

    /// <summary>Gets whether two widths are the same.</summary>
    /// <param name="actual">The width found.</param>
    /// <param name="expected">The width wanted.</param>
    /// <returns>Whether they agree.</returns>
    internal static bool Near(float actual, float expected) => Math.Abs(actual - expected) < Tolerance;

    /// <summary>Gets the only item of a list.</summary>
    /// <param name="items">The list.</param>
    /// <returns>The item.</returns>
    /// <exception cref="InvalidOperationException">The list does not hold one item.</exception>
    internal static LegendItem One(IEnumerable<LegendItem> items)
    {
        LegendItem[] all = [.. items];
        return all.Length == 1 ? all[0] : throw new InvalidOperationException("Expected one item.");
    }

    /// <summary>Checks each way a line style draws leaves a mark.</summary>
    /// <param name="style">The style.</param>
    /// <param name="line">A line.</param>
    /// <param name="rect">A rectangle.</param>
    /// <returns>Whether all of them drew.</returns>
    internal static bool LineStylesMark(LineStyle style, PixelLine line, PixelRect rect)
    {
        Pixel[] starts = [line.Pixel1];
        Pixel[] ends = [line.Pixel2];
        PixelLine[] lines = [line];
        using var plot = new Plot();
        return Marks((canvas, paint) => style.Render(canvas, starts, ends, paint))
            && Marks((canvas, paint) => style.Render(canvas, lines, paint))
            && Marks((canvas, paint) => style.Render(canvas, line, paint))
            && Marks((canvas, paint) => style.Render(canvas, rect, paint, true))
            && Marks((canvas, _) =>
            {
                using RenderPack pack = new(plot, new(0, Size, Size, 0), canvas);
                style.Render(pack, line);
            })
            && Marks((canvas, _) =>
            {
                using RenderPack pack = new(plot, new(0, Size, Size, 0), canvas);
                style.Render(pack, rect);
            });
    }

    /// <summary>Draws with black ink, for the helpers that take their color from the paint.</summary>
    /// <param name="paint">The paint.</param>
    /// <param name="draw">What to draw.</param>
    internal static void Inked(Paint paint, Action draw)
    {
        paint.Color = Colors.Black;
        paint.StrokeWidth = Width;
        paint.TextSize = Least;
        draw();
    }

    /// <summary>Draws shaped text.</summary>
    /// <param name="canvas">The canvas.</param>
    /// <param name="position">Where the text goes.</param>
    /// <param name="paint">The paint.</param>
    internal static void DrawShaped(SKCanvas canvas, Pixel position, Paint paint)
    {
        using SKShaper shaper = new(paint.SKTypeface);
        Drawing.DrawShapedText(canvas, shaper, "abc", position, paint);
    }

    /// <summary>Gets whether drawing leaves anything on an empty canvas.</summary>
    /// <param name="draw">What to draw.</param>
    /// <returns>Whether any pixel was painted.</returns>
    internal static bool Marks(Action<SKCanvas, Paint> draw)
    {
        using SKBitmap bitmap = new(Size, Size);
        bitmap.Erase(SKColors.Transparent);
        using (SKCanvas canvas = new(bitmap))
        {
            using var paint = Paint.NewDisposablePaint();
            draw(canvas, paint);
        }

        foreach (var value in bitmap.GetPixelSpan())
        {
            if (value != 0)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Gets whether the bytes of a file say what a header says.</summary>
    /// <param name="header">The header.</param>
    /// <param name="file">The file.</param>
    /// <returns>Whether they agree.</returns>
    internal static bool HeaderMatches(in BitmapHeader header, ReadOnlySpan<byte> file)
    {
        const int SizeAt = 2;
        const int OffsetAt = 10;
        const int InfoSizeAt = 14;
        const int WidthAt = 18;
        const int HeightAt = 22;
        const int PlanesAt = 26;
        const int BitsAt = 28;
        return file[0] == header.MagicNumberHighByte && file[1] == header.MagicNumberLowByte
            && BinaryPrimitives.ReadInt32LittleEndian(file[SizeAt..]) == header.Size
            && BinaryPrimitives.ReadInt32LittleEndian(file[OffsetAt..]) == header.Offset
            && BinaryPrimitives.ReadInt32LittleEndian(file[InfoSizeAt..]) == header.BitmapInfoHeaderSize
            && BinaryPrimitives.ReadInt32LittleEndian(file[WidthAt..]) == header.Width
            && BinaryPrimitives.ReadInt32LittleEndian(file[HeightAt..]) == header.Height
            && BinaryPrimitives.ReadInt16LittleEndian(file[PlanesAt..]) == header.ColorPlanes
            && BinaryPrimitives.ReadInt16LittleEndian(file[BitsAt..]) == header.BitsPerPixel;
    }
}
