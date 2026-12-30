// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables.Interactive;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the handles on the points of any line.</summary>
public sealed class LineEndpointHandlesPropertyTests
{
    /// <summary>Checks the handle found is the first of the two points that the rectangle holds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LineEndpointHandles_Find_PicksTheFirstPointHeld()
    {
        var values = Gen.Int[-5, 5];
        var points = Gen.Select(values, values, values, values, Drawn.Of);
        var rects = Gen.Select(values, values, values, values, Drawn.Of);
        InteractiveLineSegment parent = new();

        await Assert.That(PropertyCheck.Holds(Gen.Select(points, rects, Drawn.Of), input =>
        {
            var ((x1, y1, x2, y2), (left, right, bottom, top)) = input;
            MutableCoordinateLine line = new() { Point1 = new(x1, y1), Point2 = new(x2, y2) };
            CoordinateRect rect = new(left, right, bottom, top);
            var expected = -1;
            if (rect.Contains(line.Point2))
            {
                expected = LineEndpointHandles.SecondPoint;
            }

            if (rect.Contains(line.Point1))
            {
                expected = LineEndpointHandles.FirstPoint;
            }

            return (LineEndpointHandles.Find(parent, Cursor.Hand, line, rect)?.Index ?? -1) == expected;
        })).IsGreaterThan(0);
    }
}
