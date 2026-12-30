// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace CrissCross.Plot;

/// <summary>The rule that gives a clock time the offset of its clock.</summary>
internal static class ClockTimeOffsets
{
    /// <summary>Gets a clock time as a date at an offset from UTC.</summary>
    /// <param name="value">The clock time.</param>
    /// <param name="offset">The offset of the clock from UTC.</param>
    /// <returns>The date. A clock time that the offset would move outside the range of dates is taken as UTC.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static DateTimeOffset At(DateTime value, TimeSpan offset)
    {
        var universal = value.Ticks - offset.Ticks;
        return universal >= DateTime.MinValue.Ticks && universal <= DateTime.MaxValue.Ticks
            ? new(value, offset)
            : new(DateTime.SpecifyKind(value, DateTimeKind.Unspecified), TimeSpan.Zero);
    }
}
