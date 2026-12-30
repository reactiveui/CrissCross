// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Bitmap</c>.</summary>
public sealed class BitmapPropertyTests
{
    /// <summary>Checks both ways of drawing a heatmap give each cell the same color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_ColorsCellsAsTheRectanglesStrategyDoes()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[0, Reach].Array[Four], static input =>
        {
            using var plot = new Plot();
            var grid = new RectangularGrid<double>(Two, Two);
            for (var i = 0; i < Four; i++)
            {
                grid[i / Two, i % Two] = input[i];
            }

            var map = plot.Add.Heatmap(grid);
            plot.Axes.SetLimits(-OneHalf, Two - OneHalf, -OneHalf, Two - OneHalf);
            map.RenderStrategy = new Heatmap.RenderStrategies.Bitmap();
            var bitmap = OwnCases.Colors(plot, Two);
            map.RenderStrategy = new Heatmap.RenderStrategies.Rectangles();
            var rectangles = OwnCases.Colors(plot, Two);
            return bitmap.AsSpan().SequenceEqual(rectangles);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
