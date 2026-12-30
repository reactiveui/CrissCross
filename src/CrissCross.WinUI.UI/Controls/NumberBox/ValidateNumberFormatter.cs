// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Formats and parses numbers using the current culture.</summary>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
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

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double? ParseDouble(string? value) => NumberText.ParseDouble(value, CultureInfo.CurrentCulture);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int? ParseInt(string? value) => NumberText.ParseInt(value, CultureInfo.CurrentCulture);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public uint? ParseUInt(string? value) => NumberText.ParseUInt(value, CultureInfo.CurrentCulture);
}
