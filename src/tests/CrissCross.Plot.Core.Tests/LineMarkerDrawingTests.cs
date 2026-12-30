// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Markers;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the drawing of the markers built from lines.</summary>
public sealed class LineMarkerDrawingTests
{
    /// <summary>The distance from the middle to the ends of the lines drawn.</summary>
    private const int Reach = 16;

    /// <summary>The size of the markers drawn.</summary>
    private const float Size = 32;

    /// <summary>A column or row well inside the reach of a line.</summary>
    private const int Inside = 12;

    /// <summary>The middle column and row, just past the boundary.</summary>
    private const int Center = (int)ScratchSurface.Middle;

    /// <summary>The middle of the square.</summary>
    private static readonly Pixel _middle = new(ScratchSurface.Middle, ScratchSurface.Middle);

    /// <summary>A plus reaches the same distance in all four directions, and leaves the diagonals empty.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DrawPlus_DrawsBothLines()
    {
        var pixels = ScratchSurface.Draw(static (canvas, paint) =>
            LineMarkerDrawing.DrawPlus(canvas, paint, _middle, Reach, ScratchSurface.CreateMarkerStyle().LineStyle));

        using (Assert.Multiple())
        {
            await Assert.That(ScratchSurface.At(pixels, Center + Inside, Center)).IsNotEqualTo(SKColors.White);
            await Assert.That(ScratchSurface.At(pixels, Center - Inside, Center)).IsNotEqualTo(SKColors.White);
            await Assert.That(ScratchSurface.At(pixels, Center, Center + Inside)).IsNotEqualTo(SKColors.White);
            await Assert.That(ScratchSurface.At(pixels, Center, Center - Inside)).IsNotEqualTo(SKColors.White);
            await Assert.That(ScratchSurface.At(pixels, Center + Inside, Center + Inside)).IsEqualTo(SKColors.White);
        }
    }

    /// <summary>A horizontal line reaches both ways and nowhere else.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DrawHorizontalLine_DrawsOnlyAcross()
    {
        var pixels = ScratchSurface.Draw(static (canvas, paint) =>
            LineMarkerDrawing.DrawHorizontalLine(canvas, paint, _middle, Reach, ScratchSurface.CreateMarkerStyle().LineStyle));

        using (Assert.Multiple())
        {
            await Assert.That(ScratchSurface.At(pixels, Center + Inside, Center)).IsNotEqualTo(SKColors.White);
            await Assert.That(ScratchSurface.At(pixels, Center - Inside, Center)).IsNotEqualTo(SKColors.White);
            await Assert.That(ScratchSurface.At(pixels, Center, Center + Inside)).IsEqualTo(SKColors.White);
        }
    }

    /// <summary>The circle sits on the end asked for, filled.</summary>
    /// <param name="circleOnRight">Whether the circle is on the right.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task DrawCircleOnLine_FillsTheChosenEnd(bool circleOnRight)
    {
        const int AboveLine = 4;
        var pixels = ScratchSurface.Draw((canvas, paint) =>
            LineMarkerDrawing.DrawCircleOnLine(canvas, paint, _middle, Size, ScratchSurface.CreateMarkerStyle(), circleOnRight));
        var (here, there) = circleOnRight ? Drawn.Of(Center + Reach, Center - Reach) : Drawn.Of(Center - Reach, Center + Reach);

        using (Assert.Multiple())
        {
            await Assert.That(ScratchSurface.At(pixels, here, Center - AboveLine)).IsEqualTo(SKColors.Red);
            await Assert.That(ScratchSurface.At(pixels, there, Center - AboveLine)).IsEqualTo(SKColors.White);
        }
    }

    /// <summary>The triangle sits at the end asked for, filled, with its base at that end.</summary>
    /// <param name="triangleOnRight">Whether the triangle is on the right.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task DrawTriangleOnLine_FillsTheChosenEnd(bool triangleOnRight)
    {
        const int AboveLine = 6;
        const int FromEnd = 2;
        var pixels = ScratchSurface.Draw((canvas, paint) =>
            LineMarkerDrawing.DrawTriangleOnLine(canvas, paint, _middle, Size, ScratchSurface.CreateMarkerStyle(), triangleOnRight));
        var atRight = ScratchSurface.At(pixels, Center + Reach - FromEnd, Center - AboveLine);
        var atLeft = ScratchSurface.At(pixels, Center - Reach + FromEnd, Center - AboveLine);
        var (here, there) = triangleOnRight ? Drawn.Of(atRight, atLeft) : Drawn.Of(atLeft, atRight);

        using (Assert.Multiple())
        {
            await Assert.That(here).IsEqualTo(SKColors.Red);
            await Assert.That(there).IsEqualTo(SKColors.White);
        }
    }
}
