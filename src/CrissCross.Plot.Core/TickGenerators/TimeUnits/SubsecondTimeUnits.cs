// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Globalization;
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.TickGenerators.TimeUnits;

/// <summary>Snaps and formats the time units that are shorter than a second.</summary>
internal static class SubsecondTimeUnits
{
    /// <summary>Snaps a time down to a whole number of units within its second.</summary>
    /// <param name="dateTime">The time.</param>
    /// <param name="unitMilliseconds">The length of the unit in milliseconds.</param>
    /// <returns>The snapped time.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static DateTimeOffset Snap(DateTimeOffset dateTime, int unitMilliseconds)
    {
        var snappedMilliseconds = (dateTime.Millisecond / unitMilliseconds) * unitMilliseconds;
        return new(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, dateTime.Minute, dateTime.Second, snappedMilliseconds, dateTime.Offset);
    }

    /// <summary>Gets the label format of the current culture, with a date line and a time line that shows part of a second.</summary>
    /// <param name="fraction">The format of the part of a second, such as <c>ff</c>.</param>
    /// <returns>The format string.</returns>
    internal static string GetFormatString(string fraction)
    {
        var hourSpecifier = CultureInfo.CurrentCulture.DateTimeFormat.LongTimePattern.Contains('H') ? "HH" : "hh";

        // TODO: This assumes colons as the separators; some French-language locales use 12h30 rather than 12:30.
        return $"{CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern}\n{hourSpecifier}:mm:ss.{fraction}";
    }
}
