// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the things drawn over a plot: the zoom box and the triangulated network.</summary>
internal static class OverlayCases
{
    /// <summary>The width and height of a picture.</summary>
    internal const int Size = 240;

    /// <summary>The largest coordinate of a point.</summary>
    internal const int Largest = 20;

    /// <summary>The most points of a network.</summary>
    internal const int MaximumPoints = 8;

    /// <summary>The largest rounding error allowed.</summary>
    internal const double Tolerance = 1e-6;

    /// <summary>Changes the style of one part of a network.</summary>
    /// <param name="network">The network.</param>
    /// <param name="part">Which part.</param>
    internal static void Restyle(TINPlot network, int part)
    {
        const int Wide = 9;
        switch (part)
        {
            case 0:
            {
                network.MarkerStyle = new(MarkerShape.FilledSquare, Wide, Colors.Green);
                break;
            }

            case 1:
            {
                network.NetworkLineStyle = new(Wide, Colors.Green);
                break;
            }

            case 1 + 1:
            {
                network.VoronoiMarkerStyle = new(MarkerShape.FilledSquare, Wide, Colors.Green);
                break;
            }

            case 1 + 1 + 1:
            {
                network.VoronoiLineStyle = new(Wide, Colors.Green);
                break;
            }

            default:
            {
                network.ContourLineStyle = new(Wide, Colors.Green);
                break;
            }
        }
    }

    /// <summary>Checks a range is the wanted one.</summary>
    /// <param name="first">The first edge found.</param>
    /// <param name="second">The second edge found.</param>
    /// <param name="wantedFirst">The first edge wanted.</param>
    /// <param name="wantedSecond">The second edge wanted.</param>
    /// <returns>Whether it is. A drag of no size leaves a range that is not checked.</returns>
    internal static bool Matches(double first, double second, double wantedFirst, double wantedSecond) =>
        Math.Abs(wantedFirst - wantedSecond) < Tolerance
        || (Math.Abs(first - wantedFirst) < Tolerance && Math.Abs(second - wantedSecond) < Tolerance);
}
