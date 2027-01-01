// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Tests for <see cref="ClockTicks"/>.</summary>
public sealed class ClockTicksTests
{
    /// <summary>The first year a date axis can show.</summary>
    private const int FirstYear = 100;

    /// <summary>The year of the sample clock time.</summary>
    private const int Year = 2024;

    /// <summary>The month of the sample clock time.</summary>
    private const int Month = 6;

    /// <summary>The hour of the sample clock time.</summary>
    private const int Hour = 18;

    /// <summary>Checks the ticks of a clock time become the position of that clock time on a date axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToAxisPosition_PlacesTicksAtTheirClockTime()
    {
        DateTime time = new(Year, Month, 1, Hour, 0, 0, DateTimeKind.Unspecified);

        var position = ClockTicks.ToAxisPosition(time.Ticks);

        await Assert.That(BitConverter.DoubleToInt64Bits(position)).IsEqualTo(BitConverter.DoubleToInt64Bits(time.ToOADate()));
    }

    /// <summary>Checks the first tick a date axis can show is placed, and the tick before it is not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToAxisPosition_StartsAtTheFirstYearAnAxisShows()
    {
        DateTime first = new(FirstYear, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);

        await Assert.That(BitConverter.DoubleToInt64Bits(ClockTicks.ToAxisPosition(first.Ticks)))
            .IsEqualTo(BitConverter.DoubleToInt64Bits(first.ToOADate()));
        await Assert.That(double.IsNaN(ClockTicks.ToAxisPosition(Math.BitDecrement((double)first.Ticks)))).IsTrue();
    }

    /// <summary>Checks a number that is not the ticks of a date an axis can show has no position.</summary>
    /// <param name="ticks">The number.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0D)]
    [Arguments(-1D)]
    [Arguments(double.NaN)]
    [Arguments(double.PositiveInfinity)]
    [Arguments(double.NegativeInfinity)]
    [Arguments(double.MaxValue)]
    public async Task ToAxisPosition_OfANumberThatIsNoDate_IsNotANumber(double ticks) =>
        await Assert.That(double.IsNaN(ClockTicks.ToAxisPosition(ticks))).IsTrue();

    /// <summary>Checks the ticks of the last moment of the calendar, which a double rounds up past it, have no position.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToAxisPosition_OfTheLastMoment_IsNotANumber() =>
        await Assert.That(double.IsNaN(ClockTicks.ToAxisPosition(DateTime.MaxValue.Ticks))).IsTrue();
}
