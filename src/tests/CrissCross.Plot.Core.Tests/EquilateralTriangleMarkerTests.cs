// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Markers;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the drawing of the triangle markers.</summary>
public sealed class EquilateralTriangleMarkerTests
{
    /// <summary>The side length drawn.</summary>
    private const float Size = 40;

    /// <summary>The middle column and row.</summary>
    private const int Center = (int)ScratchSurface.Middle;

    /// <summary>A row well inside the reach of the lone vertex, and outside the reach of the flat side.</summary>
    private const int NearVertex = 17;

    /// <summary>The middle of the square.</summary>
    private static readonly Pixel _middle = new(ScratchSurface.Middle, ScratchSurface.Middle);

    /// <summary>The radius is the side length over the square root of three.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetRadius_IsSideOverRootThree()
    {
        const double Sides = 3;
        const double Allowed = 0.01;

        await Assert.That((double)EquilateralTriangleMarker.GetRadius(Size)).IsEqualTo(Size / Math.Sqrt(Sides)).Within(Allowed);
    }

    /// <summary>The lone vertex points the way asked for.</summary>
    /// <param name="direction">The direction: -1 is up and 1 is down.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(-1F)]
    [Arguments(1F)]
    public async Task CreatePath_PointsTheChosenWay(float direction)
    {
        const int Vertices = 3;
        const float Half = 0.5F;
        using var path = EquilateralTriangleMarker.CreatePath(_middle, Size, direction);
        var radius = EquilateralTriangleMarker.GetRadius(Size);
        var bounds = path.Bounds;
        var (vertexEdge, flatEdge) = direction > 0 ? Drawn.Of(bounds.Bottom, bounds.Top) : Drawn.Of(bounds.Top, bounds.Bottom);

        using (Assert.Multiple())
        {
            await Assert.That(path.PointCount).IsEqualTo(Vertices);
            await Assert.That(path.GetPoint(0).X).IsEqualTo(ScratchSurface.Middle);
            await Assert.That(vertexEdge).IsEqualTo(ScratchSurface.Middle + (direction * radius));
            await Assert.That(flatEdge).IsEqualTo(ScratchSurface.Middle - (direction * (radius * Half)));
        }
    }

    /// <summary>A filled triangle has its fill at the center; an open one does not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DrawFilled_FillsWhatDrawOpenLeavesEmpty()
    {
        var filled = ScratchSurface.Draw(static (canvas, paint) =>
            EquilateralTriangleMarker.DrawFilled(canvas, paint, _middle, Size, ScratchSurface.CreateMarkerStyle(), -1));
        var open = ScratchSurface.Draw(static (canvas, paint) =>
            EquilateralTriangleMarker.DrawOpen(canvas, paint, _middle, Size, ScratchSurface.CreateMarkerStyle(), -1));

        using (Assert.Multiple())
        {
            await Assert.That(ScratchSurface.At(filled, Center, Center)).IsEqualTo(SKColors.Red);
            await Assert.That(ScratchSurface.At(open, Center, Center)).IsEqualTo(SKColors.White);
            await Assert.That(ScratchSurface.Ink(open)).IsGreaterThan(0);
        }
    }

    /// <summary>The spokes run from the center toward the vertex.</summary>
    /// <param name="direction">The direction of the lone spoke.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(-1F)]
    [Arguments(1F)]
    public async Task DrawSpokes_PointsTheChosenWay(float direction)
    {
        var pixels = ScratchSurface.Draw((canvas, paint) =>
            EquilateralTriangleMarker.DrawSpokes(canvas, paint, _middle, Size, ScratchSurface.CreateMarkerStyle(), direction));
        var offset = (int)(direction * NearVertex);

        using (Assert.Multiple())
        {
            await Assert.That(ScratchSurface.At(pixels, Center, Center + offset)).IsNotEqualTo(SKColors.White);
            await Assert.That(ScratchSurface.At(pixels, Center, Center - offset)).IsEqualTo(SKColors.White);
        }
    }
}
