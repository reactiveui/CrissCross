// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using VerticalLine = CrissCross.Plot.Plottables.VerticalLine;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>VerticalLine</c>.</summary>
public sealed partial class VerticalLinePropertyTests
{
    /// <summary>
    /// Checks a shown <c>VerticalLine</c> changes the picture and is scaled to, a hidden one draws as if removed, and
    /// the legend names it only while it is shown.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task RenderGetAxisLimitsAndLegendItems_FollowTheItem()
    {
        var checks = PlottableTypeChecks.Holds<VerticalLine>();
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the limits of <c>VerticalLine</c> are those of the data it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetAxisLimits_BoundsTheData()
    {
        var checks = PropertyCheck.Holds(PlottableData.TwoPoints, static c =>
        {
            using var plot = new Plot();
            var item = plot.Add.VerticalLine(c.X1);
            var placed = PlottableData.Are(item.GetAxisLimits(), c.X1, c.X1, double.NaN, double.NaN);
            item.X = c.X2;
            return placed && PlottableData.Are(item.GetAxisLimits(), c.X2, c.X2, double.NaN, double.NaN);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
