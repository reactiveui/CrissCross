// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot;

/// <summary>Represents the minimum and maximum coordinates of a three-dimensional data set.</summary>
[System.Diagnostics.DebuggerDisplay("AxisLimits3d: {AxisLimits2d}")]
public readonly struct AxisLimits3d : IEquatable<AxisLimits3d>
{
    /// <summary>Initializes a new instance of the <see cref="AxisLimits3d"/> class.</summary>
    /// <param name="minimumX">The minimum X coordinate.</param>
    /// <param name="maximumX">The maximum X coordinate.</param>
    /// <param name="minimumY">The minimum Y coordinate.</param>
    /// <param name="maximumY">The maximum Y coordinate.</param>
    /// <param name="minimumZ">The minimum Z coordinate.</param>
    /// <param name="maximumZ">The maximum Z coordinate.</param>
    private AxisLimits3d(double minimumX, double maximumX, double minimumY, double maximumY, double minimumZ, double maximumZ)
    {
        XMin = minimumX;
        XMax = maximumX;
        YMin = minimumY;
        YMax = maximumY;
        ZMin = minimumZ;
        ZMax = maximumZ;
    }

    /// <summary>Gets the minimum X coordinate.</summary>
    public double XMin { get; }

    /// <summary>Gets the maximum X coordinate.</summary>
    public double XMax { get; }

    /// <summary>Gets the minimum Y coordinate.</summary>
    public double YMin { get; }

    /// <summary>Gets the maximum Y coordinate.</summary>
    public double YMax { get; }

    /// <summary>Gets the minimum Z coordinate.</summary>
    public double ZMin { get; }

    /// <summary>Gets the maximum Z coordinate.</summary>
    public double ZMax { get; }

    /// <summary>Gets the two-dimensional limits for the X and Y coordinates.</summary>
    public AxisLimits AxisLimits2d => new(XMin, XMax, YMin, YMax);

    /// <summary>Creates limits enclosing the provided three-dimensional coordinates.</summary>
    /// <param name="coordinates">The coordinates to enclose.</param>
    /// <returns>The minimum and maximum values for each axis.</returns>
    public static AxisLimits3d FromPoints(IEnumerable<Coordinates3d> coordinates)
    {
        CoordinateRange horizontalRange = new(double.MaxValue, double.MinValue);
        CoordinateRange verticalRange = new(double.MaxValue, double.MinValue);
        CoordinateRange depthRange = new(double.MaxValue, double.MinValue);
        foreach (var coordinate in coordinates)
        {
            horizontalRange = horizontalRange.Including(coordinate.X);
            verticalRange = verticalRange.Including(coordinate.Y);
            depthRange = depthRange.Including(coordinate.Z);
        }

        return new(horizontalRange.Value1, horizontalRange.Value2, verticalRange.Value1, verticalRange.Value2, depthRange.Value1, depthRange.Value2);
    }

    /// <summary>Determines whether two sets of three-dimensional limits are equal.</summary>
    /// <param name="left">The first set of limits.</param>
    /// <param name="right">The second set of limits.</param>
    /// <returns><see langword="true"/> when all six bounds are equal.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(AxisLimits3d left, AxisLimits3d right) => left.Equals(right);

    /// <summary>Determines whether two sets of three-dimensional limits are different.</summary>
    /// <param name="left">The first set of limits.</param>
    /// <param name="right">The second set of limits.</param>
    /// <returns><see langword="true"/> when any of the six bounds differ.</returns>
    public static bool operator !=(AxisLimits3d left, AxisLimits3d right) => !left.Equals(right);

    /// <summary>Determines whether this value equals another set of three-dimensional limits.</summary>
    /// <param name="other">The limits to compare.</param>
    /// <returns><see langword="true"/> when all six bounds are exactly equal.</returns>
    public bool Equals(AxisLimits3d other) =>
        ExactComparison.AreSameValue(XMin, other.XMin)
        && ExactComparison.AreSameValue(XMax, other.XMax)
        && ExactComparison.AreSameValue(YMin, other.YMin)
        && ExactComparison.AreSameValue(YMax, other.YMax)
        && ExactComparison.AreSameValue(ZMin, other.ZMin)
        && ExactComparison.AreSameValue(ZMax, other.ZMax);

    /// <summary>Determines whether this value equals the specified object.</summary>
    /// <param name="obj">The object to compare.</param>
    /// <returns><see langword="true"/> when the object is an equal set of limits.</returns>
    public override bool Equals(object? obj) => obj is AxisLimits3d other && Equals(other);

    /// <summary>Gets a hash code for this set of limits.</summary>
    /// <returns>A hash code based on all six coordinate bounds.</returns>
    public override int GetHashCode()
    {
        unchecked
        {
            var hashCode = XMin.GetHashCode();
            hashCode = (hashCode * 397) ^ XMax.GetHashCode();
            hashCode = (hashCode * 397) ^ YMin.GetHashCode();
            hashCode = (hashCode * 397) ^ YMax.GetHashCode();
            hashCode = (hashCode * 397) ^ ZMin.GetHashCode();
            return (hashCode * 397) ^ ZMax.GetHashCode();
        }
    }
}
