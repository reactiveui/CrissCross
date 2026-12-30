// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>Grid</c>.</summary>
public sealed class GridTests
{
    /// <summary>Checks grid lines take their color and width, stay in the data area, and go when hidden.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Grid_TakesItsColorAndWidth()
    {
        using var plot = Picture.Blank();
        plot.ShowGrid();

        // No grid line falls on the edge of this view, where half its width would be outside.
        plot.Axes.SetLimits(-DrawnStyleCases.Inside, DrawnStyleCases.Inside, -DrawnStyleCases.Inside, DrawnStyleCases.Inside);
        plot.Grid.MajorLineColor = DrawnStyleCases.Ink;
        plot.Grid.MajorLineWidth = 1;
        var thin = Picture.Of(plot);
        plot.Grid.MajorLineWidth = DrawnStyleCases.Thick;
        var thick = Picture.Of(plot);
        plot.HideGrid();
        var hidden = Picture.Of(plot).Find(DrawnStyleCases.Ink).First;
        await Assert.That(thin.Find(DrawnStyleCases.Ink).First).IsGreaterThan(0);
        await Assert.That(thick.Find(DrawnStyleCases.Ink).First).IsGreaterThan(thin.Find(DrawnStyleCases.Ink).First);
        await Assert.That(thick.Outside(DrawnStyleCases.Ink)).IsEqualTo(0);
        await Assert.That(hidden).IsEqualTo(0);
    }

    /// <summary>Checks the scale of the grid does not change the lines.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SmallGrids_KeepOpenLinesInOrder()
    {
        const double Scale = 1e-12;
        var grid = new RectangularGrid<Coordinates3d>(GridContourCases.Ends, GridContourCases.Ends);
        grid[0, 0] = new(0, 0, 1);
        grid[0, 1] = new(-Scale, 0, 0);
        grid[1, 0] = new(0, Scale, 1);
        grid[1, 1] = new(-Scale, Scale, 1);
        var points = Triangulation.RectangularGrid.GetContourLines(grid, [1D / GridContourCases.Ends])[0].Path.Points;

        await Assert.That(points.Count).IsEqualTo(GridContourCases.Ends);
        await Assert.That(points[0].X).IsLessThan(points[1].X);
    }
}
