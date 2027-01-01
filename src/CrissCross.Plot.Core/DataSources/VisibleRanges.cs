// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using CrissCross.Compat;

namespace CrissCross.Plot.DataSources;

/// <summary>Reads the part of a source's values that is rendered.</summary>
internal static class VisibleRanges
{
    /// <summary>Gets the range of a run of values, leaving out those that are not finite.</summary>
    /// <typeparam name="T">The type of the values.</typeparam>
    /// <param name="values">All the values.</param>
    /// <param name="skip">How many values come before the run.</param>
    /// <param name="take">How many values the run has.</param>
    /// <returns>The range of the run, or <see cref="CoordinateRange.NoLimits"/> when it has no finite value.</returns>
    internal static CoordinateRange GetExtrema<T>(IReadOnlyList<T> values, int skip, int take)
    {
        var start = Math.Max(0, skip);
        var count = Math.Min(Math.Max(0, values.Count - start), Math.Max(0, take));
        var range = NumberRanges.OfReal(values, start, count);
        return range.Min <= range.Max ? new(range.Min, range.Max) : CoordinateRange.NoLimits;
    }

    /// <summary>Gets a run of the points that two columns of values make, without copying them.</summary>
    /// <typeparam name="T1">The type of the horizontal values.</typeparam>
    /// <typeparam name="T2">The type of the vertical values.</typeparam>
    /// <param name="xs">The horizontal values.</param>
    /// <param name="ys">The vertical values.</param>
    /// <param name="skip">How many points come before the run.</param>
    /// <param name="take">How many points the run has.</param>
    /// <returns>A view of the points.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static IReadOnlyList<Coordinates> GetPoints<T1, T2>(IReadOnlyList<T1> xs, IReadOnlyList<T2> ys, int skip, int take) =>
        xs.ZipView(ys, static (x, y) => NumericConversion.GenericToCoordinates(ref x, ref y))
            .SkipView(skip)
            .TakeView(take);

    /// <summary>Gets the limits of a run of coordinates.</summary>
    /// <param name="coordinates">All the coordinates.</param>
    /// <param name="skip">How many coordinates come before the run.</param>
    /// <param name="take">How many coordinates the run has.</param>
    /// <returns>The limits of the run.</returns>
    internal static AxisLimits GetLimits(IReadOnlyList<Coordinates> coordinates, int skip, int take)
    {
        ExpandingAxisLimits limits = new();
        if (!ListSpans.TryGetSpan(coordinates, out var points))
        {
            return limits.Including(coordinates.SkipView(skip).TakeView(take)).AxisLimits;
        }

        var start = Math.Min(Math.Max(0, skip), points.Length);
        return limits.Including(points.Slice(start, Math.Min(points.Length - start, Math.Max(0, take)))).AxisLimits;
    }
}
