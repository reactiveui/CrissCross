// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>TriangularTick</c>.</summary>
public sealed class TriangularTickPropertyTests
{
    /// <summary>Checks two ticks are equal exactly when their point and label are.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PointAndLabel_DecideEquality()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Whole, Whole, static (a, b) => new Coordinates(a, b)), static input =>
        {
            var item = new TriangularTick(input, "a");
            return item == new TriangularTick(input, "a") && item != item with { Point = new(input.X + 1, input.Y) } && item != item with { Label = "b" }
                && item.Point == input && item.Label.Length == 1;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
