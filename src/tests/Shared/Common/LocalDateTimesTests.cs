// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="LocalDateTimes"/>.</summary>
public sealed class LocalDateTimesTests
{
    /// <summary>A zone two hours ahead of UTC.</summary>
    private static readonly TimeZoneInfo Ahead = TimeZoneInfo.CreateCustomTimeZone("ahead", TimeSpan.FromHours(2), "ahead", "ahead");

    /// <summary>Checks a local value takes the offset of the zone and a UTC value does not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WithOffset_TakesTheOffsetOfTheZoneUnlessTheValueIsUtc()
    {
        var local = new DateTime(2000, 6, 1, 12, 0, 0, DateTimeKind.Unspecified);

        await Assert.That(LocalDateTimes.WithOffset(local, Ahead).Offset).IsEqualTo(Ahead.BaseUtcOffset);
        await Assert.That(LocalDateTimes.WithOffset(DateTime.SpecifyKind(local, DateTimeKind.Utc), Ahead).Offset).IsEqualTo(TimeSpan.Zero);
    }

    /// <summary>Checks the earliest date, which no positive offset fits, keeps a zero offset.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WithOffset_OutsideTheRange_HasNoOffset() =>
        await Assert.That(LocalDateTimes.WithOffset(DateTime.MinValue, Ahead).Offset).IsEqualTo(TimeSpan.Zero);
}
