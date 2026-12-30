// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using PlotModel = CrissCross.Plot.Plot;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Tests of <see cref="PointerPositions"/>.</summary>
public sealed class PointerPositionsTests
{
    /// <summary>The width the plot is drawn at.</summary>
    private const int Width = 320;

    /// <summary>The height the plot is drawn at.</summary>
    private const int Height = 240;

    /// <summary>A pointer position on the plot.</summary>
    private static readonly Pixel Pointer = new(100F, 100F);

    /// <summary>Verifies that the listeners get the plot coordinates of the pointer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Publish_SendsThePlotCoordinates()
    {
        using var plot = new PlotModel();
        plot.RenderInMemory(Width, Height);
        var listener = new Listener(null);

        var failure = PointerPositions.Publish(plot, Pointer, plot.Axes.Bottom, plot.Axes.Left, listener);

        await Assert.That(failure).IsNull();
        await Assert.That(listener.Received.Count).IsEqualTo(1);
        await Assert.That(listener.Received[0]).IsEqualTo(plot.GetCoordinates(Pointer, plot.Axes.Bottom, plot.Axes.Left));
    }

    /// <summary>Verifies that what a listener throws is returned and not thrown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Publish_ReturnsWhatAListenerThrows()
    {
        using var plot = new PlotModel();
        plot.RenderInMemory(Width, Height);
        var thrown = new InvalidOperationException("listener");

        var failure = PointerPositions.Publish(plot, Pointer, plot.Axes.Bottom, plot.Axes.Left, new Listener(thrown));

        await Assert.That(ReferenceEquals(failure, thrown)).IsTrue();
    }

    /// <summary>Records the coordinates it receives, or fails with a given exception.</summary>
    /// <param name="failure">What to throw, or null to record.</param>
    private sealed class Listener(Exception? failure) : IObserver<Coordinates>
    {
        /// <summary>Gets the coordinates received.</summary>
        internal List<Coordinates> Received { get; } = [];

        /// <inheritdoc/>
        public void OnNext(Coordinates value)
        {
            if (failure is not null)
            {
                throw failure;
            }

            Received.Add(value);
        }

        /// <inheritdoc/>
        public void OnError(Exception error)
        {
        }

        /// <inheritdoc/>
        public void OnCompleted()
        {
        }
    }
}
