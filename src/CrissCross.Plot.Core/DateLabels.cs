// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;

namespace CrissCross.Plot;

/// <summary>Writes dates as labels in the current culture.</summary>
/// <remarks>
/// Some calendars cover only a span of years, such as the Um Al Qura calendar of <c>ar-SA</c> on Windows and macOS.
/// A date outside that span is written in the Gregorian calendar of the same culture instead of throwing, because an
/// axis can be moved to any date.
/// </remarks>
public static class DateLabels
{
    /// <summary>The Gregorian format of each culture that has been asked for a date its calendar cannot hold.</summary>
    private static readonly ConditionalWeakTable<CultureInfo, DateTimeFormatInfo> _gregorian = new();

    /// <summary>Writes the clock time of a date in the current culture.</summary>
    /// <param name="value">The date.</param>
    /// <param name="format">The date format.</param>
    /// <returns>The label.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string Format(DateTimeOffset value, string format) =>
        value.ToString(format, FormatFor(value.DateTime, CultureInfo.CurrentCulture));

    /// <summary>Writes a label of an axis whose ticks start Gregorian months and years.</summary>
    /// <param name="value">The date.</param>
    /// <param name="format">The date format.</param>
    /// <returns>
    /// The label in the current culture. A culture whose calendar has months of its own, such as a Hijri or Persian
    /// one, writes it in its Gregorian calendar, so the label names the month the tick starts.
    /// </returns>
    internal static string FormatGregorianPeriod(DateTimeOffset value, string format)
    {
        var culture = CultureInfo.CurrentCulture;
        var sharesMonths = culture.DateTimeFormat.Calendar
            is GregorianCalendar or ThaiBuddhistCalendar or JapaneseCalendar or KoreanCalendar or TaiwanCalendar;
        return value.ToString(format, sharesMonths ? FormatFor(value.DateTime, culture) : _gregorian.GetValue(culture, InGregorian));
    }

    /// <summary>Gets the date format of a culture that can write a date.</summary>
    /// <param name="value">The date.</param>
    /// <param name="culture">The culture.</param>
    /// <returns>The format of the culture, or its Gregorian form when its calendar cannot hold the date.</returns>
    internal static DateTimeFormatInfo FormatFor(DateTime value, CultureInfo culture)
    {
        var format = culture.DateTimeFormat;
        var calendar = format.Calendar;
        return value >= calendar.MinSupportedDateTime && value <= calendar.MaxSupportedDateTime
            ? format
            : _gregorian.GetValue(culture, InGregorian);
    }

    /// <summary>Copies the date format of a culture onto the Gregorian calendar.</summary>
    /// <param name="culture">The culture.</param>
    /// <returns>The copy, or the invariant format when the culture offers no Gregorian calendar.</returns>
    private static DateTimeFormatInfo InGregorian(CultureInfo culture)
    {
        foreach (var calendar in culture.OptionalCalendars)
        {
            if (calendar is not GregorianCalendar)
            {
                continue;
            }

            var format = (DateTimeFormatInfo)culture.DateTimeFormat.Clone();
            format.Calendar = calendar;
            return format;
        }

        return DateTimeFormatInfo.InvariantInfo;
    }
}
