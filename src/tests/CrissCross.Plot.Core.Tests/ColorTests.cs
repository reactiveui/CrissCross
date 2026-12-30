// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.DrawnItemCases;
using static CrissCross.Plot.Core.Tests.DrawnPlacementCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>Color</c>.</summary>
public sealed class ColorTests
{
    /// <summary>Checks moving the data moves the marks by as many pixels.</summary>
    /// <param name="name">The item.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(typeof(DrawnItemCases), nameof(DrawnItemCases.Names))]
    public async Task Marks_MoveWithTheData(string name)
    {
        var item = DrawnItems.Find(name);
        var x = item.MovesAcross ? DrawnItemCases.Step : 0;
        var y = item.MovesUp ? DrawnItemCases.Step : 0;
        using var first = Picture.Blank();
        using var second = Picture.Blank();
        _ = item.Add(first, 0, 0, DrawnItemCases.Ink, Thin);
        _ = item.Add(second, x, y, DrawnItemCases.Ink, Thin);
        var before = Picture.Of(first).Find(DrawnItemCases.Ink);
        var after = Picture.Of(second).Find(DrawnItemCases.Ink);
        await Assert.That(Math.Abs(after.Second - before.Second - (x * Picture.Unit))).IsLessThanOrEqualTo(DrawnItemCases.Rounding);
        await Assert.That(Math.Abs(after.Third - before.Third - (x * Picture.Unit))).IsLessThanOrEqualTo(DrawnItemCases.Rounding);
        await Assert.That(Math.Abs(after.Fourth - before.Fourth + (y * Picture.Unit))).IsLessThanOrEqualTo(DrawnItemCases.Rounding);
        await Assert.That(Math.Abs(after.Fifth - before.Fifth + (y * Picture.Unit))).IsLessThanOrEqualTo(DrawnItemCases.Rounding);
    }

    /// <summary>Checks a hidden item leaves the picture as it was without it.</summary>
    /// <param name="name">The item.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(typeof(DrawnItemCases), nameof(DrawnItemCases.Names))]
    public async Task HiddenItem_LeavesNoTrace(string name)
    {
        var item = DrawnItems.Find(name);
        using var without = Picture.Blank();
        using var with = Picture.Blank();
        var drawn = item.Add(with, 0, 0, DrawnItemCases.Ink, Thin);
        drawn.IsVisible = false;
        var differences = Picture.Of(with).Differences(Picture.Of(without));
        await Assert.That(differences).IsEqualTo(0);
    }

    /// <summary>Checks an item added later covers one added earlier.</summary>
    /// <param name="name">The item.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(typeof(DrawnItemCases), nameof(DrawnItemCases.Names))]
    public async Task LaterItems_AreDrawnOnTop(string name)
    {
        var item = DrawnItems.Find(name);
        using var plot = Picture.Blank();
        _ = item.Add(plot, 0, 0, DrawnItemCases.Ink, Thin);
        var alone = Picture.Of(plot).Find(DrawnItemCases.Ink).First;
        _ = item.Add(plot, 0, 0, DrawnItemCases.Other, Thin);
        var both = Picture.Of(plot);
        var half = alone / Halved;
        await Assert.That(both.Find(DrawnItemCases.Other).First).IsGreaterThan(half);
        await Assert.That(both.Find(DrawnItemCases.Ink).First).IsLessThan(Math.Max(1, half));
    }

    /// <summary>Checks nothing is drawn outside the data area by an item that lies across its edge.</summary>
    /// <param name="name">The item.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(typeof(DrawnItemCases), nameof(DrawnItemCases.Names))]
    public async Task Marks_AreClippedToTheDataArea(string name)
    {
        var item = DrawnItems.Find(name);
        foreach (var (x, y) in new[] { Drawn.Of(OverTheEdge, 0), Drawn.Of(-OverTheEdge, 0), Drawn.Of(0, OverTheEdge), Drawn.Of(0, -OverTheEdge) })
        {
            using var plot = Picture.Blank();
            _ = item.Add(plot, item.MovesAcross ? x : 0, item.MovesUp ? y : 0, DrawnItemCases.Ink, DrawnItemCases.Thick);
            await Assert.That(Picture.Of(plot).Outside(DrawnItemCases.Ink)).IsEqualTo(0);
        }
    }

    /// <summary>Checks lines pass through the points between their ends.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Lines_PassBetweenTheirPoints()
    {
        using var scatter = Picture.Blank();
        using var function = Picture.Blank();
        using var signal = Picture.Blank();
        var joined = scatter.Add.Scatter(new double[] { -Six, Six }, [-DrawnPlacementCases.Three, DrawnPlacementCases.Three]);
        joined.LineColor = DrawnPlacementCases.Ink;
        joined.LineWidth = DrawnPlacementCases.Three;
        joined.MarkerStyle.IsVisible = false;
        var curve = function.Add.Function(static x => x / DrawnPlacementCases.Two);
        curve.LineColor = DrawnPlacementCases.Ink;
        curve.LineWidth = DrawnPlacementCases.Three;
        var steady = signal.Add.Signal([DrawnPlacementCases.Two, DrawnPlacementCases.Two, DrawnPlacementCases.Two, DrawnPlacementCases.Two], DrawnPlacementCases.Two);
        steady.Color = DrawnPlacementCases.Ink;
        steady.LineWidth = DrawnPlacementCases.Three;
        steady.MarkerStyle.IsVisible = false;
        await Assert.That(Picture.Of(scatter).Shows(DrawnPlacementCases.Two, 1, DrawnPlacementCases.Ink)).IsTrue();
        await Assert.That(Picture.Of(scatter).Shows(DrawnPlacementCases.Two, -1, DrawnPlacementCases.Ink)).IsFalse();
        await Assert.That(Picture.Of(function).Shows(Six, DrawnPlacementCases.Three, DrawnPlacementCases.Ink)).IsTrue();
        await Assert.That(Picture.Of(function).Shows(-Six, -DrawnPlacementCases.Three, DrawnPlacementCases.Ink)).IsTrue();
        await DrawnPlacementCases.Covers(Picture.Of(signal).Find(DrawnPlacementCases.Ink), 0, Six, DrawnPlacementCases.Two, DrawnPlacementCases.Two);
    }
}
