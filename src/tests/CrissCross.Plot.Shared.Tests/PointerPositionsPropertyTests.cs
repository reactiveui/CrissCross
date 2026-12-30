// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using PlotModel = CrissCross.Plot.Plot;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Property tests of <see cref="PointerPositions"/>.</summary>
public sealed class PointerPositionsPropertyTests
{
    /// <summary>The width the plot is drawn at.</summary>
    private const int Width = 320;

    /// <summary>The height the plot is drawn at.</summary>
    private const int Height = 240;

    /// <summary>The size of both axis ranges.</summary>
    private const double Range = 10;

    /// <summary>The error that rounding a pixel to a float may add.</summary>
    private const double Tolerance = 0.001;

    /// <summary>The number of positions tried.</summary>
    private const int Iterations = 100;

    /// <summary>Verifies that the pixel of a point on the plot is published as that point again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Publish_IsTheInverseOfGetPixel()
    {
        var position = Gen.Double[0, Range];

        Gen.Select(position, position, Drawn.Of).Sample(
            static (x, y) =>
            {
                using var plot = new PlotModel();
                plot.Axes.SetLimits(0, Range, 0, Range);
                plot.RenderInMemory(Width, Height);
                var pixel = plot.GetPixel(new(x, y), plot.Axes.Bottom, plot.Axes.Left);
                using var listeners = new Signal<Coordinates>();
                var received = new List<Coordinates>();
                using var subscription = listeners.Subscribe(received.Add);

                var failure = PointerPositions.Publish(plot, pixel, plot.Axes.Bottom, plot.Axes.Left, listeners);

                return failure is null
                    && received.Count == 1
                    && Math.Abs(received[0].X - x) < Tolerance
                    && Math.Abs(received[0].Y - y) < Tolerance;
            },
            iter: Iterations);

        await Assert.That(position).IsNotNull();
    }
}
