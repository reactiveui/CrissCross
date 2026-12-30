// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.StarAxes;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.StarAxisCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>CircularStarAxis</c>.</summary>
public sealed class CircularStarAxisTests
{
    /// <summary>Checks both kinds of axis draw their rings without being styled first.</summary>
    /// <param name="isPolygon">Whether the rings are polygons.</param>
    /// <param name="ring">The size of the ring.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MatrixDataSource]
    public async Task Rings_AreDrawnByDefault([Matrix(true, false)] bool isPolygon, [Matrix(0.25, 0.5, 1)] double ring)
    {
        const double HalfTurn = 0.5;
        IStarAxis axis = isPolygon ? new PolygonalStarAxis() : new CircularStarAxis();
        using var plot = new Plot();
        plot.HideAxesAndGrid();
        _ = plot.Add.Plottable(new StarAxisItem(axis, SpokeCount));
        plot.Axes.SetLimits(-StarAxisCases.Limit, StarAxisCases.Limit, -StarAxisCases.Limit, StarAxisCases.Limit);
        using var picture = new SKBitmap(StarAxisCases.Size, StarAxisCases.Size);
        using var canvas = new SKCanvas(picture);
        plot.Render(canvas, StarAxisCases.Size, StarAxisCases.Size);
        canvas.Flush();

        // Four spokes make a square ring, whose sides are closer to the center than its corners.
        var distance = isPolygon ? ring * Math.Sqrt(HalfTurn) : ring;
        var pixel = plot.GetPixel(new(distance, 0));
        await Assert.That(HasInk(picture, pixel)).IsTrue();
        await Assert.That(HasInk(picture, plot.GetPixel(new(StarAxisCases.Limit, 0)))).IsFalse();
    }
}
