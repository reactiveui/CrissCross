// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Tests;

/// <summary>Tests for <see cref="ClockTimeOffsets"/>.</summary>
public sealed class ClockTimeOffsetsTests
{
    /// <summary>The furthest a clock is set from UTC, in hours.</summary>
    private const int FurthestOffsetHours = 14;

    /// <summary>The year of the sample clock time.</summary>
    private const int Year = 2024;

    /// <summary>The month of the sample clock time.</summary>
    private const int Month = 6;

    /// <summary>
    /// Checks a clock time keeps the offset of its clock where the date fits the calendar, and is taken as UTC where
    /// the offset would move it past either end.
    /// </summary>
    /// <param name="hours">The offset of the clock from UTC, in hours.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(FurthestOffsetHours)]
    [Arguments(-FurthestOffsetHours)]
    public async Task At_KeepsTheOffsetWhereTheDateFits(int hours)
    {
        var offset = TimeSpan.FromHours(hours);
        DateTime middle = new(Year, Month, 1, 0, 0, 0, DateTimeKind.Unspecified);

        var kept = ClockTimeOffsets.At(middle, offset);
        var first = ClockTimeOffsets.At(DateTime.MinValue, offset);
        var last = ClockTimeOffsets.At(DateTime.MaxValue, offset);

        await Assert.That(kept.DateTime).IsEqualTo(middle);
        await Assert.That(kept.Offset).IsEqualTo(offset);
        await Assert.That(first.DateTime).IsEqualTo(DateTime.MinValue);
        await Assert.That(first.Offset).IsEqualTo(hours > 0 ? TimeSpan.Zero : offset);
        await Assert.That(last.DateTime).IsEqualTo(DateTime.MaxValue);
        await Assert.That(last.Offset).IsEqualTo(hours < 0 ? TimeSpan.Zero : offset);
    }
}
