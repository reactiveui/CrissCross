// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.CompilerServices;

namespace CrissCross.ControlRules;

/// <summary>Holds the range and rounding rules of the number boxes.</summary>
internal static class NumberLimits
{
    /// <summary>The largest number of decimal places that rounding accepts.</summary>
    private const int MaximumDecimalPlaces = 15;

    /// <summary>The wheel movement of one notch.</summary>
    private const double WheelNotch = 120D;

    /// <summary>Limits a number to a range.</summary>
    /// <param name="value">The number.</param>
    /// <param name="minimum">The smallest accepted number. It wins over a smaller maximum.</param>
    /// <param name="maximum">The largest accepted number.</param>
    /// <returns>The number in the range, or null without a number. A bound that is not a number limits nothing.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double? Limit(double? value, double minimum, double maximum)
    {
        if (value is not { } number)
        {
            return null;
        }

        // Comparisons rather than Math.Min and Math.Max, which return a bound that is not a number.
        var capped = number > maximum ? maximum : number;
        return capped < minimum ? minimum : capped;
    }

    /// <summary>Limits a color channel to the range of a byte, without rounding it.</summary>
    /// <param name="value">The requested channel.</param>
    /// <returns>The channel in the range. A value that is not a number is zero.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double ClampChannel(double value) =>
        double.IsNaN(value) ? 0D : Math.Clamp(value, byte.MinValue, byte.MaxValue);

    /// <summary>Rounds a slider or box value to a color channel.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The channel. A value that is not a number is zero.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static byte ToChannel(double value) =>
        double.IsNaN(value) ? (byte)0 : (byte)Math.Clamp(Math.Round(value), byte.MinValue, byte.MaxValue);

    /// <summary>Rounds a number for display.</summary>
    /// <param name="value">The number.</param>
    /// <param name="decimalPlaces">The largest number of decimal places. It is limited to the range from 0 to 15.</param>
    /// <returns>The rounded number.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double Round(double value, int decimalPlaces) =>
        Math.Round(value, Math.Clamp(decimalPlaces, 0, MaximumDecimalPlaces));

    /// <summary>Moves a slider value by a turn of the mouse wheel.</summary>
    /// <param name="value">The value.</param>
    /// <param name="step">The movement of one notch.</param>
    /// <param name="wheelDelta">The wheel movement.</param>
    /// <param name="minimum">The smallest accepted value.</param>
    /// <param name="maximum">The largest accepted value.</param>
    /// <returns>The moved value in the range.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double MoveByWheel(double value, double step, int wheelDelta, double minimum, double maximum) =>
        Math.Max(minimum, Math.Min(maximum, value + (step * wheelDelta / WheelNotch)));

    /// <summary>Decides whether a value may be kept.</summary>
    /// <param name="value">The value being set.</param>
    /// <param name="minimum">The lower limit, or null for none.</param>
    /// <param name="maximum">The upper limit, or null for none.</param>
    /// <returns>True when the value is a number inside the limits.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsWithin(double value, double? minimum, double? maximum) =>
        !double.IsNaN(value) && !(value < minimum) && !(value > maximum);
}
