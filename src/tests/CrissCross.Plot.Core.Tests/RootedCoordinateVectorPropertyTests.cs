// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Numerics;
using CrissCross.Tests;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>RootedCoordinateVector</c>.</summary>
public sealed partial class RootedCoordinateVectorPropertyTests
{
    /// <summary>Checks vectors at a point report their direction and length.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RootedVectors_ReportDirectionAndLength()
    {
        var checks = PropertyCheck.Holds(ValueCases.Numbers, static input =>
        {
            var (a, b, c, d) = input;
            RootedPixelVector pixels = new(new(a, b), new Vector2(c, d));
            RootedCoordinateVector coordinates = new(new(a, b), new Vector2(c, d));
            var length = Math.Sqrt((c * c) + (d * d));
            var direction = Math.Atan2(d, c);
            var ok = pixels.Point.Equals(new(a, b)) && ValueCases.Near(pixels.Vector.X, c) && ValueCases.Near(pixels.Angle, direction) && ValueCases.Near(pixels.Magnitude, length)
                && ValueCases.Near(pixels.MagnitudeSquared, (c * c) + (d * d))
                && ValueCases.Near(coordinates.Angle, direction) && ValueCases.Near(coordinates.Magnitude, length) && ValueCases.Near(coordinates.MagnitudeSquared, (c * c) + (d * d));
            pixels = pixels with { Point = new(c, d) };
            pixels = pixels with { Vector = new(a, b) };
            return ok && pixels.Point.Equals(new(c, d)) && ValueCases.Near(pixels.Vector.Y, b);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
