// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using static CrissCross.Plot.Core.Tests.DrawnPlacementCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the positions of cells of one size.</summary>
public sealed class HeatmapTests
{
    /// <summary>The first edge.</summary>
    private const double Start = 10;

    /// <summary>The number of cells.</summary>
    private const int Count = 4;

    /// <summary>The length of a cell.</summary>
    private const double Size = 2;

    /// <summary>The position of the last cell.</summary>
    private const double Last = 16;

    /// <summary>Checks the cells follow each other from the first edge.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetSizedPositions_StepsByTheSize()
    {
        var positions = Heatmap.GetSizedPositions(Start, Size, Count);

        await Assert.That(positions).IsEqualTo(new(Start, Last));
    }

    /// <summary>Checks each cell of a heatmap is drawn at its place, the first row at the top unless flipped.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Heatmap_PlacesEachCell()
    {
        using var plot = Picture.Blank();
        var map = plot.Add.Heatmap(new RectangularGrid<double>([[1, 0], [0, 0]]));
        map.Colormap = new Split(DrawnPlacementCases.Ink, DrawnPlacementCases.Other);
        map.Rectangle = new CoordinateRect(-DrawnPlacementCases.Four, DrawnPlacementCases.Four, -DrawnPlacementCases.Four, DrawnPlacementCases.Four);
        var first = Picture.Of(plot);
        await Assert.That(first.Shows(-DrawnPlacementCases.Two, DrawnPlacementCases.Two, DrawnPlacementCases.Ink)).IsTrue();
        await Assert.That(first.Shows(DrawnPlacementCases.Two, DrawnPlacementCases.Two, DrawnPlacementCases.Other)).IsTrue();
        await Assert.That(first.Shows(-DrawnPlacementCases.Two, -DrawnPlacementCases.Two, DrawnPlacementCases.Other)).IsTrue();
        map.FlipVertically = true;
        await Assert.That(Picture.Of(plot).Shows(-DrawnPlacementCases.Two, -DrawnPlacementCases.Two, DrawnPlacementCases.Ink)).IsTrue();
        map.FlipHorizontally = true;
        await Assert.That(Picture.Of(plot).Shows(DrawnPlacementCases.Two, -DrawnPlacementCases.Two, DrawnPlacementCases.Ink)).IsTrue();
        await DrawnPlacementCases.Covers(first.Find(DrawnPlacementCases.Ink), -DrawnPlacementCases.Four, 0, 0, DrawnPlacementCases.Four);
    }
}
