// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.GeometryCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>PixelLine</c>.</summary>
public sealed partial class PixelLinePropertyTests
{
    /// <summary>Checks a line moved back keeps its length and direction, and moves away from its tip.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BackedUpLines_MoveAwayFromTheTip()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Fours, Gen.Int[0, GeometryCases.Maximum], Drawn.Of), static input =>
        {
            var ((x1, y1, x2, y2), distance) = input;
            PixelLine line = new(x1, y1, x2, y2);
            var moved = line.BackedUpBy(distance);
            var expected = line.Length > 0 ? line.Length + distance : 0;
            return GeometryCases.IsNear(moved.Length, line.Length)
                && GeometryCases.IsNear(moved.Pixel1.DistanceFrom(line.Pixel2), expected)
                && GeometryCases.IsNear(moved.Pixel1.DistanceFrom(line.Pixel1), line.Length > 0 ? distance : 0);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a line's measurements agree with its two points.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task LineMeasurements_AgreeWithTheirPoints()
    {
        var checks = PropertyCheck.Holds(Fours, static input =>
        {
            var (x1, y1, x2, y2) = input;
            CoordinateLine line = new(new Coordinates(x1, y1), new Coordinates(x2, y2));
            PixelLine pixels = new(new Pixel(x1, y1), new Pixel(x2, y2));
            var box = line.BoundingBox();
            return line.Reversed().Start == line.End
                && GeometryCases.IsNear(line.Length, line.Start.Distance(line.End))
                && GeometryCases.IsNear(pixels.Length, line.Length)
                && box.Contains(line.Start) && box.Contains(line.End) && box.Contains(line.Center)
                && GeometryCases.IsNear(line.Center.X, pixels.Center.X)
                && line.WithDelta(1, 1).Start == line.Start.WithDelta(1, 1)
                && (x1 == x2 || GeometryCases.IsNear(Math.Tan(line.SlopeRadians), line.Slope))
                && (x1 == x2 || GeometryCases.IsNear(line.SlopeDegrees, pixels.SlopeDegrees))
                && GeometryCases.IsNear(pixels.AngleDegrees, Angle.FromRadians(pixels.AngleRadians).Degrees)
                && GeometryCases.IsNear(pixels.DeltaX, pixels.XSpan) && GeometryCases.IsNear(pixels.DeltaY, pixels.YSpan)
                && line.ToString().StartsWith(nameof(CoordinateLine), StringComparison.Ordinal)
                && pixels.ToString().StartsWith(nameof(PixelLine), StringComparison.Ordinal);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
