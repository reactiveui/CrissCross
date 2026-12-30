// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.TickGenerators.TimeUnits;

/// <summary>Represents a centisecond time unit.</summary>
[System.Diagnostics.DebuggerDisplay("Centisecond: {Divisors}")]
public class Centisecond : ITimeUnit
{
    /// <inheritdoc/>
    public IReadOnlyList<int> Divisors => StandardDivisors.Decimal;

    /// <inheritdoc/>
    public TimeSpan MinSize => TimeSpan.FromMilliseconds(TimeUnitConstants.MillisecondsPerCentisecond);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DateTimeOffset Snap(DateTimeOffset dateTime) => SubsecondTimeUnits.Snap(dateTime, TimeUnitConstants.MillisecondsPerCentisecond);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string GetDateTimeFormatString() => SubsecondTimeUnits.GetFormatString("ff");

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DateTimeOffset Next(DateTimeOffset dateTime, int increment) => dateTime.AddMilliseconds(increment * TimeUnitConstants.MillisecondsPerCentisecond);
}
