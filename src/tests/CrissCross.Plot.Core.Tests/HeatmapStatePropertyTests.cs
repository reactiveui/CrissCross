// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="HeatmapState"/> through the heat map that changes it.</summary>
public sealed class HeatmapStatePropertyTests
{
    /// <summary>The number of values in a row.</summary>
    private const int Width = 4;

    /// <summary>The side of the drawing.</summary>
    private const int Side = 80;

    /// <summary>Checks the range follows the values at each update, drawn or not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Update_FollowsTheValues()
    {
        var row = Gen.Int[-99, 99].Array[Width];

        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(row, row, Gen.Bool, Drawn.Of), static run =>
        {
            var (first, second, draw) = run;
            var values = Array.ConvertAll(first, static value => (double)value);
            using var plot = new Plot();
            var map = plot.Add.Heatmap(new RectangularGrid<double>([values]));
            if (draw)
            {
                plot.RenderInMemory(Side, Side);
            }

            for (var index = 0; index < Width; index++)
            {
                map.Intensities[0, index] = second[index];
            }

            map.Update();
            plot.RenderInMemory(Side, Side);
            var sorted = (int[])second.Clone();
            Array.Sort(sorted);
            var state = new HeatmapState([], null, map.DataRange);
            return state.DataRange.Min.CompareTo(sorted[0]) == 0 && state.DataRange.Max.CompareTo(sorted[^1]) == 0
                && (state with { CellColors = [1] }).DataRange == state.DataRange;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
