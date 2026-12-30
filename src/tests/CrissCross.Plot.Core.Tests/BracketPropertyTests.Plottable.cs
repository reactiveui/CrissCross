// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using Bracket = CrissCross.Plot.Plottables.Bracket;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Bracket</c>.</summary>
public sealed partial class BracketPropertyTests
{
    /// <summary>
    /// Checks a shown <c>Bracket</c> changes the picture and is scaled to, a hidden one draws as if removed, and
    /// the legend names it only while it is shown.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task RenderGetAxisLimitsAndLegendItems_FollowTheItem()
    {
        var checks = PlottableTypeChecks.Holds<Bracket>();
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the limits of <c>Bracket</c> are those of the data it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetAxisLimits_BoundsTheData()
    {
        var checks = PropertyCheck.Holds(PlottableData.TwoPoints, static c =>
        {
            using var plot = new Plot();
            var item = plot.Add.Bracket(c.X1, c.Y1, c.X2, c.Y2);
            return PlottableData.Are(item.GetAxisLimits(), c.Left, c.Right, c.Bottom, c.Top);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
