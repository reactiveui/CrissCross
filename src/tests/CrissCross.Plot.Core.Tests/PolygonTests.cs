// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using static CrissCross.Plot.Core.Tests.DrawingOptionCases;
using static CrissCross.Plot.Core.Tests.DrawnPlacementCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>Polygon</c>.</summary>
public sealed class PolygonTests
{
    /// <summary>Checks a polygon says how many points it has, and an empty one draws nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Polygons_DescribeThemselves()
    {
        using var plot = new Plot();
        var polygon = plot.Add.Polygon([new(0, 0), new(1, 0), new(1, 1)]);
        var unnamed = polygon.ToString();
        polygon.LegendText = "name";
        polygon.MarkerStyle.IsVisible = false;
        var drawn = plot.GetImage(PlotSize, PlotSize).GetImageBytes();
        var empty = Polygon.Empty;
        _ = plot.Add.Plottable(empty);
        var withEmpty = plot.GetImage(PlotSize, PlotSize).GetImageBytes();

        await Assert.That(polygon.PointCount).IsEqualTo(polygon.Coordinates.Length);
        await Assert.That(unnamed).IsEqualTo("PlottablePolygon with 3 points");
        await Assert.That(polygon.ToString()).IsEqualTo("PlottablePolygon (name) with 3 points");
        await Assert.That(empty.PointCount).IsEqualTo(0);
        await Assert.That(withEmpty).IsNotEmpty();
        await Assert.That(drawn).IsNotEmpty();
    }

    /// <summary>Checks a polygon is filled inside its corners and nowhere else.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Polygon_FillsInsideItsCorners()
    {
        using var plot = Picture.Blank();
        var polygon = plot.Add.Polygon([new(-Six, -Six), new(Six, -Six), new(-Six, Six)]);
        polygon.FillColor = DrawnPlacementCases.Ink;
        polygon.LineWidth = 0;
        var picture = Picture.Of(plot);
        await Assert.That(picture.Shows(-DrawnPlacementCases.Two, -DrawnPlacementCases.Two, DrawnPlacementCases.Ink)).IsTrue();
        await Assert.That(picture.Shows(DrawnPlacementCases.Two, DrawnPlacementCases.Two, DrawnPlacementCases.Ink)).IsFalse();
        await DrawnPlacementCases.Covers(picture.Find(DrawnPlacementCases.Ink), -Six, Six, -Six, Six);
    }
}
