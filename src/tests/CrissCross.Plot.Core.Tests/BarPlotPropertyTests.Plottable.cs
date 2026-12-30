// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using BarPlot = CrissCross.Plot.Plottables.BarPlot;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>BarPlot</c>.</summary>
public sealed partial class BarPlotPropertyTests
{
    /// <summary>
    /// Checks a shown <c>BarPlot</c> changes the picture and is scaled to, a hidden one draws as if removed, and
    /// the legend names it only while it is shown.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task RenderGetAxisLimitsAndLegendItems_FollowTheItem()
    {
        var checks = PlottableTypeChecks.Holds<BarPlot>();
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the limits of <c>BarPlot</c> are those of the data it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetAxisLimits_BoundsTheData()
    {
        var checks = PropertyCheck.Holds(PlottableData.Points, static c =>
        {
            using var plot = new Plot();
            var item = plot.Add.Bars(Array.ConvertAll(c, static point => point.X), Array.ConvertAll(c, static point => point.Y));
            return PlottableData.Bound(item.GetAxisLimits(), PlottableData.BarCorners(c, item.Bars[0].Size));
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
