// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>FractionRect</c>.</summary>
public sealed partial class FractionRectPropertyTests
{
    /// <summary>Checks a fraction rectangle takes its share of a figure, in columns, rows and cells.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FractionRect_TakesItsShare()
    {
        var checks = PropertyCheck.Holds(
            Gen.Select(
            Gen.Int[1, GeometryModelCases.Two * GeometryModelCases.Two],
            Gen.Int[1, GeometryModelCases.Two * GeometryModelCases.Two],
            Gen.Int[0, GeometryModelCases.Largest],
            Drawn.Of),
            static input =>
        {
            var (columns, rows, choice) = input;
            var column = choice % columns;
            var row = choice % rows;
            var cell = FractionRect.GridCell(column, row, columns, rows);
            var across = FractionRect.Column(column, columns);
            var down = FractionRect.Row(row, rows);
            var made = new FractionRect(cell.Left, cell.Top, cell.Width, cell.Height);
            return made == cell
                && (made != cell) is false
                && GeometryModelCases.Near(cell.Left, column / (double)columns) && GeometryModelCases.Near(cell.Width, 1D / columns)
                && GeometryModelCases.Near(cell.Top, row / (double)rows) && GeometryModelCases.Near(cell.Height, 1D / rows)
                && GeometryModelCases.Near(cell.Right, cell.Left + cell.Width) && GeometryModelCases.Near(cell.Bottom, cell.Top + cell.Height)
                && GeometryModelCases.Near(across.Width, cell.Width) && GeometryModelCases.Near(across.Height, 1)
                && GeometryModelCases.Near(down.Height, cell.Height) && GeometryModelCases.Near(down.Width, 1);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
