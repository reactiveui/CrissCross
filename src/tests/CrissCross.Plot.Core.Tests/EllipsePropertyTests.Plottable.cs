// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using Ellipse = CrissCross.Plot.Plottables.Ellipse;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Ellipse</c>.</summary>
public sealed partial class EllipsePropertyTests
{
    /// <summary>
    /// Checks a shown <c>Ellipse</c> changes the picture and is scaled to, a hidden one draws as if removed, and
    /// the legend names it only while it is shown.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task RenderGetAxisLimitsAndLegendItems_FollowTheItem()
    {
        var checks = PlottableTypeChecks.Holds<Ellipse>();
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the limits of <c>Ellipse</c> are those of the data it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetAxisLimits_BoundsTheData()
    {
        var checks = PropertyCheck.Holds(PlottableData.TwoPoints, static c =>
        {
            using var plot = new Plot();
            var across = Math.Abs(c.X2);
            var up = Math.Abs(c.Y2);
            var item = plot.Add.Ellipse(c.X1, c.Y1, across, up);
            return PlottableData.Are(item.GetAxisLimits(), c.X1 - across, c.X1 + across, c.Y1 - up, c.Y1 + up);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
