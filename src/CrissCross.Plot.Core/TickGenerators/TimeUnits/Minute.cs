// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.TickGenerators.TimeUnits;

/// <summary>Represents a minute time unit.</summary>
[System.Diagnostics.DebuggerDisplay("Minute: {Divisors}")]
public class Minute : ITimeUnit
{
    /// <inheritdoc/>
    public IReadOnlyList<int> Divisors => StandardDivisors.Sexagesimal;

    /// <inheritdoc/>
    public TimeSpan MinSize => TimeSpan.FromMinutes(1);

    /// <inheritdoc/>
    public DateTimeOffset Snap(DateTimeOffset dateTime) => new(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, dateTime.Minute, 0, dateTime.Offset);

    /// <inheritdoc/>
    public string GetDateTimeFormatString() => $"{CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern}\n{CultureInfo.CurrentCulture.DateTimeFormat.ShortTimePattern}";

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DateTimeOffset Next(DateTimeOffset dateTime, int increment) => dateTime.AddMinutes(increment);
}
