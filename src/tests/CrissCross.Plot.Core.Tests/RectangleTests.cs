// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.DrawnPlacementCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>Rectangle</c>.</summary>
public sealed class RectangleTests
{
    /// <summary>Checks a rectangle fills exactly its edges.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Rectangle_FillsItsEdges()
    {
        using var plot = Picture.Blank();
        var rectangle = plot.Add.Rectangle(-Six, DrawnPlacementCases.Two, -DrawnPlacementCases.Three, DrawnPlacementCases.Four);
        rectangle.FillColor = DrawnPlacementCases.Ink;
        rectangle.LineWidth = 0;
        await DrawnPlacementCases.Covers(Picture.Of(plot).Find(DrawnPlacementCases.Ink), -Six, DrawnPlacementCases.Two, -DrawnPlacementCases.Three, DrawnPlacementCases.Four);
    }
}
