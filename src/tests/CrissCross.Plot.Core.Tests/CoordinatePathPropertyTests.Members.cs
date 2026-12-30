// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>CoordinatePath</c>.</summary>
public sealed partial class CoordinatePathPropertyTests
{
    /// <summary>Checks paths over the same points that close alike are equal and hash alike.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EqualsAndGetHashCode_FollowThePointsAndClosing()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Select(Whole, Whole, static (x, y) => new Coordinates(x, y)).Array[0, Four], Gen.Bool, Drawn.Of), static input =>
        {
            var path = new CoordinatePath(input.First, input.Second);
            var same = new CoordinatePath(input.First, input.Second);
            return path.Equals(same) && path.GetHashCode() == same.GetHashCode() && !path.Equals(new(input.First, !input.Second));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
