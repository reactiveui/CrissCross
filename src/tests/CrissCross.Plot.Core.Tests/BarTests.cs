// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.DrawnPlacementCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>Bar</c>.</summary>
public sealed class BarTests
{
    /// <summary>Checks a bar stands from zero to its value, as wide as its size.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Bar_StandsFromZeroToItsValue()
    {
        using var up = Picture.Blank();
        using var along = Picture.Blank();
        var standing = up.Add.Bar(DrawnPlacementCases.Two, Six).Bars[0];
        standing.Size = DrawnPlacementCases.Four;
        standing.FillColor = DrawnPlacementCases.Ink;
        standing.LineWidth = 0;
        var lying = along.Add.Bar(DrawnPlacementCases.Two, -Six).Bars[0];
        lying.Size = DrawnPlacementCases.Four;
        lying.FillColor = DrawnPlacementCases.Ink;
        lying.LineWidth = 0;
        lying.Orientation = Orientation.Horizontal;
        await DrawnPlacementCases.Covers(Picture.Of(up).Find(DrawnPlacementCases.Ink), 0, DrawnPlacementCases.Four, 0, Six);
        await DrawnPlacementCases.Covers(Picture.Of(along).Find(DrawnPlacementCases.Ink), -Six, 0, 0, DrawnPlacementCases.Four);
    }

    /// <summary>Checks the limits of a bar that goes down from its base reach the base, standing and lying.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AxisLimits_OfANegativeBar_ReachItsBase()
    {
        var bar = new Bar { Value = -Six, Size = DrawnPlacementCases.Two };
        var standing = bar.AxisLimits;
        bar.Orientation = Orientation.Horizontal;
        var lying = bar.AxisLimits;

        AxisLimits upright = new(-1, 1, -Six, 0);
        AxisLimits flat = new(-Six, 0, -1, 1);

        await Assert.That(standing).IsEqualTo(upright);
        await Assert.That(lying).IsEqualTo(flat);
    }
}
