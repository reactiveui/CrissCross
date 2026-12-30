// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="TINPlotState"/> through the plot item that changes it.</summary>
public sealed class TINPlotStatePropertyTests
{
    /// <summary>The number of points on a side.</summary>
    private const int Size = 3;

    /// <summary>Checks the limits are those of the last points given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Update_ReplacesTheNetwork()
    {
        var step = Gen.Int[1, 9];

        var checks = PropertyCheck.Holds(Gen.Select(step, step, Drawn.Of), static run =>
        {
            var (first, second) = run;
            var plot = new TINPlot(Points(first));
            plot.Update(Points(second));
            var limits = plot.GetAxisLimits();
            var far = (Size - 1) * second;
            var state = new TINPlotState(new(Points(second)));
            return limits.Right.CompareTo(far) == 0 && limits.Top.CompareTo(far) == 0
                && state.Network.AxisLimits.AxisLimits2d == limits;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks points in a line are refused when they are given, and the chart still draws what it had.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Update_WithPointsInALine_KeepsTheChart()
    {
        var place = Gen.Int[-9, 9];

        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(place, place, place, place, Drawn.Of), static run =>
        {
            var (x, y, dx, dy) = run;
            var line = new Coordinates3d[] { new(x, y, 0), new(x + dx, y + dy, 1), new(x + dx + dx, y + dy + dy, 0) };
            using var plot = new Plot();
            var network = new TINPlot(Points(1));
            _ = plot.Add.Plottable(network);
            var before = network.GetAxisLimits();
            try
            {
                network.Update(line);
                return false;
            }
            catch (ArgumentException)
            {
                plot.RenderInMemory();
            }

            try
            {
                _ = plot.Add.ContourLines(line);
                return false;
            }
            catch (ArgumentException)
            {
                plot.RenderInMemory();
                return network.GetAxisLimits() == before && plot.PlottableList.Count == 1;
            }
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Makes a square of points.</summary>
    /// <param name="step">The distance between points.</param>
    /// <returns>The points.</returns>
    private static Coordinates3d[] Points(int step)
    {
        var points = new Coordinates3d[Size * Size];
        for (var index = 0; index < points.Length; index++)
        {
            var row = index / Size;
            points[index] = new((index % Size) * step, row * step, row);
        }

        return points;
    }
}
