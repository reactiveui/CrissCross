// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="PickerTimes"/>.</summary>
public sealed class PickerTimesPropertyTests
{
    /// <summary>The number of minutes in a day.</summary>
    private const int MinutesInDay = 1440;

    /// <summary>A joined time of today is never before now.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task NotInThePastIsNeverEarlierThanNow() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, MinutesInDay - 1], Gen.Int[0, MinutesInDay - 1], Drawn.Of).Sample(static (chosen, current) =>
        {
            var now = new DateTime(2026, 3, 10, 0, 0, 0, DateTimeKind.Unspecified).AddMinutes(current);
            return PickerTimes.NotInThePast(new(now.Year, now.Month, now.Day, 0, 0, 0, now.Kind), TimeSpan.FromMinutes(chosen), now) >= now;
        })).ThrowsNothing();

    /// <summary>A limited date is inside a range that does not end before it starts.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task LimitStaysInTheRange() =>
        await Assert.That(static () => Gen.Select(Gen.Int[-100, 100], Gen.Int[-100, 100], Gen.Int[0, 100], Drawn.Of).Sample(static (date, first, length) =>
        {
            var origin = new DateTimeOffset(2026, 3, 10, 0, 0, 0, TimeSpan.Zero);
            var start = origin.AddDays(first);
            var end = start.AddDays(length);
            var limited = PickerTimes.Limit(origin.AddDays(date), start, end);
            return limited >= start && limited <= end;
        })).ThrowsNothing();
}
