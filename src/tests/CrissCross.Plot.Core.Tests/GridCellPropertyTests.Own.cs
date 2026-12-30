// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>GridCell</c>.</summary>
public sealed partial class GridCellPropertyTests
{
    /// <summary>Checks each cell of a grid takes its share of the figure.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetRect_IsTheCellOfTheFigure()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, Six], Gen.Int[1, Six], Gen.Int[0, Reach], static (rows, columns, pick) => new CellCase(rows, columns, pick)), static input =>
        {
            var row = input.Pick % input.Rows;
            var column = input.Pick % input.Columns;
            var figure = new PixelRect(0, Reach * input.Columns, Reach * input.Rows, 0);
            var rect = new GridCell(row, column, input.Rows, input.Columns).GetRect(figure);
            return Math.Abs(rect.Left - (column * Reach)) < OneHalf && Math.Abs(rect.Top - (row * Reach)) < OneHalf
                && Math.Abs(rect.Width - Reach) < OneHalf && Math.Abs(rect.Height - Reach) < OneHalf;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A grid and a cell of it.</summary>
    /// <param name="Rows">The rows.</param>
    /// <param name="Columns">The columns.</param>
    /// <param name="Pick">Picks the cell.</param>
    private readonly record struct CellCase(int Rows, int Columns, int Pick);
}
