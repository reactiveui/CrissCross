// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using Crosshair = CrissCross.Plot.Plottables.Crosshair;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Crosshair</c>.</summary>
public sealed partial class CrosshairPropertyTests
{
    /// <summary>
    /// Checks a shown <c>Crosshair</c> changes the picture and is scaled to, a hidden one draws as if removed, and
    /// the legend names it only while it is shown.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task RenderGetAxisLimitsAndLegendItems_FollowTheItem()
    {
        var checks = PlottableTypeChecks.Holds<Crosshair>();
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the limits of <c>Crosshair</c> are those of the data it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetAxisLimits_BoundsTheData()
    {
        var checks = PropertyCheck.Holds(PlottableData.TwoPoints, static c =>
        {
            using var plot = new Plot();
            var item = plot.Add.Crosshair(c.X1, c.Y1);
            item.EnableAutoscale = true;
            var placed = PlottableData.Are(item.GetAxisLimits(), c.X1, c.X1, c.Y1, c.Y1);
            item.EnableAutoscale = false;
            return placed && PlottableData.Are(item.GetAxisLimits(), double.NaN, double.NaN, double.NaN, double.NaN);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
