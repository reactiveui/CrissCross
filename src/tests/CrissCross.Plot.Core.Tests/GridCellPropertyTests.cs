// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>GridCell</c>.</summary>
public sealed partial class GridCellPropertyTests
{
    /// <summary>The most rows or columns to try.</summary>
    private const int MaximumSide = 7;

    /// <summary>Checks the parts of a divided figure fill it without gaps.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FractionRect_CellsFillTheFigure()
    {
        const float Width = 300;
        const float Height = 200;
        const float PixelTolerance = 0.01F;
        var inputs =
            from columns in Gen.Int[1, MaximumSide]
            from rows in Gen.Int[1, MaximumSide]
            from column in Gen.Int[0, columns - 1]
            from row in Gen.Int[0, rows - 1]
            select Drawn.Of(columns, rows, column, row);
        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (columns, rows, column, row) = input;
            var cell = FractionRect.GridCell(column, row, columns, rows).GetPixelRect(Width, Height);
            var left = FractionRect.Column(column, columns).GetPixelRect(new(0, Width, Height, 0));
            var top = FractionRect.Row(row, rows).GetPixelRect(Width, Height);
            return Math.Abs(cell.Left - (Width * column / columns)) < PixelTolerance && Math.Abs(cell.Right - (Width * (column + 1) / columns)) < PixelTolerance
                && Math.Abs(cell.Top - (Height * row / rows)) < PixelTolerance && Math.Abs(cell.Bottom - (Height * (row + 1) / rows)) < PixelTolerance
                && Math.Abs(left.Left - cell.Left) < PixelTolerance && Math.Abs(left.Height - Height) < PixelTolerance
                && Math.Abs(top.Top - cell.Top) < PixelTolerance && Math.Abs(top.Width - Width) < PixelTolerance;
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(FractionRect.Full.GetPixelRect(Width, Height).Width).IsEqualTo(Width);
    }
}
