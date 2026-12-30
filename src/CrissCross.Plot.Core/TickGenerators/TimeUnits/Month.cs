// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.TickGenerators.TimeUnits;

/// <summary>Represents a month time unit.</summary>
[System.Diagnostics.DebuggerDisplay("Month: {Divisors}")]
public class Month : ITimeUnit
{
    /// <inheritdoc/>
    public IReadOnlyList<int> Divisors => StandardDivisors.Months;

    /// <inheritdoc/>
    public TimeSpan MinSize => TimeSpan.FromDays(TimeUnitConstants.ApproximateDaysPerMonth);

    /// <inheritdoc/>
    public DateTimeOffset Snap(DateTimeOffset dateTime) => new(dateTime.Year, dateTime.Month, 1, 0, 0, 0, dateTime.Offset);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string GetDateTimeFormatString() => "d";

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DateTimeOffset Next(DateTimeOffset dateTime, int increment) => dateTime.AddMonths(increment);
}
