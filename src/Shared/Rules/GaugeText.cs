// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Globalization;

namespace CrissCross.ControlRules;

/// <summary>Writes the numbers a gauge shows.</summary>
internal static class GaugeText
{
    /// <summary>The largest number of decimal places that a format accepts.</summary>
    private const int MaximumDecimals = 99;

    /// <summary>Writes the reading of a gauge.</summary>
    /// <param name="value">The reading.</param>
    /// <param name="decimals">The number of decimal places. A count below zero stands for none.</param>
    /// <param name="culture">The culture that supplies the decimal separator.</param>
    /// <returns>The text.</returns>
    internal static string Reading(double value, int decimals, CultureInfo culture)
    {
        var places = Math.Max(0, Math.Min(decimals, MaximumDecimals));
        return value.ToString($"F{places}", culture);
    }
}
