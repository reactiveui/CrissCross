// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>CoordinateScaling</c>.</summary>
public sealed class CoordinateScalingPropertyTests
{
    /// <summary>Checks two scalings are equal exactly when every factor and offset is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FactorsAndOffsets_DecideEquality()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Whole, Whole, static (a, b) => new ScaleCase(a, b)), static input =>
        {
            var item = new CoordinateScaling(input.Factor, input.Offset, input.Factor + 1, input.Offset + 1);
            return item == new CoordinateScaling(input.Factor, input.Offset, input.Factor + 1, input.Offset + 1)
                && item != item with { FactorX = input.Factor - 1 } && item != item with { OffsetX = input.Offset - 1 }
                && item != item with { FactorY = input.Factor } && item != item with { OffsetY = input.Offset }
                && Exactly.Same(item.FactorX, input.Factor) && Exactly.Same(item.OffsetX, input.Offset)
                && Exactly.Same(item.FactorY, input.Factor + 1) && Exactly.Same(item.OffsetY, input.Offset + 1);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A factor and an offset.</summary>
    /// <param name="Factor">The factor.</param>
    /// <param name="Offset">The offset.</param>
    private readonly record struct ScaleCase(int Factor, int Offset);
}
