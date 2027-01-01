// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Tests;

/// <summary>Property tests for <see cref="ClockTimeOffsets"/>.</summary>
public sealed class ClockTimeOffsetsPropertyTests
{
    /// <summary>The furthest a clock is set from UTC, in minutes.</summary>
    private const int FurthestOffsetMinutes = 14 * 60;

    /// <summary>Checks any clock time keeps its own reading, with the offset of its clock wherever the calendar has room for it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task At_KeepsTheClockTimeForAnyOffset()
    {
        var inputs = Gen.Select(Gen.Long[DateTime.MinValue.Ticks, DateTime.MaxValue.Ticks], Gen.Int[-FurthestOffsetMinutes, FurthestOffsetMinutes], Drawn.Of);
        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var value = new DateTime(input.First, DateTimeKind.Unspecified);
            var offset = TimeSpan.FromMinutes(input.Second);
            var universal = input.First - offset.Ticks;
            var fits = universal >= DateTime.MinValue.Ticks && universal <= DateTime.MaxValue.Ticks;

            var placed = ClockTimeOffsets.At(value, offset);
            return placed.DateTime == value && placed.Offset == (fits ? offset : TimeSpan.Zero);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
