// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Property tests for <see cref="ClockTicks"/>.</summary>
public sealed class ClockTicksPropertyTests
{
    /// <summary>The first year a date axis can show.</summary>
    private const int FirstYear = 100;

    /// <summary>The ticks of the first moment a date axis can show.</summary>
    private static readonly long First = new DateTime(FirstYear, 1, 1, 0, 0, 0, DateTimeKind.Unspecified).Ticks;

    /// <summary>Checks any ticks of a date an axis can show are placed where that date is, and later ticks are never placed earlier.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToAxisPosition_PlacesAnyShownDateAtItsClockTime()
    {
        var shown = Gen.Long[First, DateTime.MaxValue.AddDays(-1).Ticks];
        static void Check(Gen<long> ticks) => Gen.Select(ticks, ticks, static (one, other) => new Pair(Math.Min(one, other), Math.Max(one, other))).Sample(static input =>
        {
            var earlier = ClockTicks.ToAxisPosition(input.Earlier);
            var later = ClockTicks.ToAxisPosition(input.Later);

            // A double holds ticks this large to the nearest 128, so the date placed is the one those rounded ticks name.
            var expected = new DateTime(Convert.ToInt64((double)input.Earlier), DateTimeKind.Unspecified).ToOADate();
            return BitConverter.DoubleToInt64Bits(earlier) == BitConverter.DoubleToInt64Bits(expected) && earlier <= later;
        });

        await Assert.That(() => Check(shown)).ThrowsNothing();
    }

    /// <summary>Checks any number below the first date an axis can show, or past the end of the calendar, has no position.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToAxisPosition_OfAnyNumberOutsideTheCalendar_IsNotANumber()
    {
        var before = Gen.Double[double.MinValue, Math.BitDecrement((double)First)];
        var after = Gen.Double[(double)DateTime.MaxValue.Ticks, double.MaxValue];
        static void Check(Gen<double> outside) => outside.Sample(static ticks => double.IsNaN(ClockTicks.ToAxisPosition(ticks)));

        await Assert.That(() => Check(Gen.OneOf(before, after))).ThrowsNothing();
    }

    /// <summary>Two drawn tick counts in order.</summary>
    /// <param name="Earlier">The earlier ticks.</param>
    /// <param name="Later">The later ticks.</param>
    private readonly record struct Pair(long Earlier, long Later);
}
