// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using PlotModel = CrissCross.Plot.Plot;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Property tests of <see cref="DrawnPlotSize"/>.</summary>
public sealed class DrawnPlotSizePropertyTests
{
    /// <summary>The smallest side tried.</summary>
    private const int Smallest = 50;

    /// <summary>The largest side tried.</summary>
    private const int Largest = 600;

    /// <summary>The number of plots drawn.</summary>
    private const int Iterations = 40;

    /// <summary>Verifies that the size is always that of the latest drawing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryGet_GivesTheSizeOfTheLatestDrawing()
    {
        var side = Gen.Int[Smallest, Largest];

        Gen.Select(side, side, side, side, Drawn.Of).Sample(
            static (firstWidth, firstHeight, width, height) =>
            {
                using var plot = new PlotModel();
                plot.RenderInMemory(firstWidth, firstHeight);
                plot.RenderInMemory(width, height);
                return DrawnPlotSize.TryGet(plot, out var drawnWidth, out var drawnHeight) && drawnWidth == width && drawnHeight == height;
            },
            iter: Iterations);

        await Assert.That(DrawnPlotSize.NotDrawnSaveError).IsNotEmpty();
    }
}
