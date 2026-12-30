// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.TickGenerators.TimeUnits;

/// <summary>Represents a day time unit.</summary>
[System.Diagnostics.DebuggerDisplay("Day: {Divisors}")]
public class Day : ITimeUnit
{
    /// <inheritdoc/>
    public IReadOnlyList<int> Divisors => StandardDivisors.Days;

    /// <inheritdoc/>
    public TimeSpan MinSize => TimeSpan.FromDays(1);

    /// <inheritdoc/>
    public DateTimeOffset Snap(DateTimeOffset dateTime) => new(dateTime.Year, dateTime.Month, dateTime.Day, 0, 0, 0, dateTime.Offset);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string GetDateTimeFormatString() => "d";

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DateTimeOffset Next(DateTimeOffset dateTime, int increment) => dateTime.AddDays(increment);
}
