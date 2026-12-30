// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using InteractiveHorizontalLine = CrissCross.Plot.Plottables.Interactive.InteractiveHorizontalLine;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>InteractiveHorizontalLine</c>.</summary>
public sealed partial class InteractiveHorizontalLinePropertyTests
{
    /// <summary>
    /// Checks a shown <c>InteractiveHorizontalLine</c> changes the picture and is scaled to, a hidden one draws as if removed, and
    /// the legend names it only while it is shown.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task RenderGetAxisLimitsAndLegendItems_FollowTheItem()
    {
        var checks = PlottableTypeChecks.Holds<InteractiveHorizontalLine>();
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the limits of <c>InteractiveHorizontalLine</c> are those of the data it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetAxisLimits_BoundsTheData()
    {
        var checks = PropertyCheck.Holds(PlottableData.TwoPoints, static c =>
        {
            using var plot = new Plot();
            var item = plot.Add.InteractiveHorizontalLine(c.Y1);
            return PlottableData.Are(item.GetAxisLimits(), double.NaN, double.NaN, c.Y1, c.Y1);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
