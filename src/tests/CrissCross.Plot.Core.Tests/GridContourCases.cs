// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks contours over a grid draw every piece of every line once.</summary>
internal static class GridContourCases
{
    /// <summary>The number of decimal places that positions are compared with.</summary>
    internal const int Decimals = 9;

    /// <summary>The number of corners of a cell.</summary>
    internal const int Corners = 4;

    /// <summary>The number of ends of a piece of a line.</summary>
    internal const int Ends = 2;

    /// <summary>Makes a grid of whole heights and a level. Few heights are used, so that ridges cross and levels meet corners often.</summary>
    internal static readonly Gen<Drawn<int, int[], double>> Grids =
        from width in Gen.Int[2, 7]
        from height in Gen.Int[2, 7]
        from heights in Gen.Int[0, 4].Array[width * height]
        from level in Gen.Int[0, 8]
        select Drawn.Of(width, heights, level / 2D);

    /// <summary>Draws the contours of a grid.</summary>
    /// <param name="input">The grid and level.</param>
    /// <param name="isOrdered">Whether the points of each contour are put in order.</param>
    /// <returns>The contours.</returns>
    internal static List<ContourLine> GetContours(Drawn<int, int[], double> input, bool isOrdered)
    {
        var grid = new RectangularGrid<Coordinates3d>(input.Second.Length / input.First, input.First);
        for (var i = 0; i < input.Second.Length; i++)
        {
            var row = i / input.First;
            var column = i % input.First;
            grid[row, column] = new(column, row, input.Second[i]);
        }

        return Triangulation.RectangularGrid.GetContourLines(grid, [input.Third], isOrdered);
    }

    /// <summary>Works out the pieces of the contours from each cell alone.</summary>
    /// <param name="width">The width of the grid.</param>
    /// <param name="heights">The heights.</param>
    /// <param name="level">The level.</param>
    /// <returns>A description of each piece.</returns>
    internal static List<string> GetExpectedPieces(int width, int[] heights, double level)
    {
        List<string> pieces = [];
        for (var i = 0; i < heights.Length - width; i++)
        {
            if (i % width < width - 1)
            {
                AddCellPieces(pieces, width, heights, level, i);
            }
        }

        return pieces;
    }

    /// <summary>Adds the pieces of the contours in one cell.</summary>
    /// <param name="pieces">The descriptions to add to.</param>
    /// <param name="width">The width of the grid.</param>
    /// <param name="heights">The heights.</param>
    /// <param name="level">The level.</param>
    /// <param name="cell">The index of the cell's first corner.</param>
    internal static void AddCellPieces(List<string> pieces, int width, int[] heights, double level, int cell)
    {
        // The corners run around the cell, so each one is next to the one before it.
        int[] corners = [cell, cell + 1, cell + width + 1, cell + width];
        var crossings = new Coordinates?[Corners];
        List<Coordinates> found = [];
        double total = 0;
        for (var corner = 0; corner < Corners; corner++)
        {
            total += heights[corners[corner]];
            crossings[corner] = GetCrossing(width, heights, level, corners[corner], corners[(corner + 1) % Corners]);
            if (crossings[corner] is { } crossing)
            {
                found.Add(crossing);
            }
        }

        if (found.Count is Ends)
        {
            pieces.Add(Describe(found[0], found[1]));
        }

        if (found.Count is not Corners)
        {
            return;
        }

        // Two ridges meet. The middle joins one pair of corners, and each of the others is cut off alone.
        var isMiddleAbove = total / Corners > level;
        for (var corner = 0; corner < Corners; corner++)
        {
            if (heights[corners[corner]] > level != isMiddleAbove)
            {
                pieces.Add(Describe(crossings[(corner + Corners - 1) % Corners]!.Value, crossings[corner]!.Value));
            }
        }
    }

    /// <summary>Works out where the level crosses one side of a cell.</summary>
    /// <param name="width">The width of the grid.</param>
    /// <param name="heights">The heights.</param>
    /// <param name="level">The level.</param>
    /// <param name="from">The index of one corner.</param>
    /// <param name="to">The index of the other corner.</param>
    /// <returns>The position, or <see langword="null"/> when the level does not cross the side.</returns>
    internal static Coordinates? GetCrossing(int width, int[] heights, double level, int from, int to)
    {
        if (heights[from] > level == heights[to] > level)
        {
            return null;
        }

        var share = (level - heights[from]) / (heights[to] - heights[from]);
        var startRow = from / width;
        var startColumn = from % width;
        return new(startColumn + (((to % width) - startColumn) * share), startRow + (((to / width) - startRow) * share));
    }

    /// <summary>Describes a piece of a line, whichever way it runs.</summary>
    /// <param name="first">One end.</param>
    /// <param name="second">The other end.</param>
    /// <returns>The description.</returns>
    internal static string Describe(Coordinates first, Coordinates second)
    {
        var start = Round(first);
        var end = Round(second);
        return string.CompareOrdinal(start, end) < 0 ? $"{start} to {end}" : $"{end} to {start}";

        static string Round(Coordinates point) => string.Create(CultureInfo.InvariantCulture, $"{Math.Round(point.X, Decimals) + 0D} {Math.Round(point.Y, Decimals) + 0D}");
    }
}
