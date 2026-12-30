// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>CoordinateOffset</c>.</summary>
public sealed class CoordinateOffsetPropertyTests
{
    /// <summary>Checks an offset keeps its parts and compares by both.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Equals_FollowsBothParts()
    {
        var checks = PropertyCheck.Holds(Gen.Select(PrimitiveInputs.Numbers, PrimitiveInputs.Numbers, Drawn.Of), static input =>
        {
            var (x, y) = input;
            CoordinateOffset offset = new(x, y);
            CoordinateOffset same = new(x, y);
            CoordinateOffset other = new(offset.Y, offset.X);
            return offset.X.CompareTo(x) == 0 && offset.Y.CompareTo(y) == 0
                && offset == same && (offset != same).Equals(false) && offset.Equals((object)same) && offset.GetHashCode() == same.GetHashCode()
                && (offset == other) == (x.CompareTo(y) == 0) && !offset.Equals((object)x);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
