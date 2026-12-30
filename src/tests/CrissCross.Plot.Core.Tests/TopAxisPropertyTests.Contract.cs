// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisPanels;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>TopAxis</c>.</summary>
public sealed partial class TopAxisPropertyTests
{
    /// <summary>Checks <c>TopAxis</c> converts positions to pixels and back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetPixelAndGetCoordinate_AreInverses()
    {
        var checks = PropertyCheck.Holds(AxisContractChecks.Placements, static placement =>
        {
            var axis = new TopAxis();
            return axis.Edge == Edge.Top && AxisContractChecks.Converts(axis, range => axis.Range = range, placement);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the panel of <c>TopAxis</c> sits outside the data area on its own side.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetPanelRect_SitsOutsideTheData()
    {
        var checks = PropertyCheck.Holds(AxisContractChecks.Placements, static placement =>
        {
            var axis = new TopAxis();
            return AxisContractChecks.SitsOutside(axis, placement);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks <c>TopAxis</c> takes room and draws only while shown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task MeasureAndRender_FollowVisibility()
    {
        var checks = PropertyCheck.HoldsForSlowRule(AxisContractChecks.Placements, static placement =>
        {
            var axis = new TopAxis();
            axis.FrameLineStyle.IsVisible = true;
            return AxisContractChecks.DrawsOnlyWhenShown(axis, range => axis.Range = range, placement);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the title of <c>TopAxis</c> takes the padding given and says where it was drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LabelPadding_ReachesTheDrawnTitle()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, 30], static value =>
        {
            var axis = new TopAxis();
            return AxisContractChecks.PadsItsTitle(axis, x => axis.LabelPadding = x, () => new(axis.LabelPadding, axis.LabelLastRenderPixelRect), value);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks <c>TopAxis</c> shows the ticks placed by hand and takes new tick styles.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetTicks_PlacesTheTicksByHand()
    {
        var checks = PropertyCheck.Holds(AxisContractChecks.Placements, static placement =>
        {
            var axis = new TopAxis();
            return AxisContractChecks.KeepsHandPlacedTicks(axis, range => axis.Range = range, placement);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
