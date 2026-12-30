// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the paint of a line over generated widths and scales.</summary>
public sealed class LineStrokePaintPropertyTests
{
    /// <summary>The width and height of the canvas.</summary>
    private const int Side = 4;

    /// <summary>Verifies the width is the line's own, or one pixel over the scale for a hairline.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryApply_AnyLine_SetsItsWidth()
    {
        var inputs = Gen.Select(Gen.Int[0, 20], Gen.Int[1, 8], Gen.Bool, Drawn.Of);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (width, scale, hairline) = input;
            using var bitmap = new SKBitmap(Side, Side);
            using var canvas = new SKCanvas(bitmap);
            canvas.Scale(scale);
            using var paint = Paint.NewDisposablePaint();
            LineStyle line = new() { Width = width, Hairline = hairline };

            var applied = LineStrokePaint.TryApply(canvas, paint, line);

            return applied == line.CanBeRendered
                && (!applied || paint.StrokeWidth.CompareTo(hairline ? 1F / scale : width) == 0);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
