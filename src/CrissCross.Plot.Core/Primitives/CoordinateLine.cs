// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot;

/// <summary>Represents a straight line in coordinate space.</summary>
[System.Diagnostics.DebuggerDisplay("CoordinateLine: {XMin}")]
public readonly struct CoordinateLine : IEquatable<CoordinateLine>
{
    /// <summary>Initializes a new instance of the <see cref="CoordinateLine"/> struct from endpoint coordinates.</summary>
    /// <param name="x1">The first endpoint's X coordinate.</param>
    /// <param name="y1">The first endpoint's Y coordinate.</param>
    /// <param name="x2">The second endpoint's X coordinate.</param>
    /// <param name="y2">The second endpoint's Y coordinate.</param>
    public CoordinateLine(double x1, double y1, double x2, double y2)
    {
        X1 = x1;
        Y1 = y1;
        X2 = x2;
        Y2 = y2;
    }

    /// <summary>Initializes a new instance of the <see cref="CoordinateLine"/> struct from two points.</summary>
    /// <param name="pt1">The first endpoint.</param>
    /// <param name="pt2">The second endpoint.</param>
    public CoordinateLine(Coordinates pt1, Coordinates pt2)
    {
        X1 = pt1.X;
        Y1 = pt1.Y;
        X2 = pt2.X;
        Y2 = pt2.Y;
    }

    /// <summary>Initializes a new instance of the <see cref="CoordinateLine"/> struct from a point and slope.</summary>
    /// <param name="x">The X coordinate of the first point.</param>
    /// <param name="y">The Y coordinate of the first point.</param>
    /// <param name="slope">The line slope.</param>
    public CoordinateLine(double x, double y, double slope)
    {
        X1 = x;
        Y1 = y;
        X2 = x + 1;
        Y2 = y + slope;
    }

    /// <summary>Initializes a new instance of the <see cref="CoordinateLine"/> struct from a point and slope.</summary>
    /// <param name="point">The first point.</param>
    /// <param name="slope">The line slope.</param>
    public CoordinateLine(Coordinates point, double slope)
    {
        X1 = point.X;
        Y1 = point.Y;
        X2 = point.X + 1;
        Y2 = point.Y + slope;
    }

    /// <summary>Gets the X coordinate of the line's first endpoint.</summary>
    public double X1 { get; }

    /// <summary>Gets the X coordinate of the line's second endpoint.</summary>
    public double X2 { get; }

    /// <summary>Gets the Y coordinate of the line's first endpoint.</summary>
    public double Y1 { get; }

    /// <summary>Gets the Y coordinate of the line's second endpoint.</summary>
    public double Y2 { get; }

    /// <summary>Gets the minimum X coordinate of the endpoints.</summary>
    public double XMin => Math.Min(X1, X2);

    /// <summary>Gets the maximum X coordinate of the endpoints.</summary>
    public double XMax => Math.Max(X1, X2);

    /// <summary>Gets the minimum Y coordinate of the endpoints.</summary>
    public double YMin => Math.Min(Y1, Y2);

    /// <summary>Gets the maximum Y coordinate of the endpoints.</summary>
    public double YMax => Math.Max(Y1, Y2);

    /// <summary>Gets the horizontal difference between the endpoints.</summary>
    public double XSpan => X2 - X1;

    /// <summary>Gets the vertical difference between the endpoints.</summary>
    public double YSpan => Y2 - Y1;

    /// <summary>Gets the slope, or NaN for a vertical line.</summary>
    public double Slope => ExactComparison.AreEqual(X1, X2) ? double.NaN : YSpan / XSpan;

    /// <summary>Gets the slope angle in radians.</summary>
    public double SlopeRadians => Math.Atan(Slope);

    /// <summary>Gets the slope angle in degrees.</summary>
    public double SlopeDegrees => SlopeRadians * Constants.DegreesPerRadian;

    /// <summary>Gets the Y coordinate where the line crosses the Y axis.</summary>
    public double YIntercept => Y1 - (Slope * X1);

    /// <summary>Gets the length of the line.</summary>
    public float Length => (float)Math.Sqrt((XSpan * XSpan) + (YSpan * YSpan));

    /// <summary>Gets the first endpoint.</summary>
    public Coordinates Start => new(X1, Y1);

    /// <summary>Gets the second endpoint.</summary>
    public Coordinates End => new(X2, Y2);

    /// <summary>Gets the midpoint of the line.</summary>
    public Coordinates Center => new((X1 + X2) / Constants.Two, (Y1 + Y2) / Constants.Two);

    /// <summary>Determines whether two coordinate lines are equal.</summary>
    /// <param name="left">The first line.</param>
    /// <param name="right">The second line.</param>
    /// <returns><see langword="true"/> when the lines match.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(CoordinateLine left, CoordinateLine right) => left.Equals(right);

    /// <summary>Determines whether two coordinate lines are different.</summary>
    /// <param name="left">The first line.</param>
    /// <param name="right">The second line.</param>
    /// <returns><see langword="true"/> when the lines differ.</returns>
    public static bool operator !=(CoordinateLine left, CoordinateLine right) => !left.Equals(right);

    /// <summary>Extends the line to the bottom and top of a rectangle without changing its slope or intercept.</summary>
    /// <param name="rect">The rectangle boundaries.</param>
    /// <returns>The line from the rectangle's bottom edge to its top edge. A horizontal line goes from the left edge to the right edge.</returns>
    public CoordinateLine ExtendTo(CoordinateRect rect) => Math.Abs(YSpan) > 0
        ? new(X(rect.Bottom), rect.Bottom, X(rect.Top), rect.Top)
        : new(rect.Left, Y1, rect.Right, Y1);

    /// <summary>Gets the X position on the line at the given Y coordinate. A horizontal line has no single position, so the result is not a real number.</summary>
    /// <returns>The corresponding X coordinate.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public double X() =>
        X(0);

    /// <summary>Gets the X position on the line at the given Y coordinate. A horizontal line has no single position, so the result is not a real number.</summary>
    /// <param name="y">The Y coordinate; defaults to zero.</param>
    /// <returns>The corresponding X coordinate.</returns>
    public double X(double y) => X1 + ((y - Y1) * XSpan / YSpan);

    /// <summary>Gets the Y position on the line at the given X coordinate.</summary>
    /// <returns>The corresponding Y coordinate.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public double Y() =>
        Y(0);

    /// <summary>Gets the Y position on the line at the given X coordinate.</summary>
    /// <param name="x">The X coordinate; defaults to zero.</param>
    /// <returns>The corresponding Y coordinate.</returns>
    public double Y(double x) => (Slope * x) + YIntercept;

    /// <summary>Creates a translated copy of this line.</summary>
    /// <param name="deltaX">The horizontal translation.</param>
    /// <param name="deltaY">The vertical translation.</param>
    /// <returns>The translated line.</returns>
    public CoordinateLine WithDelta(double deltaX, double deltaY) => new(X1 + deltaX, Y1 + deltaY, X2 + deltaX, Y2 + deltaY);

    /// <summary>Creates a line with its endpoints reversed.</summary>
    /// <returns>The line with its second endpoint first.</returns>
    public CoordinateLine Reversed() => new(End, Start);

    /// <summary>Gets the smallest rectangle enclosing this line.</summary>
    /// <returns>The bounding rectangle.</returns>
    public CoordinateRect BoundingBox() => new(XMin, XMax, YMin, YMax);

    /// <summary>Determines whether this line equals another line.</summary>
    /// <param name="other">The line to compare.</param>
    /// <returns><see langword="true"/> when the endpoint coordinates match exactly.</returns>
    public bool Equals(CoordinateLine other) =>
        ExactComparison.AreSameValue(X1, other.X1)
        && ExactComparison.AreSameValue(X2, other.X2)
        && ExactComparison.AreSameValue(Y1, other.Y1)
        && ExactComparison.AreSameValue(Y2, other.Y2);

    /// <summary>Determines whether this line equals the specified object.</summary>
    /// <param name="obj">The object to compare.</param>
    /// <returns><see langword="true"/> when the object is an equal coordinate line.</returns>
    public override bool Equals(object? obj) => obj is CoordinateLine other && Equals(other);

    /// <summary>Gets a hash code for this line's endpoints.</summary>
    /// <returns>A hash code based on the endpoint coordinates.</returns>
    public override int GetHashCode()
    {
        unchecked
        {
            var hashCode = X1.GetHashCode();
            hashCode = (hashCode * 397) ^ X2.GetHashCode();
            hashCode = (hashCode * 397) ^ Y1.GetHashCode();
            return (hashCode * 397) ^ Y2.GetHashCode();
        }
    }

    /// <summary>Formats this line as text.</summary>
    /// <returns>A description of the endpoints.</returns>
    public override string ToString() => $"CoordinateLine from ({X1}, {Y1}) to ({X2}, {Y2})";

    /// <summary>Contains constants used by coordinate lines.</summary>
    private static class Constants
    {
        /// <summary>The divisor used to calculate the center.</summary>
        internal const double Two = 2;

        /// <summary>The conversion factor from radians to degrees.</summary>
        internal const double DegreesPerRadian = 180 / Math.PI;
    }
}
