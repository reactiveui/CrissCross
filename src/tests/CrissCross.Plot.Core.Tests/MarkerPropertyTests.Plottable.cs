// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using Marker = CrissCross.Plot.Plottables.Marker;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Marker</c>.</summary>
public sealed partial class MarkerPropertyTests
{
    /// <summary>
    /// Checks a shown <c>Marker</c> changes the picture and is scaled to, a hidden one draws as if removed, and
    /// the legend names it only while it is shown.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task RenderGetAxisLimitsAndLegendItems_FollowTheItem()
    {
        var checks = PlottableTypeChecks.Holds<Marker>();
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the limits of <c>Marker</c> are those of the data it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetAxisLimits_BoundsTheData()
    {
        var checks = PropertyCheck.Holds(PlottableData.TwoPoints, static c =>
        {
            using var plot = new Plot();
            var item = plot.Add.Marker(c.X1, c.Y1);
            var placed = PlottableData.Are(item.GetAxisLimits(), c.X1, c.X1, c.Y1, c.Y1);
            item.Location = new(c.X2, c.Y2);
            return placed && PlottableData.Are(item.GetAxisLimits(), c.X2, c.X2, c.Y2, c.Y2);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
