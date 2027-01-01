// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <see cref="TINPlot"/>.</summary>
public sealed class TINPlotTests
{
    /// <summary>The width and height of the picture.</summary>
    private const int Size = 100;

    /// <summary>Checks a network whose parts are all turned off draws nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_EveryPartOff_DrawsNothing()
    {
        Coordinates3d[] points = [new(0, 0, 0), new(1, 0, 1), new(0, 1, 1)];
        TINPlot network = new(points)
        {
            MarkerStyle = new(MarkerShape.None, 0),
            NetworkLineStyle = new() { IsVisible = false },
            VoronoiMarkerStyle = new(MarkerShape.None, 0),
            VoronoiLineStyle = new() { IsVisible = false },
            ContourLineStyle = new() { IsVisible = false },
        };
        TINPlot hidden = new(points) { IsVisible = false };

        await Assert.That(DrawPicture(network).AsSpan().SequenceEqual(DrawPicture(hidden))).IsTrue();
    }

    /// <summary>Draws a network on fixed axes.</summary>
    /// <param name="network">The network.</param>
    /// <returns>The bytes of the picture.</returns>
    private static byte[] DrawPicture(TINPlot network)
    {
        using var plot = new Plot();
        _ = plot.Add.Plottable(network);
        plot.Axes.SetLimits(0, 1, 0, 1);
        return plot.GetImage(Size, Size).GetImageBytes();
    }
}
