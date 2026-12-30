// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <c>DateTimeRange</c>.</summary>
public sealed partial class DateTimeRangeTests
{
    /// <summary>Provides the review category and step key.</summary>
    private const string ReviewKey = "review";

    /// <summary>Provides the expected count for single-item assertions.</summary>
    private const int ExpectedSingleCount = 1;

    /// <summary>Provides a count used for date ranges and result summaries.</summary>
    private const int ExpectedTwoCount = 2;

    /// <summary>Provides the duration used by range-boundary scenarios.</summary>
    private const int RangeDurationHours = 2;

    /// <summary>Provides an undefined preset for fallback-label behavior.</summary>
    private const int UndefinedPresetValue = 999;

    /// <summary>Verifies date range projections for reversed ranges and inclusive/exclusive boundaries.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task DateRanges_ProjectReversedAndBoundaryContainmentStates()
    {
        var start = new DateTimeOffset(2026, 9, 6, 8, 0, 0, TimeSpan.Zero);
        var end = start.AddHours(ExpectedTwoCount);
        var reversed = new DateTimeRange(start: end, end: start, DateTimeRangePreset.Custom, ReviewKey);
        var inclusive = new DateTimeRange(
            start,
            end,
            DateTimeRangePreset.Today,
            null,
            true,
            TimeSpan.FromHours(ExpectedTwoCount));
        var exclusive = new DateTimeRange(start, end, DateTimeRangePreset.Yesterday, null, false, null);

        await Assert.That(reversed.HasValue).IsTrue();
        await Assert.That(reversed.IsReversed).IsTrue();
        await Assert.That(reversed.ExceedsMaximumDuration).IsFalse();
        await Assert.That(reversed.Duration).IsEqualTo(TimeSpan.Zero);
        await Assert.That(reversed.ValidationMessage).IsEqualTo("Start must be before or equal to end.");
        await Assert.That(reversed.DisplayText).IsEqualTo("review: invalid range");
        await Assert.That(inclusive.Contains(end)).IsTrue();
        await Assert.That(exclusive.Contains(start.AddTicks(-ExpectedSingleCount))).IsFalse();
        await Assert.That(exclusive.Contains(end)).IsFalse();
    }

    /// <summary>Verifies range validity, endpoint inclusivity, labels, and maximum duration validation.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task DateTimeRange_BoundariesAndValidation_ProjectAllUserFacingStates()
    {
        var start = new DateTimeOffset(2026, 7, 26, 8, 0, 0, TimeSpan.Zero);
        var end = start.AddHours(RangeDurationHours);
        var incomplete = new DateTimeRange(start, null);
        var exceeded = new DateTimeRange(start, end, DateTimeRangePreset.Today, null, true, TimeSpan.FromHours(1));
        var exclusive = new DateTimeRange(start, end, DateTimeRangePreset.Today, null, false, null);
        var custom = new DateTimeRange(start, end, (DateTimeRangePreset)UndefinedPresetValue, "Custom report", true, null);

        await Assert.That(incomplete.ValidationMessage).IsEqualTo("Start and end are required.");
        await Assert.That(exceeded.ValidationMessage).IsEqualTo("Range exceeds the maximum allowed duration.");
        await Assert.That(exceeded.DisplayText).IsEqualTo("Today: invalid range");
        await Assert.That(exclusive.Contains(start)).IsTrue();
        await Assert.That(exclusive.Contains(end)).IsFalse();
        await Assert.That(custom.DisplayText).IsEqualTo("Custom report: 2026-07-26 08:00 - 2026-07-26 10:00");
    }

    /// <summary>Checks a preset supplies the label.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PresetWithoutALabel_IsNamedAfterThePreset()
    {
        var yesterdayRange = new DateTimeRange(null, null, DateTimeRangePreset.Yesterday);
        await Assert.That(yesterdayRange.Label).IsEqualTo("Yesterday");
    }

    /// <summary>Checks reversed and inclusive ranges.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReversedAndInclusiveRanges_DecideContainment()
    {
        var start = new DateTimeOffset(2026, 7, 26, 8, 0, 0, TimeSpan.Zero);
        var end = start.AddHours(RangeDurationHours);
        var reversed = new DateTimeRange(start: end, end: start);
        var inclusive = new DateTimeRange(start, end, DateTimeRangePreset.Custom, null, true, null);
        await Assert.That(reversed.ValidationMessage).IsEqualTo("Start must be before or equal to end.");
        await Assert.That(reversed.Contains(start)).IsFalse();
        await Assert.That(inclusive.Contains(end)).IsTrue();
    }
}
