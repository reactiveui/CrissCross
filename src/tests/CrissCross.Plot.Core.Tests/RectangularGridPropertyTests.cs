// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Triangulation;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.SmallCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks a grid lists its cells row by row.</summary>
public sealed partial class RectangularGridPropertyTests
{
    /// <summary>The largest side of a grid.</summary>
    private const int Maximum = 6;

    /// <summary>Checks the row count and that listing the grid gives each row in turn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Enumeration_GoesRowByRow()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, Maximum], Gen.Int[0, Maximum], Drawn.Of), static input =>
        {
            var (rows, columns) = input;
            RectangularGrid<int> grid = new(rows, columns);
            for (var row = 0; row < rows; row++)
            {
                for (var column = 0; column < columns; column++)
                {
                    grid[row, column] = (row * columns) + column;
                }
            }

            var next = 0;
            foreach (var value in grid)
            {
                if (value != next)
                {
                    return false;
                }

                next++;
            }

            return grid.RowCount == rows && next == rows * columns;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a grid holds its rows, and refuses ragged rows and places outside it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RectangularGrid_HoldsItsRows()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, SmallCases.Maximum], Gen.Int[1, SmallCases.Maximum], Drawn.Of), static input =>
        {
            var (rows, columns) = input;
            var jagged = new int[rows][];
            for (var row = 0; row < rows; row++)
            {
                jagged[row] = new int[columns];
                jagged[row][columns - 1] = row;
            }

            var grid = new RectangularGrid<int>(jagged);
            return Drawn.Of(grid.GetLength(0), grid.GetLength(1), grid[rows - 1, columns - 1]) == Drawn.Of(rows, columns, rows - 1)
                && SmallCases.Refuses<ArgumentOutOfRangeException>(() => grid[rows, 0])
                && SmallCases.Refuses<ArgumentOutOfRangeException>(() => grid[0, columns])
                && SmallCases.Refuses<ArgumentOutOfRangeException>(() => grid.GetLength(Dimensions))
                && SmallCases.Refuses<ArgumentException>(() => new RectangularGrid<int>([jagged[0], new int[columns + 1]]))
                && SmallCases.Refuses<ArgumentException>(static () => new RectangularGrid<int>([null!]))
                && SmallCases.Refuses<ArgumentException>(() => new RectangularGrid<int>([jagged[0], null!]));
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(new RectangularGrid<int>([]).ColumnCount).IsEqualTo(0);
    }

    /// <summary>Checks lines over a grid are left as traced only when asked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GridContours_AreTurnedOnlyWhenAsked()
    {
        var turnedRound = 0;
        var checks = PropertyCheck.Holds(Gen.Int[0, ContourCases.Corners].Array[ContourCases.Corners * ContourCases.Corners], heights =>
        {
            RectangularGrid<Coordinates3d> grid = new(ContourCases.Corners, ContourCases.Corners);
            for (var index = 0; index < heights.Length; index++)
            {
                var row = index / ContourCases.Corners;
                var column = index % ContourCases.Corners;
                grid[row, column] = new(column, row, heights[index]);
            }

            double[] levels = [1.0 + (1.0 / ContourCases.Corners)];
            var traced = RectangularGrid.GetContourLines(grid, levels, false);
            var turned = RectangularGrid.GetContourLines(grid, levels);
            var fixedAfter = RectangularGrid.FixContourDirections([.. traced]);
            var changed = false;
            var ok = traced.Count == turned.Count;
            for (var index = 0; ok && index < turned.Count; index++)
            {
                var points = turned[index].Path.Points;
                changed |= !traced[index].Path.Points.SequenceEqual(points);
                ok = fixedAfter[index].Path.Points.SequenceEqual(points)
                    && (points[0] == points[^1] ? Array.TrueForAll([.. points], point => point.Y <= points[0].Y) : points[0].X <= points[^1].X);
            }

            turnedRound += changed ? 1 : 0;
            return ok;
        });
        await Assert.That(checks).IsGreaterThan(0);

        // Some of the lines must have been traced the other way, or the choice made no difference.
        await Assert.That(turnedRound).IsGreaterThan(0);
    }

    /// <summary>Checks the helpers that search and scale data, and grids that are copied and listed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DataHelpers_SearchScaleAndCopy()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[1, SharedRemainingContractCases.Most], Gen.Int[1, SharedRemainingContractCases.Most], Drawn.Of), static input =>
        {
            var (a, b) = input;
            using var plot = new Plot();
            double[] xs = [0, 1, SharedRemainingContractCases.Half];
            var scatter = plot.Add.Scatter(xs, xs);
            plot.Axes.SetLimits(0, SharedRemainingContractCases.Half, 0, SharedRemainingContractCases.Half);
            plot.RenderInMemory(SharedRemainingContractCases.Side, SharedRemainingContractCases.Side);
            var info = plot.RenderManager.LastRender;
            var data = (IDataSource)scatter.Data;
            var nearest = DataSourceUtilities.GetNearestFast(data, new(1, 1), info, SharedRemainingContractCases.Side);
            var nearestX = DataSourceUtilities.GetNearestXFast(data, new(1, 1), info, SharedRemainingContractCases.Side);

            RectangularGrid<int> grid = new([[a, b], [b, a]]);
            var copy = grid.Clone();
            var total = 0;
            foreach (var value in grid)
            {
                total += value;
            }

            return Math.Abs(DataSourceUtilities.ScaleXY((double)a, b, a) - ((a * (double)b) + a)) < SharedRemainingContractCases.Tolerance
                && nearest.Index == 1 && nearestX.Index == 1 && grid.Length == SharedRemainingContractCases.Half + SharedRemainingContractCases.Half && copy.Length == grid.Length
                && !ReferenceEquals(copy, grid)
                && total == SharedRemainingContractCases.Half * (a + b) && new MinMaxCache([a, b], a).CachePeriod == a;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
