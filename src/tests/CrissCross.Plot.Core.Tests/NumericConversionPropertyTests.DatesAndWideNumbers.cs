// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <content>The round trips of dates without a time, times without a date, and the wide and half-width numbers.</content>
public sealed partial class NumericConversionPropertyTests
{
    /// <summary>The largest whole number a <see cref="double"/> holds exactly.</summary>
    private const long LargestExact = 1L << 53;

    /// <summary>The first year a date axis shows as itself: earlier dates are shown as the start of this year.</summary>
    private const int FirstShownYear = 100;

    /// <summary>The seconds in one day.</summary>
    private const int SecondsInADay = 86_400;

    /// <summary>How far apart two numbers of the same moment may be: much less than a second.</summary>
    private const double NearlyTheSameMoment = 1e-6;

    /// <summary>The day whose number is zero. Earlier days have negative numbers.</summary>
    private static readonly DateOnly DayZero = new(1_899, 12, 30);

    /// <summary>The first date an axis shows as itself.</summary>
    private static readonly DateOnly FirstShown = new(FirstShownYear, 1, 1);

    /// <summary>Checks any date an axis can show comes back from its number.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dates_ComeBackFromTheirNumbers()
    {
        var checks = PropertyCheck.Holds(Gen.Int[FirstShown.DayNumber, DateOnly.MaxValue.DayNumber].Select(DateOnly.FromDayNumber), static date =>
        {
            var number = NumericConversion.GenericToDouble(ref date);
            NumericConversion.DoubleToGeneric(number, out DateOnly back);
            return back == date && ExactComparison.AreSameValue(number, NumericConversion.ToNumber(date));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks any time of day comes back from its number to within a millisecond, and its number is a part of one day.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Times_ComeBackFromTheirNumbers()
    {
        var checks = PropertyCheck.Holds(Gen.Long[0, TimeSpan.TicksPerDay - 1].Select(static ticks => new TimeOnly(ticks)), static time =>
        {
            var number = NumericConversion.GenericToDouble(ref time);
            NumericConversion.DoubleToGeneric(number, out TimeOnly back);
            return number is >= 0 and < 1 && Math.Abs(back.Ticks - time.Ticks) < TimeSpan.TicksPerMillisecond;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the number of a date and a time gives both back, and that any number at all gives a time inside the day.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToDateOnlyAndToTimeOnly_TakeApartTheNumberOfADateAndATime()
    {
        var days = Gen.Int[FirstShown.DayNumber, DateOnly.MaxValue.DayNumber].Select(DateOnly.FromDayNumber);
        var seconds = Gen.Int[0, SecondsInADay - 1];
        var checks = PropertyCheck.Holds(Gen.Select(days, seconds, Gen.Double, Drawn.Of), static input =>
        {
            var time = new TimeOnly(input.Second * TimeSpan.TicksPerSecond);
            var number = NumericConversion.ToNumber(input.First.ToDateTimeOffset(time));

            // Days before day zero have negative numbers that count the other way, so the two numbers only add up from day zero on.
            var sum = NumericConversion.ToNumber(input.First) + NumericConversion.ToNumber(time);
            var anyTime = NumericConversion.ToTimeOnly(input.Third);
            return NumericConversion.ToDateOnly(NumericConversion.ToNumber(input.First)) == input.First
                && NumericConversion.ToTimeOnly(NumericConversion.ToNumber(time)) == time
                && NumericConversion.ToDateOnly(number) == input.First
                && Math.Abs(NumericConversion.ToTimeOnly(number).Ticks - time.Ticks) < TimeSpan.TicksPerSecond
                && (input.First < DayZero || Math.Abs(sum - number) < NearlyTheSameMoment)
                && anyTime.Ticks is >= 0 and < TimeSpan.TicksPerDay
                && (double.IsFinite(input.Third) || anyTime == TimeOnly.MinValue);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks any whole number a double holds exactly comes back as a 128-bit number, with and without a sign.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WholeNumbers_ComeBackFromTheirNumbers()
    {
        var checks = PropertyCheck.Holds(Gen.Long[-LargestExact, LargestExact], static value =>
        {
            Int128 signed = value;
            var unsigned = (UInt128)Math.Abs(value);
            NumericConversion.DoubleToGeneric(NumericConversion.GenericToDouble(ref signed), out Int128 signedBack);
            NumericConversion.DoubleToGeneric(NumericConversion.GenericToDouble(ref unsigned), out UInt128 unsignedBack);
            return signedBack == signed && unsignedBack == unsigned;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks any half precision number that is a number comes back as it was.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HalfPrecisionNumbers_ComeBackFromTheirNumbers()
    {
        var checks = PropertyCheck.Holds(Gen.UShort.Select(BitConverter.UInt16BitsToHalf).Where(static half => !Half.IsNaN(half)), static half =>
        {
            NumericConversion.DoubleToGeneric(NumericConversion.GenericToDouble(ref half), out Half back);
            return back == half;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
