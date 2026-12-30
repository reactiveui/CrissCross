// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>CellIndex</c>.</summary>
public sealed class CellIndexPropertyTests
{
    /// <summary>Checks two cells are equal exactly when both of their numbers are.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task XAndY_DecideEquality()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Whole, Whole, static (a, b) => new CellCase(a, b)), static input =>
        {
            var item = new CellIndex(input.Column, input.Row);
            return item == new CellIndex(input.Column, input.Row) && item != item with { X = input.Column + 1 } && item != item with { Y = input.Row + 1 }
                && item.X == input.Column && item.Y == input.Row && (item == new CellIndex(input.Row, input.Column)) == (input.Column == input.Row);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A cell.</summary>
    /// <param name="Column">The column.</param>
    /// <param name="Row">The row.</param>
    private readonly record struct CellCase(int Column, int Row);
}
