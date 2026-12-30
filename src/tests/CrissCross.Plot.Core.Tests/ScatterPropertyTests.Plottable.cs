// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using Scatter = CrissCross.Plot.Plottables.Scatter;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Scatter</c>.</summary>
public sealed partial class ScatterPropertyTests
{
    /// <summary>
    /// Checks a shown <c>Scatter</c> changes the picture and is scaled to, a hidden one draws as if removed, and
    /// the legend names it only while it is shown.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task RenderGetAxisLimitsAndLegendItems_FollowTheItem()
    {
        var checks = PlottableTypeChecks.Holds<Scatter>();
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the limits of <c>Scatter</c> are those of the data it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetAxisLimits_BoundsTheData()
    {
        var checks = PropertyCheck.Holds(PlottableData.Points, static c =>
        {
            using var plot = new Plot();
            var item = plot.Add.Scatter(c);
            item.ScaleX = 1 + 1;
            item.ScaleY = 1 + 1;
            item.OffsetX = 1;
            item.OffsetY = 1;
            return PlottableData.Bound(item.GetAxisLimits(), PlottableData.DoubledAndMoved(c));
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
