// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="DateTimeRange"/>.</summary>
public partial class DateTimeRangeTests
{
    /// <summary>Provides the manual choice label.</summary>
    private const string ManualLabel = "Manual";

    /// <summary>Provides the reversed range hour offset.</summary>
    private const int ReversedRangeHourOffset = -2;

    /// <summary>Verifies that a custom range ending before it starts is invalid and reports zero duration.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task DateTimeRange_ReversedCustomRange_IsInvalidAndReportsDuration()
    {
        var start = new DateTimeOffset(2026, 5, 13, 12, 0, 0, TimeSpan.Zero);
        var end = start.AddHours(ReversedRangeHourOffset);
        var range = new DateTimeRange(start, end, DateTimeRangePreset.Custom, ManualLabel);

        await Assert.That(range.IsValid).IsFalse();
        await Assert.That(range.HasValue).IsTrue();
        await Assert.That(range.Duration).IsEqualTo(TimeSpan.Zero);
        await Assert.That(range.ValidationMessage).IsEqualTo("Start must be before or equal to end.");
        await Assert.That(range.DisplayText).IsEqualTo("Manual: invalid range");
    }
}
