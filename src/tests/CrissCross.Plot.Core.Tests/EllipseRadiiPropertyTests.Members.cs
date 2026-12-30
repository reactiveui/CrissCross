// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>EllipseRadii</c>.</summary>
public sealed class EllipseRadiiPropertyTests
{
    /// <summary>Checks two pairs of radii are equal exactly when both radii are.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task XAndY_DecideEquality()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Whole, Whole, static (a, b) => new Coordinates(a, b)), static input =>
        {
            var item = new EllipseRadii(input.X, input.Y);
            return item == new EllipseRadii(input.X, input.Y) && item != item with { X = input.X + 1 } && item != item with { Y = input.Y + 1 }
                && (item == new EllipseRadii(input.Y, input.X)) == Exactly.Same(input.X, input.Y);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
