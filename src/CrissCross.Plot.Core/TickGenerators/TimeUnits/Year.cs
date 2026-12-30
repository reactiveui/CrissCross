// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.TickGenerators.TimeUnits;

/// <summary>Represents a year time unit.</summary>
[System.Diagnostics.DebuggerDisplay("Year: {Divisors}")]
public class Year : ITimeUnit
{
    /// <inheritdoc/>
    public IReadOnlyList<int> Divisors => StandardDivisors.Years;

    /// <inheritdoc/>
    public TimeSpan MinSize => TimeSpan.FromDays(TimeUnitConstants.ApproximateDaysPerYear);

    /// <inheritdoc/>
    public DateTimeOffset Snap(DateTimeOffset dateTime) => new(dateTime.Year, 1, 1, 0, 0, 0, dateTime.Offset);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string GetDateTimeFormatString() => "yyyy";

    /// <inheritdoc/>
    public DateTimeOffset Next(DateTimeOffset dateTime, int increment) => dateTime.Year + increment < TimeUnitConstants.MinimumSupportedYear
        ? new DateTimeOffset(TimeUnitConstants.MinimumSupportedYear, 1, 1, 0, 0, 0, dateTime.Offset)
        : dateTime.AddYears(increment);
}
