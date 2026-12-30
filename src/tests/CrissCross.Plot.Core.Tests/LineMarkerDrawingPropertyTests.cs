// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.Markers;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks that the markers on the two ends of a line are mirror images.</summary>
public sealed class LineMarkerDrawingPropertyTests
{
    /// <summary>The most pixels on a rounded edge that may differ between mirror images.</summary>
    private const int EdgePixels = 6;

    /// <summary>The marker sizes, which fit the square with room for a circle past the ends.</summary>
    private static readonly Gen<int> _sizes = Gen.Int[4, 40];

    /// <summary>The middle of the square.</summary>
    private static readonly Pixel _middle = new(ScratchSurface.Middle, ScratchSurface.Middle);

    /// <summary>A circle on the left is the mirror image of a circle on the right.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DrawCircleOnLine_SidesMirror() =>
        await Assert.That(PropertyCheck.Holds(_sizes, static size => ScratchSurface.CountNotMirrored(Circle(size, true), Circle(size, false), true) <= EdgePixels))
            .IsGreaterThan(0);

    /// <summary>A triangle on the left is the mirror image of a triangle on the right.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DrawTriangleOnLine_SidesMirror() =>
        await Assert.That(PropertyCheck.Holds(_sizes, static size => ScratchSurface.CountNotMirrored(Triangle(size, true), Triangle(size, false), true) <= EdgePixels))
            .IsGreaterThan(0);

    /// <summary>Draws a circle on a line.</summary>
    /// <param name="size">The size.</param>
    /// <param name="onRight">Whether the circle is on the right.</param>
    /// <returns>The pixels.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static SkiaSharp.SKColor[] Circle(int size, bool onRight) => ScratchSurface.Draw((canvas, paint) =>
        LineMarkerDrawing.DrawCircleOnLine(canvas, paint, _middle, size, ScratchSurface.CreateMarkerStyle(), onRight));

    /// <summary>Draws a triangle on a line.</summary>
    /// <param name="size">The size.</param>
    /// <param name="onRight">Whether the triangle is on the right.</param>
    /// <returns>The pixels.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static SkiaSharp.SKColor[] Triangle(int size, bool onRight) => ScratchSurface.Draw((canvas, paint) =>
        LineMarkerDrawing.DrawTriangleOnLine(canvas, paint, _middle, size, ScratchSurface.CreateMarkerStyle(), onRight));
}
