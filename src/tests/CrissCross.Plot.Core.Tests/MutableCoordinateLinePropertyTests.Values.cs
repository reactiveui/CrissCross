// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>MutableCoordinateLine</c>.</summary>
public sealed partial class MutableCoordinateLinePropertyTests
{
    /// <summary>Checks moving the ends of a line moves its bounds with them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PointsAndUpdate_MoveTheBounds()
    {
        var checks = PropertyCheck.Holds(Gen.Select(PrimitiveInputs.Whole, PrimitiveInputs.Whole, PrimitiveInputs.Whole, PrimitiveInputs.Whole, Drawn.Of), static input =>
        {
            var (x1, y1, x2, y2) = input;
            Coordinates first = new(x1, y1);
            Coordinates second = new(x2, y2);
            MutableCoordinateLine line = new() { Point1 = first, Point2 = second };
            var limits = line.AxisLimits;
            var bounded = line.Point1 == first && line.Point2 == second
                && line.XMin.CompareTo(Math.Min(x1, x2)) == 0 && line.XMax.CompareTo(Math.Max(x1, x2)) == 0
                && line.YMin.CompareTo(Math.Min(y1, y2)) == 0 && line.YMax.CompareTo(Math.Max(y1, y2)) == 0
                && limits.Left.CompareTo(line.XMin) == 0 && limits.Right.CompareTo(line.XMax) == 0
                && limits.Bottom.CompareTo(line.YMin) == 0 && limits.Top.CompareTo(line.YMax) == 0;
            CoordinateLine flipped = new(second, first);
            line.Update(flipped);
            return bounded && line.Point1 == second && line.Point2 == first && line.CoordinateLine == flipped;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
