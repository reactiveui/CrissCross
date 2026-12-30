// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Triangulation;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.ContourCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Cross</c>.</summary>
public sealed class CrossPropertyTests
{
    /// <summary>Checks a contour over a triangle has a point on each side the level reaches, where it reaches it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ContourOfATriangle_CrossesTheSidesTheLevelReaches()
    {
        var checks = PropertyCheck.Holds(Gen.Select(ContourCases.Height, ContourCases.Height, ContourCases.Height, ContourCases.Height, Drawn.Of), static input =>
        {
            double[] heights = [input.First, input.Second, input.Third];
            double level = input.Fourth;
            TriangulatedIrregularNetwork network = new(Lift(heights));
            var lines = network.GetContourLines([level]);
            var reached = 0;
            var lowest = Math.Min(heights[0], Math.Min(heights[1], heights[2]));
            var highest = Math.Max(heights[0], Math.Max(heights[1], heights[2]));
            if (level < lowest || level > highest)
            {
                return lines.Length == 0;
            }

            if (lines.Length != 1)
            {
                return false;
            }

            var points = lines[0].Path.Points;
            for (var from = 0; from < ContourCases.Corners; from++)
            {
                var to = (from + 1) % ContourCases.Corners;
                if (Math.Max(heights[from], heights[to]) < level || Math.Min(heights[from], heights[to]) > level)
                {
                    continue;
                }

                reached++;
                var flat = Math.Abs(heights[from] - heights[to]) < ContourCases.Close;
                var share = flat ? 0 : (level - heights[from]) / (heights[to] - heights[from]);
                var found = ContourCases.Has(points, Between(Ground[from], Ground[to], share));
                if (!found && !(flat && ContourCases.Has(points, Ground[to])))
                {
                    return false;
                }
            }

            return points.Count == reached;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
