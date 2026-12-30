// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.DrawnPlacementCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>AxisLine</c>.</summary>
public sealed class AxisLineTests
{
    /// <summary>Checks spans fill their band from edge to edge, and lines cross the whole data area.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SpansAndAxisLines_CrossTheDataArea()
    {
        using var across = Picture.Blank();
        using var upright = Picture.Blank();
        using var level = Picture.Blank();
        using var plumb = Picture.Blank();
        var band = across.Add.HorizontalSpan(-DrawnPlacementCases.Two, Six);
        band.FillStyle.Color = DrawnPlacementCases.Ink;
        band.LineStyle.Width = 0;
        var strip = upright.Add.VerticalSpan(-DrawnPlacementCases.Two, Six);
        strip.FillStyle.Color = DrawnPlacementCases.Ink;
        strip.LineStyle.Width = 0;
        level.Add.HorizontalLine(DrawnPlacementCases.Three).Color = DrawnPlacementCases.Ink;
        plumb.Add.VerticalLine(DrawnPlacementCases.Three).Color = DrawnPlacementCases.Ink;
        const int reach = (int)Picture.Reach;
        await DrawnPlacementCases.Covers(Picture.Of(across).Find(DrawnPlacementCases.Ink), -DrawnPlacementCases.Two, Six, -reach, reach);
        await DrawnPlacementCases.Covers(Picture.Of(upright).Find(DrawnPlacementCases.Ink), -reach, reach, -DrawnPlacementCases.Two, Six);
        await DrawnPlacementCases.Covers(Picture.Of(level).Find(DrawnPlacementCases.Ink), -reach, reach, DrawnPlacementCases.Three, DrawnPlacementCases.Three);
        await DrawnPlacementCases.Covers(Picture.Of(plumb).Find(DrawnPlacementCases.Ink), DrawnPlacementCases.Three, DrawnPlacementCases.Three, -reach, reach);
    }
}
