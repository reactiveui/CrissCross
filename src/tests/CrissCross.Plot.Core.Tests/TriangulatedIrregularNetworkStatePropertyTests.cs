// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Triangulation;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="TriangulatedIrregularNetworkState"/> through the network that holds it.</summary>
public sealed class TriangulatedIrregularNetworkStatePropertyTests
{
    /// <summary>The number of points on a side.</summary>
    private const int Side = 3;

    /// <summary>Checks an update replaces the points, limits, heights and triangles together.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Update_ReplacesEveryValue()
    {
        var heights = Gen.Int[-99, 99].Array[Side * Side];
        var checks = PropertyCheck.Holds(Gen.Select(heights, heights, Drawn.Of), static run =>
        {
            var network = new TriangulatedIrregularNetwork(Points(run.First));
            network.Update(Points(run.Second));
            var sorted = (int[])run.Second.Clone();
            Array.Sort(sorted);
            var state = new TriangulatedIrregularNetworkState(new(network.Points3D), network.Points3D, network.AxisLimits, network.MinZ, network.MaxZ);
            return state.MinZ.CompareTo(sorted[0]) == 0 && state.MaxZ.CompareTo(sorted[^1]) == 0
                && state.Points3D.AsSpan().SequenceEqual(Points(run.Second));
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Makes a square of points.</summary>
    /// <param name="heights">The height of each point.</param>
    /// <returns>The points.</returns>
    private static Coordinates3d[] Points(int[] heights)
    {
        var points = new Coordinates3d[heights.Length];
        for (var index = 0; index < points.Length; index++)
        {
            var row = Math.DivRem(index, Side, out var column);
            points[index] = new(column, row, heights[index]);
        }

        return points;
    }
}
