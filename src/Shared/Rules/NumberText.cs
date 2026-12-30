// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace CrissCross.ControlRules;

/// <summary>Holds how the number boxes write and read numbers.</summary>
internal static class NumberText
{
    /// <summary>The general number format.</summary>
    private const string GeneralFormat = "G";

    /// <summary>Writes a number.</summary>
    /// <typeparam name="T">The number type.</typeparam>
    /// <param name="value">The number.</param>
    /// <param name="provider">The culture that supplies the separators.</param>
    /// <returns>The text, or an empty string without a number.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string Format<T>(T? value, IFormatProvider provider)
        where T : struct, IFormattable =>
        value?.ToString(GeneralFormat, provider) ?? string.Empty;

    /// <summary>Reads a floating-point number that may have group separators.</summary>
    /// <param name="value">The text.</param>
    /// <param name="provider">The culture of the text.</param>
    /// <returns>The number, or null when the text is not one.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double? ParseDouble(string? value, IFormatProvider provider) =>
        double.TryParse(value, NumberStyles.Float | NumberStyles.AllowThousands, provider, out var number) ? number : null;

    /// <summary>Reads a signed whole number.</summary>
    /// <param name="value">The text.</param>
    /// <param name="provider">The culture of the text.</param>
    /// <returns>The number, or null when the text is not one.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int? ParseInt(string? value, IFormatProvider provider) =>
        int.TryParse(value, NumberStyles.Integer, provider, out var number) ? number : null;

    /// <summary>Reads a whole number that is not negative.</summary>
    /// <param name="value">The text.</param>
    /// <param name="provider">The culture of the text.</param>
    /// <returns>The number, or null when the text is not one.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static uint? ParseUInt(string? value, IFormatProvider provider) =>
        uint.TryParse(value, NumberStyles.Integer, provider, out var number) ? number : null;
}
