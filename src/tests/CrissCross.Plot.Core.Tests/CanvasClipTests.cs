// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the area of a canvas that a figure fills.</summary>
public sealed class CanvasClipTests
{
    /// <summary>The width of the canvas.</summary>
    private const int Width = 80;

    /// <summary>The height of the canvas.</summary>
    private const int Height = 40;

    /// <summary>A canvas that is not moved gives its own size.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InCanvasUnits_Untransformed_IsTheWholeCanvas()
    {
        using var bitmap = new SKBitmap(Width, Height);
        using var canvas = new SKCanvas(bitmap);
        PixelRect expected = new(0, Width, Height, 0);

        await Assert.That(CanvasClip.InCanvasUnits(canvas)).IsEqualTo(expected);
    }

    /// <summary>A clipped canvas gives the clip, with no extra pixel around it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InCanvasUnits_Clipped_IsTheClip()
    {
        const int Left = 10;
        const int Top = 5;
        const int Right = 30;
        const int Bottom = 25;
        using var bitmap = new SKBitmap(Width, Height);
        using var canvas = new SKCanvas(bitmap);
        canvas.ClipRect(new(Left, Top, Right, Bottom));
        PixelRect expected = new(Left, Right, Bottom, Top);

        await Assert.That(CanvasClip.InCanvasUnits(canvas)).IsEqualTo(expected);
    }

    /// <summary>A scaled canvas gives the area in the units it draws in.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InCanvasUnits_Scaled_IsInDrawingUnits()
    {
        const float Scale = 2;
        using var bitmap = new SKBitmap(Width, Height);
        using var canvas = new SKCanvas(bitmap);
        canvas.Scale(Scale);
        PixelRect expected = new(0, Width / Scale, Height / Scale, 0);

        await Assert.That(CanvasClip.InCanvasUnits(canvas)).IsEqualTo(expected);
    }

    /// <summary>A transform that cannot be reversed gives an empty area.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InCanvasUnits_Flattened_IsEmpty()
    {
        using var bitmap = new SKBitmap(Width, Height);
        using var canvas = new SKCanvas(bitmap);
        canvas.Scale(0);
        PixelRect expected = new(0, 0, 0, 0);

        await Assert.That(CanvasClip.InCanvasUnits(canvas)).IsEqualTo(expected);
    }
}
