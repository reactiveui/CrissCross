// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the wrappers that make another item able to be hit and dragged.</summary>
internal static class DecoratorCases
{
    /// <summary>The width and height of a picture.</summary>
    internal const int Size = 240;

    /// <summary>The largest coordinate.</summary>
    internal const int Largest = 20;

    /// <summary>The largest reach of a hit test in pixels.</summary>
    internal const int MaximumReach = 10;

    /// <summary>The kinds of item that can be dragged.</summary>
    internal const int Kinds = 9;

    /// <summary>The largest rounding error allowed.</summary>
    internal const double Tolerance = 1e-9;

    /// <summary>Adds an item of one of the draggable kinds.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="kind">Which kind.</param>
    /// <returns>The item.</returns>
    internal static IPlottable Add(Plot plot, int kind)
    {
        double[] xs = [1, 1 + 1];
        return kind switch
        {
            0 => plot.Add.Signal(xs),
            1 => plot.Add.SignalXY(xs, xs),
            1 + 1 => Filled(plot.Add.DataLogger(), xs),
            1 + 1 + 1 => Streaming(plot.Add.DataStreamer(xs.Length), xs),
            1 + 1 + 1 + 1 => plot.Add.Scatter(xs, xs),
            1 + 1 + 1 + 1 + 1 => plot.Add.Arrow(1, 1, 1 + 1, 1),
            1 + 1 + 1 + 1 + 1 + 1 => plot.Add.Circle(1, 1, 1),
            1 + 1 + 1 + 1 + 1 + 1 + 1 => plot.Add.ImageMarker(new(1, 1), new(1, 1, Colors.Red)),
            _ => plot.Add.Marker(1, 1),
        };
    }

    /// <summary>Gives a logger some points.</summary>
    /// <param name="logger">The logger.</param>
    /// <param name="points">The values used for both coordinates.</param>
    /// <returns>The same logger, filled.</returns>
    internal static DataLogger Filled(DataLogger logger, double[] points)
    {
        logger.Add(points, points);
        return logger;
    }

    /// <summary>Gives a streamer some values.</summary>
    /// <param name="streamer">The streamer.</param>
    /// <param name="values">The heights to stream.</param>
    /// <returns>The same streamer, filled.</returns>
    internal static DataStreamer Streaming(DataStreamer streamer, double[] values)
    {
        streamer.AddRange(values);
        return streamer;
    }
}
