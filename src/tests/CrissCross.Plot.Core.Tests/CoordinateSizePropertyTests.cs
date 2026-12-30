// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>CoordinateSize</c>.</summary>
public sealed class CoordinateSizePropertyTests
{
    /// <summary>Checks a size keeps its sides, covers their product and compares by both.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AreaAndEquals_FollowWidthAndHeight()
    {
        var checks = PropertyCheck.Holds(Gen.Select(PrimitiveInputs.Numbers, PrimitiveInputs.Numbers, Drawn.Of), static input =>
        {
            var (width, height) = input;
            CoordinateSize size = new(width, height);
            CoordinateSize same = new(width, height);
            var other = size with { Width = size.Height, Height = size.Width };
            return size.Width.CompareTo(width) == 0 && size.Height.CompareTo(height) == 0
                && size.Area.CompareTo((double)width * height) == 0
                && size == same && (size != same).Equals(false) && size.Equals((object)same) && size.GetHashCode() == same.GetHashCode()
                && (size == other) == (width.CompareTo(height) == 0) && !size.Equals((object)width);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
