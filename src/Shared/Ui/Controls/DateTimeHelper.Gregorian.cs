// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Calculates and formats dates using the Gregorian calendar.</summary>
#if CRISSCROSS_WINUI
internal static partial class DateTimeHelper
#else
internal static class DateTimeHelper
#endif
{
    /// <summary>Finds Gregorian date formatting for the current culture.</summary>
    /// <returns>The formatting information for the current culture, or the invariant fallback.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static DateTimeFormatInfo GetCurrentDateFormat() => GetDateFormat(CultureInfo.CurrentCulture);

    /// <summary>Finds date formatting that uses a Gregorian calendar.</summary>
    /// <param name="culture">The preferred culture. Its default or optional calendars determine whether it can be used.</param>
    /// <returns>The culture's Gregorian format, or the invariant format when that culture offers no Gregorian calendar.</returns>
    internal static DateTimeFormatInfo GetDateFormat(CultureInfo culture)
    {
        if (culture.Calendar is GregorianCalendar)
        {
            return culture.DateTimeFormat;
        }

        var calendar = FindGregorianCalendar(culture.OptionalCalendars);
        var formatCulture = calendar is null ? CultureInfo.InvariantCulture : culture;
        var format = ((CultureInfo)formatCulture.Clone()).DateTimeFormat;
        format.Calendar = calendar ?? new GregorianCalendar();
        return format;
    }

    /// <summary>Finds the best Gregorian calendar in a list.</summary>
    /// <param name="calendars">The calendars that a culture supports.</param>
    /// <returns>The first localized Gregorian calendar, else the first Gregorian calendar, else <see langword="null"/>.</returns>
    internal static GregorianCalendar? FindGregorianCalendar(System.Globalization.Calendar[] calendars)
    {
        foreach (var calendar in calendars)
        {
            if (calendar is GregorianCalendar { CalendarType: GregorianCalendarTypes.Localized } localized)
            {
                return localized;
            }
        }

        foreach (var calendar in calendars)
        {
            if (calendar is GregorianCalendar gregorian)
            {
                return gregorian;
            }
        }

        return null;
    }
}
