// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Numerics;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>RootedPixelVector</c>.</summary>
public sealed class RootedPixelVectorPropertyTests
{
    /// <summary>Checks a vector keeps its root, measures itself and compares by root and direction.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MagnitudeAndEquals_FollowRootAndVector()
    {
        var checks = PropertyCheck.Holds(Gen.Select(PrimitiveInputs.Whole, PrimitiveInputs.Whole, PrimitiveInputs.Whole, PrimitiveInputs.Whole, Drawn.Of), static input =>
        {
            var (x, y, across, up) = input;
            Pixel root = new(x, y);
            Vector2 direction = new(across, up);
            RootedPixelVector vector = new(root, direction);
            var same = vector with { };
            var moved = vector with { Point = new(x + 1, y) };
            return vector.Point == root && vector.Vector == direction
                && vector.MagnitudeSquared.CompareTo((across * across) + (up * up)) == 0
                && vector.Magnitude.CompareTo(MathF.Sqrt((across * across) + (up * up))) == 0
                && vector.Angle.CompareTo((float)Math.Atan2(up, across)) == 0
                && vector == same && (vector != same).Equals(false) && vector.Equals((object)same) && vector.GetHashCode() == same.GetHashCode()
                && vector != moved && !vector.Equals((object)direction);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
