// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot;

/// <summary>Represents a three-dimensional point in coordinate space.</summary>
/// <param name="x">The X coordinate.</param>
/// <param name="y">The Y coordinate.</param>
/// <param name="z">The Z coordinate.</param>
[System.Diagnostics.DebuggerDisplay("Coordinates3d: {X}")]
public readonly struct Coordinates3d(double x, double y, double z) : IEquatable<Coordinates3d>
{
    /// <summary>Gets a coordinate whose values are all NaN.</summary>
    public static Coordinates3d NaN => new(double.NaN, double.NaN, double.NaN);

    /// <summary>Gets the origin coordinate.</summary>
    public static Coordinates3d Origin => new(0, 0, 0);

    /// <summary>Gets a coordinate whose values are positive infinity.</summary>
    public static Coordinates3d Infinity => new(double.PositiveInfinity, double.PositiveInfinity, double.PositiveInfinity);

    /// <summary>Gets or sets the X coordinate.</summary>
    public double X { get; init; } = x;

    /// <summary>Gets or sets the Y coordinate.</summary>
    public double Y { get; init; } = y;

    /// <summary>Gets or sets the Z coordinate.</summary>
    public double Z { get; init; } = z;

    /// <summary>Gets whether all three coordinates are finite real values.</summary>
    public bool AreReal => NumericConversion.IsReal(X) && NumericConversion.IsReal(Y) && NumericConversion.IsReal(Z);

    /// <summary>Determines whether two coordinates are equal.</summary>
    /// <param name="a">The first coordinate.</param>
    /// <param name="b">The second coordinate.</param>
    /// <returns><see langword="true"/> when all coordinates are equal.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Coordinates3d a, Coordinates3d b) => a.Equals(b);

    /// <summary>Determines whether two coordinates differ.</summary>
    /// <param name="a">The first coordinate.</param>
    /// <param name="b">The second coordinate.</param>
    /// <returns><see langword="true"/> when any coordinate differs.</returns>
    public static bool operator !=(Coordinates3d a, Coordinates3d b) => !a.Equals(b);

    /// <summary>Gets the squared Euclidean distance to another coordinate.</summary>
    /// <param name="pt">The coordinate to measure to.</param>
    /// <returns>The squared distance.</returns>
    public double DistanceSquared(Coordinates3d pt)
    {
        var deltaX = Math.Abs(X - pt.X);
        var deltaY = Math.Abs(Y - pt.Y);
        var deltaZ = Math.Abs(Z - pt.Z);
        return (deltaX * deltaX) + (deltaY * deltaY) + (deltaZ * deltaZ);
    }

    /// <summary>Gets the Euclidean distance to another coordinate.</summary>
    /// <param name="pt">The coordinate to measure to.</param>
    /// <returns>The distance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double Distance(Coordinates3d pt) => Math.Sqrt(DistanceSquared(pt));

    /// <summary>Formats this coordinate as text.</summary>
    /// <returns>A textual representation of the coordinate.</returns>
    public override string ToString() => $"Coordinates {{ X = {X}, Y = {Y}, Z = {Z} }}";

    /// <summary>Determines whether this coordinate equals another coordinate.</summary>
    /// <param name="other">The coordinate to compare.</param>
    /// <returns><see langword="true"/> when all coordinates are equal.</returns>
    public bool Equals(Coordinates3d other) =>
        ExactComparison.AreSameValue(X, other.X) && ExactComparison.AreSameValue(Y, other.Y) && ExactComparison.AreSameValue(Z, other.Z);

    /// <summary>Determines whether this coordinate equals the specified object.</summary>
    /// <param name="obj">The object to compare.</param>
    /// <returns><see langword="true"/> when the object is an equal coordinate.</returns>
    public override bool Equals(object? obj) => obj is Coordinates3d other && Equals(other);

    /// <summary>Gets a hash code for this coordinate.</summary>
    /// <returns>A hash code based on all three values.</returns>
    public override int GetHashCode() => X.GetHashCode() ^ Y.GetHashCode() ^ Z.GetHashCode();

    /// <summary>Creates a translated copy of this coordinate.</summary>
    /// <param name="deltaX">The X translation.</param>
    /// <param name="deltaY">The Y translation.</param>
    /// <param name="deltaZ">The Z translation.</param>
    /// <returns>The translated coordinate.</returns>
    public Coordinates3d WithDelta(double deltaX, double deltaY, double deltaZ) => new(X + deltaX, Y + deltaY, Z + deltaZ);

    /// <summary>Gets the X and Y coordinates as a two-dimensional coordinate.</summary>
    /// <returns>The two-dimensional coordinate.</returns>
    public Coordinates Coordinates2d() => new(X, Y);
}
