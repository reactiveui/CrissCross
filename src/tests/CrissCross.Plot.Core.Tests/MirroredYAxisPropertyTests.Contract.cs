// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisPanels;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>MirroredYAxis</c>.</summary>
public sealed partial class MirroredYAxisPropertyTests
{
    /// <summary>Checks <c>MirroredYAxis</c> converts positions to pixels and back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetPixelAndGetCoordinate_AreInverses()
    {
        var checks = PropertyCheck.Holds(AxisContractChecks.Placements, static placement =>
        {
            var source = new LeftAxis();
            var axis = new MirroredYAxis(source, Edge.Right);
            return axis.Edge == Edge.Right && AxisContractChecks.Converts(axis, range => source.Range = range, placement);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the panel of <c>MirroredYAxis</c> sits outside the data area on its own side.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetPanelRect_SitsOutsideTheData()
    {
        var checks = PropertyCheck.Holds(AxisContractChecks.Placements, static placement =>
        {
            var source = new LeftAxis();
            var axis = new MirroredYAxis(source, Edge.Right);
            return AxisContractChecks.SitsOutside(axis, placement);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks <c>MirroredYAxis</c> takes room and draws only while shown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task MeasureAndRender_FollowVisibility()
    {
        var checks = PropertyCheck.HoldsForSlowRule(AxisContractChecks.Placements, static placement =>
        {
            var source = new LeftAxis();
            var axis = new MirroredYAxis(source, Edge.Right);
            axis.FrameLineStyle.IsVisible = true;
            return AxisContractChecks.DrawsOnlyWhenShown(axis, range => source.Range = range, placement);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the title of <c>MirroredYAxis</c> takes the padding given and says where it was drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LabelPadding_ReachesTheDrawnTitle()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, 30], static value =>
        {
            var source = new LeftAxis();
            var axis = new MirroredYAxis(source, Edge.Right);
            return AxisContractChecks.PadsItsTitle(axis, x => axis.LabelPadding = x, () => new(axis.LabelPadding, axis.LabelLastRenderPixelRect), value);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks <c>MirroredYAxis</c> shows the ticks placed by hand and takes new tick styles.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetTicks_PlacesTheTicksByHand()
    {
        var checks = PropertyCheck.Holds(AxisContractChecks.Placements, static placement =>
        {
            var source = new LeftAxis();
            var axis = new MirroredYAxis(source, Edge.Right);
            return AxisContractChecks.KeepsHandPlacedTicks(axis, range => source.Range = range, placement);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
