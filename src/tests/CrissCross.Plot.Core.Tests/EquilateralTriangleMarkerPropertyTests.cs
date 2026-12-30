// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Markers;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the shape of the triangle markers for any size and center.</summary>
public sealed class EquilateralTriangleMarkerPropertyTests
{
    /// <summary>The rounding allowed on a coordinate.</summary>
    private const float Tolerance = 0.01F;

    /// <summary>Centers and side lengths.</summary>
    private static readonly Gen<Drawn<float, float, float>> _inputs = Gen.Select(Gen.Float[-500F, 500F], Gen.Float[-500F, 500F], Gen.Float[0.5F, 200F], Drawn.Of);

    /// <summary>The up and down triangles are mirror images about the center row.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreatePath_UpAndDownMirror() =>
        await Assert.That(PropertyCheck.Holds(_inputs, static input =>
        {
            using var up = EquilateralTriangleMarker.CreatePath(new(input.First, input.Second), input.Third, -1);
            using var down = EquilateralTriangleMarker.CreatePath(new(input.First, input.Second), input.Third, 1);
            for (var i = 0; i < up.PointCount; i++)
            {
                var a = up.GetPoint(i);
                var b = down.GetPoint(i);
                if (a.X.CompareTo(b.X) != 0 || Math.Abs((a.Y - input.Second) + (b.Y - input.Second)) > Tolerance)
                {
                    return false;
                }
            }

            return true;
        })).IsGreaterThan(0);

    /// <summary>Every vertex is one radius from the center, and every side is the size long.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreatePath_IsEquilateral() =>
        await Assert.That(PropertyCheck.Holds(_inputs, static input =>
        {
            const float Relative = 0.002F;
            using var path = EquilateralTriangleMarker.CreatePath(new(input.First, input.Second), input.Third, -1);
            var allowed = Tolerance + (input.Third * Relative);
            for (var i = 0; i < path.PointCount; i++)
            {
                var a = path.GetPoint(i);
                var b = path.GetPoint((i + 1) % path.PointCount);
                if (Math.Abs(SkiaSharp.SKPoint.Distance(a, b) - input.Third) > allowed)
                {
                    return false;
                }
            }

            return true;
        })).IsGreaterThan(0);
}
