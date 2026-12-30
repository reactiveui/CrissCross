// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.DrawnItemCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>CoordinateRect</c>.</summary>
public sealed class CoordinateRectTests
{
    /// <summary>Checks an item's color appears around its data and nowhere else, and not without it.</summary>
    /// <param name="name">The item.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(typeof(DrawnItemCases), nameof(DrawnItemCases.Names))]
    public async Task Marks_AreWhereTheDataIs(string name)
    {
        var item = DrawnItems.Find(name);
        using var plot = Picture.Blank();
        var empty = Picture.Of(plot).Find(DrawnItemCases.Ink).First;
        var drawn = item.Add(plot, 0, 0, DrawnItemCases.Ink, Thin);
        var found = Picture.Of(plot).Find(DrawnItemCases.Ink);
        var area = DrawnItemCases.Area(item.Bounds, 0, 0);
        await Assert.That(empty).IsEqualTo(0);
        await Assert.That(drawn).IsNotNull();
        await Assert.That(found.First).IsGreaterThan(0);
        await Assert.That(found.Second).IsGreaterThanOrEqualTo(area.First - DrawnItemCases.Slack);
        await Assert.That(found.Third).IsLessThanOrEqualTo(area.Second + DrawnItemCases.Slack);
        await Assert.That(found.Fourth).IsGreaterThanOrEqualTo(area.Third - DrawnItemCases.Slack);
        await Assert.That(found.Fifth).IsLessThanOrEqualTo(area.Fourth + DrawnItemCases.Slack);
    }

    /// <summary>Checks a hidden interactive item leaves the drawing as it was.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HiddenInteractiveItems_DrawNothing()
    {
        using var plot = new Plot();
        plot.Axes.SetLimits(-PlottableOptionCases.Maximum, PlottableOptionCases.Maximum, -PlottableOptionCases.Maximum, PlottableOptionCases.Maximum);
        CoordinateRect area = new(0, 1, 0, 1);
        CoordinateLine segment = new(0, 0, 1, 1);
        var rectangle = plot.Add.InteractiveRectangle(area);
        var trend = plot.Add.InteractiveLineSegment(segment);
        rectangle.IsVisible = false;
        trend.IsVisible = false;
        var hidden = plot.GetImage(PlottableOptionCases.Size, PlottableOptionCases.Size).GetImageBytes();
        rectangle.IsVisible = true;
        var shown = plot.GetImage(PlottableOptionCases.Size, PlottableOptionCases.Size).GetImageBytes();

        await Assert.That(shown.AsSpan().SequenceEqual(hidden)).IsFalse();
    }
}
