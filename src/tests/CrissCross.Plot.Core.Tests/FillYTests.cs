// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.DrawnPlacementCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>FillY</c>.</summary>
public sealed class FillYTests
{
    /// <summary>Checks a fill covers what lies between its two curves.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FillY_CoversBetweenItsCurves()
    {
        using var plot = Picture.Blank();
        var fill = plot.Add.FillY([-Six, Six], [-DrawnPlacementCases.Two, -DrawnPlacementCases.Two], [DrawnPlacementCases.Four, DrawnPlacementCases.Four]);
        fill.FillStyle.Color = DrawnPlacementCases.Ink;
        fill.LineStyle.Width = 0;
        await DrawnPlacementCases.Covers(Picture.Of(plot).Find(DrawnPlacementCases.Ink), -Six, Six, -DrawnPlacementCases.Two, DrawnPlacementCases.Four);
    }
}
