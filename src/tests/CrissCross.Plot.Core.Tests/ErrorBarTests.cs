// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.DrawnPlacementCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>ErrorBar</c>.</summary>
public sealed class ErrorBarTests
{
    /// <summary>Checks an error bar reaches its error above and below.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ErrorBar_ReachesItsError()
    {
        using var plot = Picture.Blank();
        var bar = plot.Add.ErrorBar([-DrawnPlacementCases.Two, DrawnPlacementCases.Two], [DrawnPlacementCases.Two, DrawnPlacementCases.Two], [DrawnPlacementCases.Three, Six]);
        bar.Color = DrawnPlacementCases.Ink;
        bar.LineWidth = DrawnPlacementCases.Three;
        var picture = Picture.Of(plot);
        await Assert.That(Math.Abs(picture.Find(DrawnPlacementCases.Ink).Fourth - DrawnPlacementCases.Row(DrawnPlacementCases.Two + Six))).IsLessThanOrEqualTo(DrawnPlacementCases.Rounding);
        await Assert.That(Math.Abs(picture.Find(DrawnPlacementCases.Ink).Fifth - DrawnPlacementCases.Row(DrawnPlacementCases.Two - Six))).IsLessThanOrEqualTo(DrawnPlacementCases.Rounding);
        await Assert.That(picture.Shows(-DrawnPlacementCases.Two, DrawnPlacementCases.Two + DrawnPlacementCases.Two, DrawnPlacementCases.Ink)).IsTrue();
        await Assert.That(picture.Shows(-DrawnPlacementCases.Two, DrawnPlacementCases.Two + DrawnPlacementCases.Four, DrawnPlacementCases.Ink)).IsFalse();
        await Assert.That(picture.Shows(DrawnPlacementCases.Two, DrawnPlacementCases.Two + DrawnPlacementCases.Four, DrawnPlacementCases.Ink)).IsTrue();
    }
}
