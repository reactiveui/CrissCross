// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Pixel</c>.</summary>
public sealed partial class PixelPropertyTests
{
    /// <summary>Checks a pixel keeps its parts, and the named pixels hold what their names say.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task XAndY_HoldWhatTheyWereGiven()
    {
        var checks = PropertyCheck.Holds(Gen.Select(PrimitiveInputs.Numbers, PrimitiveInputs.Numbers, Drawn.Of), static input =>
        {
            var (x, y) = input;
            Pixel pixel = new(x, y);
            Pixel wide = new((double)x, y);
            var moved = pixel with { X = y, Y = x };
            return pixel.X.CompareTo(x) == 0 && pixel.Y.CompareTo(y) == 0 && wide == pixel && wide.GetHashCode() == pixel.GetHashCode()
                && moved.X.CompareTo(y) == 0 && moved.Y.CompareTo(x) == 0
                && float.IsNaN(Pixel.NaN.X) && float.IsNaN(Pixel.NaN.Y)
                && Pixel.Zero + pixel == pixel
                && !pixel.Equals((object)x);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
