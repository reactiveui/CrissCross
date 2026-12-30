// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Rectangles</c>.</summary>
public sealed partial class RectanglesPropertyTests
{
    /// <summary>Checks cells of equal value get equal colors and of different values different ones.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_ColorsCellsAsTheBitmapStrategyDoes()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, Reach], static input =>
        {
            using var plot = new Plot();
            var grid = new RectangularGrid<double>(Two, Two);
            grid[0, 0] = input;
            grid[1, 1] = input;
            var map = plot.Add.Heatmap(grid);
            map.RenderStrategy = new Heatmap.RenderStrategies.Rectangles();
            plot.Axes.SetLimits(-OneHalf, Two - OneHalf, -OneHalf, Two - OneHalf);
            var colors = OwnCases.Colors(plot, Two);
            return colors[0] == colors[Three] && colors[1] == colors[Two] && colors[0] != colors[1];
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
