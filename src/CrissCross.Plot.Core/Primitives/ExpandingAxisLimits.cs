// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using CrissCross.Compat;

namespace CrissCross.Plot;

/// <summary>
/// Axis limits that are gathered from data. Each <c>Including</c> method gives new limits that also hold what it was
/// given. Make one with <c>new()</c>, which holds nothing; the <see langword="default"/> value holds the point zero.
/// </summary>
[System.Diagnostics.DebuggerDisplay("ExpandingAxisLimits: {Left}")]
public readonly record struct ExpandingAxisLimits
{
    /// <summary>Initializes a new instance of the <see cref="ExpandingAxisLimits"/> struct with empty limits.</summary>
    public ExpandingAxisLimits()
    {
        Left = double.NaN;
        Right = double.NaN;
        Bottom = double.NaN;
        Top = double.NaN;
    }

    /// <summary>Initializes a new instance of the <see cref="ExpandingAxisLimits"/> struct with the specified initial limits.</summary>
    /// <param name="initialLimits">The initial axis limits.</param>
    public ExpandingAxisLimits(AxisLimits initialLimits)
        : this() => this = Including(initialLimits);

    /// <summary>Initializes a new instance of the <see cref="ExpandingAxisLimits"/> struct from the limits of the specified plottables.</summary>
    /// <param name="plottables">The plottables whose limits are included.</param>
    public ExpandingAxisLimits(IEnumerable<IPlottable> plottables)
        : this()
    {
        foreach (var plottable in plottables)
        {
            this = Including(plottable);
        }
    }

    /// <summary>Gets the left bound.</summary>
    public double Left { get; init; }

    /// <summary>Gets the right bound.</summary>
    public double Right { get; init; }

    /// <summary>Gets the bottom bound.</summary>
    public double Bottom { get; init; }

    /// <summary>Gets the top bound.</summary>
    public double Top { get; init; }

    /// <summary>Gets the horizontal span.</summary>
    public double HorizontalSpan => Right - Left;

    /// <summary>Gets the vertical span.</summary>
    public double VerticalSpan => Top - Bottom;

    /// <summary>Gets a value indicating whether the horizontal bounds are finite real values.</summary>
    public bool IsRealX => NumericConversion.AreReal(Left, Right);

    /// <summary>Gets a value indicating whether the vertical bounds are finite real values.</summary>
    public bool IsRealY => NumericConversion.AreReal(Bottom, Top);

    /// <summary>Gets a value indicating whether all bounds are finite real values.</summary>
    public bool IsReal => IsRealX && IsRealY;

    /// <summary>Gets a value indicating whether the limits describe a non-zero area.</summary>
    public bool HasArea => IsReal && HorizontalSpan != 0 && VerticalSpan != 0;

    /// <summary>Gets these bounds as axis limits.</summary>
    public AxisLimits AxisLimits => new(Left, Right, Bottom, Top);

    /// <summary>Determines whether these expanding limits equal the specified axis limits.</summary>
    /// <param name="a">The expanding limits.</param>
    /// <param name="b">The axis limits.</param>
    /// <returns><see langword="true"/> when all bounds are equal.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(in ExpandingAxisLimits a, in AxisLimits b) => a.Equals(b);

    /// <summary>Determines whether these expanding limits differ from the specified axis limits.</summary>
    /// <param name="a">The expanding limits.</param>
    /// <param name="b">The axis limits.</param>
    /// <returns><see langword="true"/> when any bound differs.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(in ExpandingAxisLimits a, in AxisLimits b) => !a.Equals(b);

    /// <summary>Formats the current bounds as text.</summary>
    /// <returns>A textual representation of the bounds.</returns>
    public override string ToString() => $"Expanding Limits: X=[{Left}, {Right}] Y=[{Bottom}, {Top}]";

    /// <summary>Gets these limits with other horizontal bounds.</summary>
    /// <param name="left">The left bound.</param>
    /// <param name="right">The right bound.</param>
    /// <returns>The new limits.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ExpandingAxisLimits WithX(double left, double right) => this with { Left = left, Right = right };

    /// <summary>Gets these limits with other vertical bounds.</summary>
    /// <param name="bottom">The bottom bound.</param>
    /// <param name="top">The top bound.</param>
    /// <returns>The new limits.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ExpandingAxisLimits WithY(double bottom, double top) => this with { Bottom = bottom, Top = top };

    /// <summary>Gets limits that also hold a coordinate pair.</summary>
    /// <param name="x">The horizontal coordinate.</param>
    /// <param name="y">The vertical coordinate.</param>
    /// <returns>The widened limits.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ExpandingAxisLimits Including(double x, double y) => IncludingX(x).IncludingY(y);

    /// <summary>Gets limits that also hold a plottable.</summary>
    /// <param name="plottable">The plottable whose limits are included.</param>
    /// <returns>The widened limits.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ExpandingAxisLimits Including(IPlottable plottable) => Including(plottable.GetAxisLimits());

    /// <summary>Gets limits that also hold a coordinate.</summary>
    /// <param name="coordinates">The coordinate to include.</param>
    /// <returns>The widened limits.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ExpandingAxisLimits Including(Coordinates coordinates) => Including(coordinates.X, coordinates.Y);

    /// <summary>Gets limits that also hold some coordinates.</summary>
    /// <param name="coordinates">The coordinates to include.</param>
    /// <returns>The widened limits.</returns>
    public ExpandingAxisLimits Including(IEnumerable<Coordinates> coordinates)
    {
        if (coordinates is IReadOnlyList<Coordinates> list && ListSpans.TryGetSpan(list, out var points))
        {
            return Including(points);
        }

        var limits = this;
        foreach (var coordinate in coordinates)
        {
            limits = limits.Including(coordinate);
        }

        return limits;
    }

    /// <summary>Gets limits that also hold some three-dimensional coordinates.</summary>
    /// <param name="coordinates">The coordinates to include, using their X and Y values.</param>
    /// <returns>The widened limits.</returns>
    public ExpandingAxisLimits Including(IEnumerable<Coordinates3d> coordinates)
    {
        var limits = this;
        foreach (var coordinate in coordinates)
        {
            limits = limits.Including(coordinate.X, coordinate.Y);
        }

        return limits;
    }

    /// <summary>Gets limits that also hold a rectangle.</summary>
    /// <param name="rect">The rectangle whose bounds are included.</param>
    /// <returns>The widened limits.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ExpandingAxisLimits Including(CoordinateRect rect) =>
        Including(rect.Left, rect.Top).Including(rect.Right, rect.Bottom);

    /// <summary>Gets limits that also hold other axis limits.</summary>
    /// <param name="limits">The limits to include.</param>
    /// <returns>The widened limits.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ExpandingAxisLimits Including(AxisLimits limits) => IncludingX(limits).IncludingY(limits);

    /// <summary>Gets limits whose horizontal bounds also hold a coordinate.</summary>
    /// <param name="x">The horizontal coordinate to include.</param>
    /// <returns>The widened limits.</returns>
    public ExpandingAxisLimits IncludingX(double x)
    {
        var (left, right) = AxisLimitExpansion.Include(Left, Right, x);
        return WithX(left, right);
    }

    /// <summary>Gets limits whose horizontal bounds also hold those of other limits.</summary>
    /// <param name="limits">The axis limits to include.</param>
    /// <returns>The widened limits.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ExpandingAxisLimits IncludingX(AxisLimits limits) => IncludingX(limits.Left).IncludingX(limits.Right);

    /// <summary>Gets limits whose vertical bounds also hold a coordinate.</summary>
    /// <param name="y">The vertical coordinate to include.</param>
    /// <returns>The widened limits.</returns>
    public ExpandingAxisLimits IncludingY(double y)
    {
        var (bottom, top) = AxisLimitExpansion.Include(Bottom, Top, y);
        return WithY(bottom, top);
    }

    /// <summary>Gets limits whose vertical bounds also hold those of other limits.</summary>
    /// <param name="limits">The axis limits to include.</param>
    /// <returns>The widened limits.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ExpandingAxisLimits IncludingY(AxisLimits limits) => IncludingY(limits.Bottom).IncludingY(limits.Top);

    /// <summary>Determines whether these limits equal axis limits.</summary>
    /// <param name="other">The axis limits to compare.</param>
    /// <returns><see langword="true"/> when all bounds are equal.</returns>
    public bool Equals(in AxisLimits other) => ExactComparison.AreSameValue(Left, other.Left)
        && ExactComparison.AreSameValue(Right, other.Right)
        && ExactComparison.AreSameValue(Top, other.Top)
        && ExactComparison.AreSameValue(Bottom, other.Bottom);

    /// <summary>Gets limits that also hold some points.</summary>
    /// <param name="points">The points to include.</param>
    /// <returns>The widened limits.</returns>
    internal ExpandingAxisLimits Including(ReadOnlySpan<Coordinates> points)
    {
        Compat.NumberLanes.Measure(points, out var xs, out var ys);
        if (NumericConversion.AreReal(xs.Min, xs.Max) && NumericConversion.AreReal(ys.Min, ys.Max))
        {
            return Including(xs.Min, ys.Min).Including(xs.Max, ys.Max);
        }

        var limits = this;
        foreach (var point in points)
        {
            limits = limits.Including(point);
        }

        return limits;
    }
}
