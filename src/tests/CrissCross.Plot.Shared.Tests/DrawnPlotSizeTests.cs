// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using PlotModel = CrissCross.Plot.Plot;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Tests of <see cref="DrawnPlotSize"/>.</summary>
public sealed class DrawnPlotSizeTests
{
    /// <summary>The width the plot is drawn at.</summary>
    private const int Width = 320;

    /// <summary>The height the plot is drawn at.</summary>
    private const int Height = 240;

    /// <summary>Verifies that a plot that was never drawn has no size.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryGet_OfAPlotNeverDrawn_HasNoSize()
    {
        using var plot = new PlotModel();

        var drawn = DrawnPlotSize.TryGet(plot, out var width, out var height);

        await Assert.That(drawn).IsFalse();
        await Assert.That(width).IsEqualTo(0);
        await Assert.That(height).IsEqualTo(0);
    }

    /// <summary>Verifies that a drawn plot gives the size it was drawn at.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryGet_OfADrawnPlot_GivesItsSize()
    {
        using var plot = new PlotModel();
        plot.RenderInMemory(Width, Height);

        var drawn = DrawnPlotSize.TryGet(plot, out var width, out var height);

        await Assert.That(drawn).IsTrue();
        await Assert.That(width).IsEqualTo(Width);
        await Assert.That(height).IsEqualTo(Height);
    }
}
