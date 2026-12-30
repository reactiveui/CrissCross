// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="ContourLinesState"/> through the plot item that changes it.</summary>
public sealed class ContourLinesStatePropertyTests
{
    /// <summary>The number of rows and columns of a grid.</summary>
    private const int Size = 4;

    /// <summary>Checks the levels asked for stay through updates from grids, and the range follows the last grid.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Updates_KeepTheLevelsAskedFor()
    {
        var heights = Gen.Int[-99, 99].Array[Size * Size];
        var input = Gen.Select(Gen.Int[-99, 99].Array[1, Size], heights, heights, Drawn.Of);

        var checks = PropertyCheck.Holds(input, static run =>
        {
            var (levels, first, second) = run;
            var asked = Array.ConvertAll(levels, static level => (double)level);
            var lines = new ContourLines();
            lines.SetContourLineLevels(asked);
            lines.Update(Grid(first));
            lines.Update(Grid(second));
            var sorted = (int[])second.Clone();
            Array.Sort(sorted);
            var held = new ContourLinesState(lines.GetAxisLimits(), [.. lines.ContourLineLevels!], lines.Lines, lines.MinZ, lines.MaxZ, true);
            return held.Levels.AsSpan().SequenceEqual(asked)
                && held.MinZ.CompareTo(sorted[0]) == 0
                && held.MaxZ.CompareTo(sorted[^1]) == 0
                && ReferenceEquals(held.Lines, lines.Lines)
                && (held with { MinZ = 0 }).MaxZ.CompareTo(held.MaxZ) == 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Makes a square grid with the given heights.</summary>
    /// <param name="heights">The height of each point, row by row.</param>
    /// <returns>The grid.</returns>
    private static RectangularGrid<Coordinates3d> Grid(int[] heights)
    {
        var rows = new Coordinates3d[Size][];
        for (var row = 0; row < Size; row++)
        {
            rows[row] = new Coordinates3d[Size];
            for (var column = 0; column < Size; column++)
            {
                rows[row][column] = new(column, row, heights[(row * Size) + column]);
            }
        }

        return new(rows);
    }
}
