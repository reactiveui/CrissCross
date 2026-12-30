// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Grid</c>.</summary>
public sealed partial class GridPropertyTests
{
    /// <summary>Checks plots take equal cells, row by row, and more plots than cells are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetSubplotRectangles_FillCellsByRows()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, 4], Gen.Int[1, 4], Gen.Int[1, 8], static (a, b, c) => new GridCase(a, b, c)), static input =>
        {
            var plots = new SubplotCollection();
            for (var i = 0; i < input.Total; i++)
            {
                plots.Add(new());
            }

            var figure = new PixelRect(0, PictureSide, PictureSide, 0);
            var grid = new MultiplotLayouts.Grid(input.Rows, input.Columns);
            if (input.Total > input.Rows * input.Columns)
            {
                return Refuses<ArgumentException>(() => _ = grid.GetSubplotRectangles(plots, figure));
            }

            var cells = grid.GetSubplotRectangles(plots, figure);
            var width = (float)PictureSide / input.Columns;
            var height = (float)PictureSide / input.Rows;
            var right = cells.Length == input.Total;
            for (var i = 0; right && i < cells.Length; i++)
            {
                var row = Math.DivRem(i, input.Columns, out var column);
                right = Math.Abs(cells[i].Left - (column * width)) < OneHalf && Math.Abs(cells[i].Top - (row * height)) < OneHalf
                    && Math.Abs(cells[i].Width - width) < OneHalf && Math.Abs(cells[i].Height - height) < OneHalf;
            }

            return right;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A grid and the plots in it.</summary>
    /// <param name="Rows">The rows.</param>
    /// <param name="Columns">The columns.</param>
    /// <param name="Total">The plots.</param>
    private readonly record struct GridCase(int Rows, int Columns, int Total);
}
