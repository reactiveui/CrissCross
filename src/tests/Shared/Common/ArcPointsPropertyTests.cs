// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>CsCheck properties for <see cref="ArcPoints"/>.</summary>
public sealed class ArcPointsPropertyTests
{
    /// <summary>A point lies on the ellipse, and the two directions mirror each other left to right.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task At_LiesOnTheEllipseAndMirrorsByDirection() =>
        await Assert.That(static () => Gen.Select(Gen.Double[-720D, 720D], Gen.Double[1D, 500D], Gen.Double[1D, 500D], Drawn.Of)
            .Sample(static (angle, horizontal, vertical) =>
            {
                const double tolerance = 1e-6;
                var clockwise = ArcPoints.At(angle, false, horizontal, vertical);
                var counter = ArcPoints.At(angle, true, horizontal, vertical);
                var x = (clockwise.X - horizontal) / horizontal;
                var y = (clockwise.Y - vertical) / vertical;
                return Math.Abs((x * x) + (y * y) - 1D) < tolerance
                    && Math.Abs(clockwise.X + counter.X - (horizontal + horizontal)) < tolerance
                    && Math.Abs(clockwise.Y - counter.Y) < tolerance;
            })).ThrowsNothing();
}
