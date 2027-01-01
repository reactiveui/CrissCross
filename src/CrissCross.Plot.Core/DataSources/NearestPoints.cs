// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CrissCross.Plot.Compat;

namespace CrissCross.Plot.DataSources;

/// <summary>Finds the nearest of many held points.</summary>
internal static class NearestPoints
{
    /// <summary>Finds the point nearest to a place. The first of equally near points wins.</summary>
    /// <param name="xs">The X values.</param>
    /// <param name="ys">The Y values, as many as the X values.</param>
    /// <param name="measure">How distance is measured.</param>
    /// <param name="squaredDistance">Receives the squared distance, or positive infinity when no point has one.</param>
    /// <returns>The place of the point, or a negative number when no point has a distance.</returns>
    internal static int IndexOf(ReadOnlySpan<double> xs, ReadOnlySpan<double> ys, in PointDistance measure, out double squaredDistance)
    {
        var nearest = -1;
        var best = double.PositiveInfinity;
        var place = 0;
        var end = 0;
        while (place < xs.Length)
        {
            if (place >= end)
            {
                place = DistanceLanes.SkipFarther(xs, ys, place, in measure, best);
                if (place >= xs.Length)
                {
                    break;
                }

                end = place + DistanceLanes.GroupLength;
            }

            var distance = measure.SquaredTo(xs[place], ys[place]);
            if (distance < best)
            {
                best = distance;
                nearest = place;
            }

            place++;
        }

        squaredDistance = best;
        return nearest;
    }
}
