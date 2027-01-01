// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot;

/// <summary>Represents a width and height in coordinate units.</summary>
/// <param name="width">The size width.</param>
/// <param name="height">The size height.</param>
[System.Diagnostics.DebuggerDisplay("CoordinateSize: {Area}")]
public readonly struct CoordinateSize(double width, double height) : IEquatable<CoordinateSize>
{
    /// <summary>Gets or sets the width.</summary>
    public double Width { get; init; } = width;

    /// <summary>Gets or sets the height.</summary>
    public double Height { get; init; } = height;

    /// <summary>Gets the size area.</summary>
    public double Area => Width * Height;

    /// <summary>Determines whether two sizes are equal.</summary>
    /// <param name="a">The first size.</param>
    /// <param name="b">The second size.</param>
    /// <returns><see langword="true"/> when both dimensions are equal.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(CoordinateSize a, CoordinateSize b) => a.Equals(b);

    /// <summary>Determines whether two sizes differ.</summary>
    /// <param name="a">The first size.</param>
    /// <param name="b">The second size.</param>
    /// <returns><see langword="true"/> when either dimension differs.</returns>
    public static bool operator !=(CoordinateSize a, CoordinateSize b) => !a.Equals(b);

    /// <summary>Determines whether this size equals another size.</summary>
    /// <param name="other">The size to compare.</param>
    /// <returns><see langword="true"/> when both dimensions are equal.</returns>
    public bool Equals(CoordinateSize other) => ExactComparison.AreSameValue(Width, other.Width) && ExactComparison.AreSameValue(Height, other.Height);

    /// <summary>Determines whether this size equals the specified object.</summary>
    /// <param name="obj">The object to compare.</param>
    /// <returns><see langword="true"/> when the object is an equal size.</returns>
    public override bool Equals(object? obj) => obj is CoordinateSize other && Equals(other);

    /// <summary>Gets a hash code for this size.</summary>
    /// <returns>A hash code based on its dimensions.</returns>
    public override int GetHashCode() => Width.GetHashCode() ^ Height.GetHashCode();
}
