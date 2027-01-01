// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CrissCross.Plot.DataSources;
#if !NETFRAMEWORK
using System.Numerics;
#endif

namespace CrissCross.Plot.Compat;

/// <summary>Passes over points that are too far away, many at a time. The .NET Framework looks at them one by one.</summary>
internal static class DistanceLanes
{
    /// <summary>Gets the number of points looked at together.</summary>
    internal static int GroupLength =>
#if NETFRAMEWORK
        1;
#else
        Vector<double>.Count;
#endif

    /// <summary>Finds the first group of points that holds one nearer than a limit.</summary>
    /// <param name="xs">The X values.</param>
    /// <param name="ys">The Y values, as many as the X values.</param>
    /// <param name="place">The place of the first point to look at.</param>
    /// <param name="measure">How distance is measured.</param>
    /// <param name="limit">The squared distance a point has to be under.</param>
    /// <returns>The place of the group, or of the first point that no whole group covers.</returns>
    internal static int SkipFarther(ReadOnlySpan<double> xs, ReadOnlySpan<double> ys, int place, in PointDistance measure, double limit)
    {
#if NETFRAMEWORK
        while (place < xs.Length && !(measure.SquaredTo(xs[place], ys[place]) < limit))
        {
            place++;
        }
#else
        var scale = measure.Scale;
        Vector<double> best = new(limit);
        for (; xs.Length - place >= Vector<double>.Count; place += Vector<double>.Count)
        {
            // These are the steps of PointDistance.SquaredTo in the same order, so each lane has its exact result.
            var across = (((new Vector<double>(xs[place..]) * scale.ScaleX) + new Vector<double>(scale.OffsetX)) - new Vector<double>(measure.At.X)) * measure.PixelsX;
            var up = (((new Vector<double>(ys[place..]) * scale.ScaleY) + new Vector<double>(scale.OffsetY)) - new Vector<double>(measure.At.Y)) * measure.PixelsY;
            if (Vector.LessThanAny((across * across) + (up * up), best))
            {
                break;
            }
        }
#endif

        return place;
    }
}
