// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot;

/// <summary>Represents a pair of bounding coordinates on a single axis. Inverted ranges are permitted.</summary>
/// <param name="value1">The first endpoint.</param>
/// <param name="value2">The second endpoint.</param>
[System.Diagnostics.DebuggerDisplay("CoordinateRange: {Span}")]
public readonly struct CoordinateRange(double value1, double value2) : IEquatable<CoordinateRange>
{
    /// <summary>The divisor used to calculate the range center.</summary>
    private const double CenterDivisor = 2;

    /// <summary>The base of the exponential zoom that pointer movement gives.</summary>
    private const double ZoomBase = 10;

    // TODO: Figure out how to avoid using NotSet and NoLimits magic numbers.
    // This struct should probably be broken into a small collection of types.
    /// <summary>Gets a value indicating that the range has not been set.</summary>
    public static CoordinateRange NotSet => new(double.PositiveInfinity, double.NegativeInfinity);

    /// <summary>Gets a value indicating that the range has no defined limits.</summary>
    public static CoordinateRange NoLimits => new(double.NaN, double.NaN);

    /// <summary>Gets an unbounded range.</summary>
    public static CoordinateRange Infinity => new(double.NegativeInfinity, double.PositiveInfinity);

    /// <summary>Gets the first endpoint as provided.</summary>
    public double Value1 { get; } = value1;

    /// <summary>Gets the second endpoint as provided.</summary>
    public double Value2 { get; } = value2;

    /// <summary>Gets the lower of the two endpoints.</summary>
    public double Min { get; } = Math.Min(value1, value2);

    /// <summary>Gets the higher of the two endpoints.</summary>
    public double Max { get; } = Math.Max(value1, value2);

    /// <summary>Gets whether the first endpoint is greater than the second.</summary>
    public bool IsInverted { get; } = value1 > value2;

    /// <summary>Gets the signed distance from <see cref="Value1"/> to <see cref="Value2"/>.</summary>
    public double Span => Value2 - Value1;

    /// <summary>Gets the center between the two endpoints.</summary>
    public double Center => (Value1 + Value2) / CenterDivisor;

    /// <summary>Gets the non-negative distance between <see cref="Min"/> and <see cref="Max"/>.</summary>
    public double Length => Math.Abs(Span);

    /// <summary>Gets a value indicating whether the range has a non-zero, finite span.</summary>
    public bool HasBeenSet => NumericConversion.IsReal(Span) && Span != 0;

    /// <summary>Determines whether two ranges are equal.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(CoordinateRange a, CoordinateRange b) => a.Equals(b);

    /// <summary>Determines whether two ranges are different.</summary>
    public static bool operator !=(CoordinateRange a, CoordinateRange b) => !a.Equals(b);

    /// <summary>Returns the extrema of values, ignoring infinite and NaN entries.</summary>
    /// <param name="values">The values to examine.</param>
    /// <returns>The minimum and maximum values, or <see cref="NoLimits"/> when none are real.</returns>
    public static CoordinateRange Extrema(IEnumerable<double> values)
    {
        var minimum = double.PositiveInfinity;
        var maximum = double.NegativeInfinity;
        var hasValue = false;
        foreach (var value in values)
        {
            if (!NumericConversion.IsReal(value))
            {
                continue;
            }

            minimum = Math.Min(minimum, value);
            maximum = Math.Max(maximum, value);
            hasValue = true;
        }

        return hasValue ? new(minimum, maximum) : NoLimits;
    }

    /// <summary>Returns the range with its endpoints in ascending order.</summary>
    /// <returns>A range whose first endpoint is not greater than its second.</returns>
    public CoordinateRange Rectified() => new(Min, Max);

    /// <summary>Gets this range widened to hold a value, keeping which end is first. A value that is not finite changes nothing.</summary>
    /// <param name="value">The value to hold.</param>
    /// <returns>The widened range.</returns>
    public CoordinateRange Including(double value)
    {
        // Infinite and missing values have no place on an axis.
        if (!NumericConversion.IsReal(value))
        {
            return this;
        }

        return new(
            double.IsNaN(Value1) || value < Value1 ? value : Value1,
            double.IsNaN(Value2) || value > Value2 ? value : Value2);
    }

    /// <summary>Gets this range widened to hold both ends of another.</summary>
    /// <param name="range">The range to hold.</param>
    /// <returns>The widened range.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public CoordinateRange Including(CoordinateRange range) => Including(range.Value1).Including(range.Value2);

    /// <summary>Gets this range moved by an amount.</summary>
    /// <param name="delta">The amount to move.</param>
    /// <returns>The moved range.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public CoordinateRange Panned(double delta) => new(Value1 + delta, Value2 + delta);

    /// <summary>Gets this range moved by a pointer movement in pixels.</summary>
    /// <param name="mouseDeltaPx">The pointer movement in pixels.</param>
    /// <param name="dataSizePx">The pixel size of the data area.</param>
    /// <returns>The moved range.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public CoordinateRange PannedByMouse(float mouseDeltaPx, float dataSizePx) => Panned(mouseDeltaPx / (dataSizePx / Span));

    /// <summary>Gets this range zoomed by a fraction around its center.</summary>
    /// <param name="frac">The zoom fraction. A fraction above 1 zooms in.</param>
    /// <returns>The zoomed range.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public CoordinateRange ZoomedByFraction(double frac) => ZoomedByFraction(frac, Center);

    /// <summary>Gets this range zoomed by a fraction around a coordinate, which stays where it is on screen.</summary>
    /// <param name="frac">The zoom fraction. A fraction above 1 zooms in.</param>
    /// <param name="zoomTo">The coordinate to zoom around.</param>
    /// <returns>The zoomed range.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public CoordinateRange ZoomedByFraction(double frac, double zoomTo) =>
        new(zoomTo - ((zoomTo - Value1) / frac), zoomTo + ((Value2 - zoomTo) / frac));

    /// <summary>Gets this range with its span multiplied around its center.</summary>
    /// <param name="multiple">The span multiplier.</param>
    /// <returns>The new range.</returns>
    public CoordinateRange ZoomedOut(double multiple)
    {
        var halfSpan = (Span * multiple) / CenterDivisor;
        return new(Center - halfSpan, Center + halfSpan);
    }

    /// <summary>Gets this range zoomed in response to a pointer movement.</summary>
    /// <param name="deltaPx">The pointer movement in pixels.</param>
    /// <param name="dataSizePx">The pixel size of the data area.</param>
    /// <returns>The zoomed range.</returns>
    public CoordinateRange ZoomedByMouse(float deltaPx, float dataSizePx)
    {
        double deltaFraction = deltaPx / (Math.Abs(deltaPx) + dataSizePx);
        return ZoomedByFraction(Math.Pow(ZoomBase, deltaFraction));
    }

    /// <summary>Formats this range and its inversion state.</summary>
    /// <returns>A textual representation of this range.</returns>
    public override string ToString() => IsInverted
        ? $"CoordinateRange [{Min}, {Max}] (inverted)"
        : $"CoordinateRange [{Min}, {Max}]";

    /// <summary>Determines whether the range contains a value, including its endpoints.</summary>
    /// <param name="value">The value to test.</param>
    /// <returns><see langword="true"/> when the value is within the range.</returns>
    public bool Contains(double value) => Min <= value && value <= Max;

    /// <summary>Determines whether this range overlaps another range.</summary>
    /// <param name="other">The range to compare.</param>
    /// <returns><see langword="true"/> when the ranges share any value.</returns>
    public bool Overlaps(CoordinateRange other) =>
        Contains(other.Min) || Contains(other.Max) || other.Contains(Min) || other.Contains(Max);

    /// <summary>Returns a copy of this range expanded to include a point.</summary>
    /// <param name="value">The value to include.</param>
    /// <returns>The expanded range.</returns>
    public CoordinateRange Expanded(double value)
    {
        var minimum = Math.Min(Min, value);
        var maximum = Math.Max(Max, value);
        return new(minimum, maximum);
    }

    /// <summary>Determines whether this range equals another range.</summary>
    /// <param name="other">The range to compare.</param>
    /// <returns><see langword="true"/> when the endpoints are equal.</returns>
    public bool Equals(CoordinateRange other) =>
        ExactComparison.AreSameValue(Value1, other.Value1) && ExactComparison.AreSameValue(Value2, other.Value2);

    /// <summary>Determines whether this range equals the specified object.</summary>
    /// <param name="obj">The object to compare.</param>
    /// <returns><see langword="true"/> when the object is an equal range.</returns>
    public override bool Equals(object? obj) => obj is CoordinateRange other && Equals(other);

    /// <summary>Gets a hash code for this range.</summary>
    /// <returns>A hash code based on both endpoints.</returns>
    public override int GetHashCode()
    {
        var hash = 17;
        hash = (hash * 23) + Value1.GetHashCode();
        hash = (hash * 23) + Value2.GetHashCode();
        return hash;
    }

    /// <summary>Gets the range of a span around a center.</summary>
    /// <param name="center">The center.</param>
    /// <param name="span">The span.</param>
    /// <returns>The range.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static CoordinateRange Around(double center, double span) =>
        new(center - (span / CenterDivisor), center + (span / CenterDivisor));
}
