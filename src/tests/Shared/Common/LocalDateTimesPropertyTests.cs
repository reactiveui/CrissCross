// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="LocalDateTimes"/>.</summary>
public sealed class LocalDateTimesPropertyTests
{
    /// <summary>The furthest a zone is from UTC, in hours.</summary>
    private const int FurthestHours = 14;

    /// <summary>Checks the date and time read the same after the offset is added.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WithOffset_KeepsTheDateAndTime() =>
        await Assert.That(static () => Gen.Select(Gen.DateTime, Gen.Int[-FurthestHours, FurthestHours], Drawn.Of).Sample(
            static (date, hours) =>
            {
                var zone = TimeZoneInfo.CreateCustomTimeZone("zone", TimeSpan.FromHours(hours), "zone", "zone");
                return LocalDateTimes.WithOffset(date, zone).DateTime.Ticks == date.Ticks;
            })).ThrowsNothing();
}
