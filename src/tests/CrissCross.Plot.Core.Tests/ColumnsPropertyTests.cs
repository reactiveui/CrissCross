// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.MultiplotLayouts;
using CrissCross.Tests;
using CsCheck;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Columns</c>.</summary>
public sealed class ColumnsPropertyTests
{
    /// <summary>The largest number of plots in a layout.</summary>
    private const int MaximumPlots = 100;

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

    /// <summary>Checks rows and columns fill the figure from its start to its end, for any number of plots.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RowsAndColumns_FillTheFigure()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, MaximumPlots], _figures, Drawn.Of), static input =>
        {
            var (count, figure) = input;
            var plots = CreatePlots(count);
            var rows = new Rows().GetSubplotRectangles(plots, figure);
            var columns = new Columns().GetSubplotRectangles(plots, figure);
            return IsStacked(rows, figure) && IsSideBySide(columns, figure);
        });

        await Assert.That(checks).IsGreaterThan(0);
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

    /// <summary>Checks rows fill a figure from top to bottom.</summary>
    /// <param name="rows">The rows.</param>
    /// <param name="figure">The figure.</param>
    /// <returns>Whether they do.</returns>
    private static bool IsStacked(PixelRect[] rows, PixelRect figure)
    {
        var next = figure.Top;
        var isStacked = true;
        foreach (var row in rows)
        {
            isStacked &= IsClose(row, new(figure.Left, figure.Right, row.Bottom, next)) && row.Bottom >= row.Top;
            next = row.Bottom;
        }

        return isStacked && Math.Abs(next - figure.Bottom) < Tolerance;
    }

    /// <summary>Checks columns fill a figure from left to right.</summary>
    /// <param name="columns">The columns.</param>
    /// <param name="figure">The figure.</param>
    /// <returns>Whether they do.</returns>
    private static bool IsSideBySide(PixelRect[] columns, PixelRect figure)
    {
        var next = figure.Left;
        var isFilled = true;
        foreach (var column in columns)
        {
            isFilled &= IsClose(column, new(next, column.Right, figure.Bottom, figure.Top)) && column.Right > column.Left;
            next = column.Right;
        }

        return isFilled && Math.Abs(next - figure.Right) < Tolerance;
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
