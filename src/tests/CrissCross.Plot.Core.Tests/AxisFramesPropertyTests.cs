// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks changing frame lines over generated sets of axes.</summary>
public sealed class AxisFramesPropertyTests
{
    /// <summary>Verifies each axis in the set is visited once, and no other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Apply_VisitsEachAxisOnce()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, 6], static count =>
        {
            using var plot = new Plot();
            var axes = new IAxis[count];
            for (var index = 0; index < count; index++)
            {
                axes[index] = plot.Axes.AddLeftAxis();
            }

            List<LineStyle> visited = [];
            AxisFrames.Apply(axes, visited, static (line, found) => found.Add(line));

            return visited.Count == count && new HashSet<LineStyle>(visited).Count == count;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
