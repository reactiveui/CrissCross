// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using CrissCross.ControlRules;
using Microsoft.UI.Xaml.Data;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Converters;
#else
namespace CrissCross.WinUI.UI.Converters;
#endif

/// <summary>Converts offset-aware dates for WinUI calendar controls.</summary>
public sealed partial class DateTimeOffsetToDateTimeConverter : IValueConverter
{
    /// <inheritdoc />
    public object? Convert(object? value, Type targetType, object? parameter, string language) =>
        value switch
        {
            DateTimeOffset date => date.LocalDateTime,
            null => null,
            _ => DependencyProperty.UnsetValue,
        };

    /// <inheritdoc />
    public object? ConvertBack(object? value, Type targetType, object? parameter, string language) =>
        value switch
        {
            DateTime date => ToDateTimeOffset(date, TimeZoneInfo.Local),
            null => null,
            _ => DependencyProperty.UnsetValue,
        };

    /// <summary>Adds the zone's offset to a date.</summary>
    /// <param name="date">The date.</param>
    /// <param name="zone">The zone of a date that is not UTC.</param>
    /// <returns>The date with its offset, or as UTC when the offset moves it outside the supported dates.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static DateTimeOffset ToDateTimeOffset(DateTime date, TimeZoneInfo zone) =>
        LocalDateTimes.WithOffset(date, zone);
}
