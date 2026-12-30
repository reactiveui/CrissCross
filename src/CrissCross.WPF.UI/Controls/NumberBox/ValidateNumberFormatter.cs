// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Formats and parses numbers using the current culture.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public class ValidateNumberFormatter : INumberFormatter, INumberParser
{
    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string FormatDouble(double? value) => NumberText.Format(value, CultureInfo.CurrentCulture);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string FormatInt(int? value) => NumberText.Format(value, CultureInfo.CurrentCulture);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string FormatUInt(uint? value) => NumberText.Format(value, CultureInfo.CurrentCulture);

    /// <summary>Parses a floating-point number using the current culture.</summary>
    /// <param name="value">The text to parse. It may be null.</param>
    /// <returns>The parsed number, or <see langword="null"/> if parsing fails.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double? ParseDouble(string? value) => NumberText.ParseDouble(value, CultureInfo.CurrentCulture);

    /// <summary>Parses a signed integer using the current culture.</summary>
    /// <param name="value">The text to parse. It may be null.</param>
    /// <returns>The parsed integer, or <see langword="null"/> if parsing fails.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int? ParseInt(string? value) => NumberText.ParseInt(value, CultureInfo.CurrentCulture);

    /// <summary>Parses an unsigned integer using the current culture.</summary>
    /// <param name="value">The text to parse. It may be null.</param>
    /// <returns>The parsed integer, or <see langword="null"/> if parsing fails.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public uint? ParseUInt(string? value) => NumberText.ParseUInt(value, CultureInfo.CurrentCulture);
}
