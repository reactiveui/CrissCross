// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests setting up the paint of a line.</summary>
public sealed class LineStrokePaintTests
{
    /// <summary>The width and height of the canvas.</summary>
    private const int Side = 4;

    /// <summary>The width of the line.</summary>
    private const int Width = 3;

    /// <summary>The scale of the canvas.</summary>
    private const int Scale = 4;

    /// <summary>Verifies a line that draws something sets the width and color of the paint.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryApply_VisibleLine_SetsThePaint()
    {
        using var bitmap = new SKBitmap(Side, Side);
        using var canvas = new SKCanvas(bitmap);
        using var paint = Paint.NewDisposablePaint();
        LineStyle line = new() { Width = Width, Color = Colors.Red };

        var applied = LineStrokePaint.TryApply(canvas, paint, line);

        using (Assert.Multiple())
        {
            await Assert.That(applied).IsTrue();
            await Assert.That(paint.StrokeWidth).IsEqualTo(Width);
            await Assert.That(paint.Color).IsEqualTo(Colors.Red);
        }
    }

    /// <summary>Verifies a line that draws nothing is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryApply_NoWidth_IsRefused()
    {
        using var bitmap = new SKBitmap(Side, Side);
        using var canvas = new SKCanvas(bitmap);
        using var paint = Paint.NewDisposablePaint();

        var applied = LineStrokePaint.TryApply(canvas, paint, new() { Width = 0 });

        await Assert.That(applied).IsFalse();
    }

    /// <summary>Verifies a hairline stays one pixel wide on a scaled canvas.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Apply_Hairline_IgnoresTheScale()
    {
        using var bitmap = new SKBitmap(Side, Side);
        using var canvas = new SKCanvas(bitmap);
        canvas.Scale(Scale);
        using var paint = Paint.NewDisposablePaint();

        LineStrokePaint.Apply(canvas, paint, new() { Width = Width, Hairline = true });

        await Assert.That(paint.StrokeWidth).IsEqualTo(1F / Scale);
    }
}
