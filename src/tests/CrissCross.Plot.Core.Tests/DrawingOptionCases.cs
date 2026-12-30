// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the drawing primitives and the less common drawing options.</summary>
internal static class DrawingOptionCases
{
    /// <summary>The largest number tried.</summary>
    internal const int Maximum = 10;

    /// <summary>The width and height of each canvas.</summary>
    internal const int Size = 64;

    /// <summary>The width and height of each plot drawing.</summary>
    internal const int PlotSize = 300;

    /// <summary>Halves a length.</summary>
    internal const float Half = 0.5F;

    /// <summary>Backs <see cref="Levels"/>.</summary>
    private static readonly double[] _levels = [1, 2];

    /// <summary>Gets the levels chosen for the contour lines.</summary>
    internal static double[] Levels => [.. _levels];

    /// <summary>Makes a triangle that covers part of a canvas.</summary>
    /// <returns>The path.</returns>
    internal static SKPath Triangle()
    {
        using var builder = new SKPathBuilder();
        builder.MoveTo(0, 0);
        builder.LineTo(Size, 0);
        builder.LineTo(Size, Size);
        builder.Close();
        return builder.Detach();
    }

    /// <summary>Draws on a blank canvas.</summary>
    /// <param name="draw">What to draw.</param>
    /// <returns>The pixels.</returns>
    internal static byte[] Sketch(Action<SKCanvas, Paint> draw)
    {
        using var bitmap = new SKBitmap(Size, Size);
        using var canvas = new SKCanvas(bitmap);
        using var paint = Paint.NewDisposablePaint();
        canvas.Clear(SKColors.White);
        draw(canvas, paint);
        canvas.Flush();
        return bitmap.Bytes;
    }

    /// <summary>Checks two sets of pixels are the same.</summary>
    /// <param name="first">One set.</param>
    /// <param name="second">The other set.</param>
    /// <returns>Whether every byte matches.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool Same(byte[] first, byte[] second) => first.AsSpan().SequenceEqual(second);
}
