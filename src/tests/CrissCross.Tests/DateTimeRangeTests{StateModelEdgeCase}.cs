// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="DateTimeRange"/>.</summary>
public sealed partial class DateTimeRangeTests
{
    /// <summary>Provides a date range maximum in hours.</summary>
    private const int MaximumRangeHours = 1;

    /// <summary>Verifies incomplete, maximum-duration, exclusive, and preset date range behavior.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task DateRanges_ProjectIncompleteInvalidAndExclusiveBoundaries()
    {
        var start = new DateTimeOffset(2026, 7, 26, 9, 0, 0, TimeSpan.Zero);
        var incomplete = new DateTimeRange(start, null);
        var tooLong = new DateTimeRange(
            start,
            start.AddHours(MaximumRangeHours + 1),
            DateTimeRangePreset.Today,
            null,
            isEndInclusive: false,
            maximumDuration: TimeSpan.FromHours(MaximumRangeHours));
        var exclusive = new DateTimeRange(start, start.AddHours(MaximumRangeHours), DateTimeRangePreset.ThisMonth, null, isEndInclusive: false);
        var defaultLabel = new DateTimeRange(start, start, DateTimeRangePreset.LastSevenDays);

        await Assert.That(incomplete.IsValid).IsFalse();
        await Assert.That(incomplete.ValidationMessage).IsEqualTo("Start and end are required.");
        await Assert.That(incomplete.DisplayText).IsEqualTo("Custom: invalid range");
        await Assert.That(tooLong.ExceedsMaximumDuration).IsTrue();
        await Assert.That(tooLong.ValidationMessage).IsEqualTo("Range exceeds the maximum allowed duration.");
        await Assert.That(tooLong.Contains(start)).IsFalse();
        await Assert.That(exclusive.IsValid).IsTrue();
        await Assert.That(exclusive.Contains(start)).IsTrue();
        await Assert.That(exclusive.Contains(exclusive.End!.Value)).IsFalse();
        await Assert.That(defaultLabel.Label).IsEqualTo("Last 7 days");
    }
}
