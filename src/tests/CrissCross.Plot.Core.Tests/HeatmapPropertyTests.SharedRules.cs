// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the positions of cells of any size.</summary>
public sealed partial class HeatmapPropertyTests
{
    /// <summary>The largest edge, size or count.</summary>
    private const int MaximumSizedExtent = 64;

    /// <summary>Checks the edges of the positions give back cells of the asked size from the first edge.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetSizedPositions_HaveEdgesOfThatSize()
    {
        var sizes = Gen.Int[1, MaximumSizedExtent];
        var starts = Gen.Int[-MaximumSizedExtent, MaximumSizedExtent];
        var checks = PropertyCheck.Holds(Gen.Select(starts, sizes, Gen.Int[2, MaximumSizedExtent], Drawn.Of), static input =>
        {
            var (start, size, count) = input;

            var positions = Heatmap.GetSizedPositions(start, size, count);
            var edges = Heatmap.GetEdges(positions.Value1, positions.Value2, count);

            return Exactly.Same(edges.Value1, start) && Exactly.Same(edges.Value2, start + (size * count));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
