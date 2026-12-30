// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.AxisRules;

/// <summary>Moves an axis so that it stays within a boundary, or so that it keeps covering one.</summary>
internal static class AxisBoundary
{
    /// <summary>Moves the ends of an axis that are on the wrong side of the limits.</summary>
    /// <param name="axis">The axis to adjust.</param>
    /// <param name="limits">The boundary.</param>
    /// <param name="keepWithin">
    /// <see langword="true"/> when the limits are the most the view may show, and <see langword="false"/> when they are the
    /// least it must show.
    /// </param>
    internal static void Adjust(IAxis axis, in CoordinateRange limits, bool keepWithin)
    {
        var current = Math.Abs(axis.Range.Span);
        var span = keepWithin ? Math.Min(current, limits.Length) : Math.Max(current, limits.Length);
        if (axis.IsInverted())
        {
            if (IsPast(axis.Min, limits.Max, keepWithin))
            {
                axis.Range = new(limits.Max, limits.Max - span);
            }

            if (IsPast(axis.Max, limits.Min, !keepWithin))
            {
                axis.Range = new(limits.Min + span, limits.Min);
            }
        }
        else
        {
            if (IsPast(axis.Max, limits.Max, keepWithin))
            {
                axis.Range = new(limits.Max - span, limits.Max);
            }

            if (IsPast(axis.Min, limits.Min, !keepWithin))
            {
                axis.Range = new(limits.Min, limits.Min + span);
            }
        }
    }

    /// <summary>Checks whether a value is strictly on one side of a boundary.</summary>
    /// <param name="value">The value.</param>
    /// <param name="boundary">The boundary.</param>
    /// <param name="above">Whether to look above the boundary instead of below it.</param>
    /// <returns>Whether the value is on that side. A value that is not a number is on neither.</returns>
    private static bool IsPast(double value, double boundary, bool above) => above ? value > boundary : value < boundary;
}
