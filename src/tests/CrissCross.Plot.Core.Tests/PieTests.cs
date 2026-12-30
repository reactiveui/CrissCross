// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.DrawnPlacementCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>Pie</c>.</summary>
public sealed class PieTests
{
    /// <summary>Checks the slices of a pie take areas in proportion to their values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Pie_SharesItsAreaByValue()
    {
        using var plot = Picture.Blank();
        var pie = plot.Add.Pie([1D, DrawnPlacementCases.Three]);
        pie.Slices[0].FillColor = DrawnPlacementCases.Ink;
        pie.Slices[1].FillColor = DrawnPlacementCases.Other;
        pie.LineStyle.IsVisible = false;
        plot.Axes.SetLimits(-Picture.Reach / Eight, Picture.Reach / Eight, -Picture.Reach / Eight, Picture.Reach / Eight);
        var picture = Picture.Of(plot);
        var small = picture.Find(DrawnPlacementCases.Ink).First;
        var large = picture.Find(DrawnPlacementCases.Other).First;
        await Assert.That(small).IsGreaterThan(0);
        await Assert.That(Math.Abs((large / (double)small) - DrawnPlacementCases.Three)).IsLessThan(DrawnPlacementCases.Three / (double)Picture.Unit);
    }
}
