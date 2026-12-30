// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Data;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Converters;
#else
namespace CrissCross.WPF.UI.Converters;
#endif

/// <summary>Converts offset-aware dates for WPF calendar controls.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public sealed class DateTimeOffsetToDateTimeConverter : IValueConverter
{
    /// <inheritdoc />
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value switch
        {
            DateTimeOffset date => date.LocalDateTime,
            null => null,
            _ => Binding.DoNothing,
        };

    /// <inheritdoc />
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value switch
        {
            DateTime date => ToDateTimeOffset(date, TimeZoneInfo.Local),
            null => null,
            _ => Binding.DoNothing,
        };

    /// <summary>Gives a picked date the offset of a time zone.</summary>
    /// <param name="date">The date. A UTC date keeps a zero offset.</param>
    /// <param name="zone">The time zone of any date that is not UTC.</param>
    /// <returns>
    /// The date with its offset. A date so close to the first or last representable instant that the offset
    /// would pass it gets a zero offset instead.
    /// </returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static DateTimeOffset ToDateTimeOffset(DateTime date, TimeZoneInfo zone) =>
        LocalDateTimes.WithOffset(date, zone);
}
