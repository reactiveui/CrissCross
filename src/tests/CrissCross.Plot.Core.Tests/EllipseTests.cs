// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.DrawnPlacementCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>Ellipse</c>.</summary>
public sealed class EllipseTests
{
    /// <summary>Checks an ellipse reaches its radii, and a quarter turn swaps them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Ellipse_ReachesItsRadii()
    {
        using var flat = Picture.Blank();
        using var turned = Picture.Blank();
        DrawnPlacementCases.Filled(flat.Add.Ellipse(DrawnPlacementCases.Two, -DrawnPlacementCases.Two, Six, DrawnPlacementCases.Three));
        DrawnPlacementCases.Filled(turned.Add.Ellipse(DrawnPlacementCases.Two, -DrawnPlacementCases.Two, Six, DrawnPlacementCases.Three, Angle.FromDegrees(DrawnPlacementCases.QuarterTurn)));
        await DrawnPlacementCases.Covers(
            Picture.Of(flat).Find(DrawnPlacementCases.Ink),
            DrawnPlacementCases.Two - Six,
            DrawnPlacementCases.Two + Six,
            -DrawnPlacementCases.Two - DrawnPlacementCases.Three,
            -DrawnPlacementCases.Two + DrawnPlacementCases.Three);
        await DrawnPlacementCases.Covers(
            Picture.Of(turned).Find(DrawnPlacementCases.Ink),
            DrawnPlacementCases.Two - DrawnPlacementCases.Three,
            DrawnPlacementCases.Two + DrawnPlacementCases.Three,
            -DrawnPlacementCases.Two - Six,
            -DrawnPlacementCases.Two + Six);
    }
}
