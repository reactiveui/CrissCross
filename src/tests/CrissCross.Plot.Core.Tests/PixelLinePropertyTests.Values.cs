// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>PixelLine</c>.</summary>
public sealed partial class PixelLinePropertyTests
{
    /// <summary>Checks a line keeps its ends, compares by them and crosses the axis where its slope says.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EqualsAndYIntercept_FollowTheEnds()
    {
        var checks = PropertyCheck.Holds(Gen.Select(PrimitiveInputs.Whole, PrimitiveInputs.Whole, PrimitiveInputs.Whole, PrimitiveInputs.Whole, Drawn.Of), static input =>
        {
            var (x1, y1, x2, y2) = input;
            PixelLine line = new(x1, y1, x2, y2);
            PixelLine same = new(new Pixel(x1, y1), new Pixel(x2, y2));
            var moved = line.WithDelta(1, 0);
            var slope = x1.CompareTo(x2) == 0 ? float.NaN : (y2 - y1) / (x2 - x1);
            return line == same && (line != same).Equals(false) && line.Equals((object)same) && line.GetHashCode() == same.GetHashCode()
                && line != moved && !line.Equals((object)x1)
                && line.X1.CompareTo(x1) == 0 && line.Y1.CompareTo(y1) == 0 && line.X2.CompareTo(x2) == 0 && line.Y2.CompareTo(y2) == 0
                && moved.X1.CompareTo(x1 + 1) == 0 && moved.X2.CompareTo(x2 + 1) == 0 && moved.Y1.CompareTo(y1) == 0 && moved.Y2.CompareTo(y2) == 0
                && line.YIntercept.CompareTo(y1 - (slope * x1)) == 0
                && line.Y().CompareTo((slope * 0) + line.YIntercept) == 0
                && (x1.CompareTo(x2) == 0 || line.Y(x2).CompareTo((slope * x2) + line.YIntercept) == 0);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
