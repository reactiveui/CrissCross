// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot;

/// <summary>Widens a pair of axis limits to hold a coordinate.</summary>
internal static class AxisLimitExpansion
{
    /// <summary>Gets the limits that hold both the current limits and a value.</summary>
    /// <param name="low">The lower limit, or NaN when it has no value yet.</param>
    /// <param name="high">The upper limit, or NaN when it has no value yet.</param>
    /// <param name="value">The value to hold. A value that is not a real number changes nothing.</param>
    /// <returns>The new limits.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static ValueLimits Include(double low, double high, double value)
    {
        if (!NumericConversion.IsReal(value))
        {
            return new(low, high);
        }

        return new(
            Math.Min(double.IsNaN(low) ? value : low, value),
            Math.Max(double.IsNaN(high) ? value : high, value));
    }
}
