// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.MultiplotLayouts;
using CrissCross.Tests;
using CsCheck;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>CustomGrid</c>.</summary>
public sealed class CustomGridPropertyTests
{
    /// <summary>The most rows or columns in a grid.</summary>
    private const int MaximumCells = 12;

    /// <summary>The largest position of a figure on its canvas.</summary>
    private const int MaximumOffset = 200;

    /// <summary>The smallest side of a figure.</summary>
    private const int MinimumSide = 50;

    /// <summary>The largest side of a figure.</summary>
    private const int MaximumSide = 1_000;

    /// <summary>The largest rounding error allowed, in pixels.</summary>
    private const float Tolerance = 0.01F;

    /// <summary>Makes figures, some of which do not start at the corner of their canvas.</summary>
    private static readonly Gen<PixelRect> _figures =
        from left in Gen.Int[0, MaximumOffset]
        from top in Gen.Int[0, MaximumOffset]
        from width in Gen.Int[MinimumSide, MaximumSide]
        from height in Gen.Int[MinimumSide, MaximumSide]
        select new PixelRect(left, left + width, top + height, top);

    /// <summary>Checks every cell of a grid is where its row and column say.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Grids_PlaceCellsByRowAndColumn()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, MaximumCells], Gen.Int[1, MaximumCells], _figures, Drawn.Of), static input =>
        {
            var (rows, columns, figure) = input;
            var plots = CreatePlots((rows * columns) + 1);
            plots.RemoveAt(0);
            var custom = new CustomGrid();
            for (var i = 0; i < plots.Count; i++)
            {
                custom.Set(plots.GetPlot(i), new(i / columns, i % columns, rows, columns));
            }

            var cells = new Grid(rows, columns).GetSubplotRectangles(plots, figure);
            var customCells = custom.GetSubplotRectangles(plots, figure);
            var isPlaced = true;
            for (var i = 0; i < cells.Length; i++)
            {
                var row = i / columns;
                var column = i % columns;
                var expected = new PixelRect(
                    figure.Left + (figure.Width * column / columns),
                    figure.Left + (figure.Width * (column + 1) / columns),
                    figure.Top + (figure.Height * (row + 1) / rows),
                    figure.Top + (figure.Height * row / rows));
                isPlaced &= IsClose(cells[i], expected) && IsClose(customCells[i], expected);
            }

            return isPlaced && IsClose(new GridCell(0, 0, rows, columns, rows, columns).GetRect(figure), figure);
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(new CustomGrid().GetSubplotRectangles(CreatePlots(1), new(0, 1, 1, 0))[0].HasArea).IsFalse();
    }

    /// <summary>Creates plots.</summary>
    /// <param name="count">The number of plots.</param>
    /// <returns>The plots.</returns>
    private static SubplotCollection CreatePlots(int count)
    {
        var plots = new SubplotCollection();
        for (var i = 0; i < count; i++)
        {
            plots.Add(new());
        }

        return plots;
    }

    /// <summary>Compares two rectangles, allowing for rounding.</summary>
    /// <param name="actual">The rectangle found.</param>
    /// <param name="expected">The rectangle wanted.</param>
    /// <returns>Whether they match.</returns>
    private static bool IsClose(PixelRect actual, PixelRect expected) =>
        Math.Abs(actual.Left - expected.Left) < Tolerance
        && Math.Abs(actual.Right - expected.Right) < Tolerance
        && Math.Abs(actual.Bottom - expected.Bottom) < Tolerance
        && Math.Abs(actual.Top - expected.Top) < Tolerance;
}
