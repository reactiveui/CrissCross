// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <content>How <see cref="NumericConversion"/> treats dates without a time, times without a date, and the wide and half-width numbers.</content>
public sealed partial class NumericConversionTests
{
    /// <summary>The month of the sample date.</summary>
    private const int Month = 6;

    /// <summary>The day of the sample date.</summary>
    private const int Day = 15;

    /// <summary>The hour of the sample time: a quarter of a day.</summary>
    private const int SixInTheMorning = 6;

    /// <summary>The first year a date axis can show.</summary>
    private const int FirstShownYear = 100;

    /// <summary>The last year of the calendar.</summary>
    private const int LastYear = 9_999;

    /// <summary>A quarter of a day as a plot number.</summary>
    private const double Quarter = 0.25;

    /// <summary>A number with a half that rounds to the even whole number below it.</summary>
    private const double TwoAndAHalf = 2.5;

    /// <summary>The even whole number that two and a half rounds to.</summary>
    private const int Two = 2;

    /// <summary>A whole number below zero.</summary>
    private const int MinusThree = -3;

    /// <summary>The even whole number that three and a half rounds to.</summary>
    private const int Four = 4;

    /// <summary>The number the sample text holds.</summary>
    private const int Five = 5;

    /// <summary>Checks a date is the number of its first moment, and a time of day is the part of the day that has passed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToNumber_PlacesDatesAndTimes()
    {
        DateOnly date = new(Year, Month, Day);
        TimeOnly time = new(SixInTheMorning, 0);
        DateOnly firstShown = new(FirstShownYear, 1, 1);
        var midnight = new DateTime(Year, Month, Day, 0, 0, 0, DateTimeKind.Unspecified).ToOADate();
        var morning = new DateTime(Year, Month, Day, SixInTheMorning, 0, 0, DateTimeKind.Unspecified).ToOADate();

        await Assert.That(NumericConversion.ToNumber(date)).IsEqualTo(midnight);
        await Assert.That(NumericConversion.ToNumber(time)).IsEqualTo(Quarter);
        await Assert.That(NumericConversion.ToNumber(date) + NumericConversion.ToNumber(time)).IsEqualTo(morning);
        await Assert.That(NumericConversion.ToNumber(DateOnly.MinValue)).IsEqualTo(NumericConversion.ToNumber(firstShown));
    }

    /// <summary>Checks a number from a date axis gives the date and the time of day it falls on.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToDateOnlyAndToTimeOnly_ReadANumber()
    {
        var number = new DateTime(Year, Month, Day, SixInTheMorning, 0, 0, DateTimeKind.Unspecified).ToOADate();
        DateOnly date = new(Year, Month, Day);
        TimeOnly time = new(SixInTheMorning, 0);
        DateOnly firstShown = new(FirstShownYear, 1, 1);
        DateOnly lastShown = new(LastYear, 1, 1);

        await Assert.That(NumericConversion.ToDateOnly(number)).IsEqualTo(date);
        await Assert.That(NumericConversion.ToTimeOnly(number)).IsEqualTo(time);
        await Assert.That(NumericConversion.ToDateOnly(double.MaxValue)).IsEqualTo(lastShown);
        await Assert.That(NumericConversion.ToDateOnly(double.MinValue)).IsEqualTo(firstShown);
        await Assert.That(NumericConversion.ToTimeOnly(double.NaN)).IsEqualTo(TimeOnly.MinValue);
        await Assert.That(NumericConversion.ToTimeOnly(double.PositiveInfinity)).IsEqualTo(TimeOnly.MinValue);
        await Assert.That(NumericConversion.ToTimeOnly(Math.BitDecrement(1D))).IsEqualTo(TimeOnly.MaxValue);
    }

    /// <summary>Checks a negative number, which is a moment before 30 December 1899, gives the same day and time as the date axis shows.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToDateOnlyAndToTimeOnly_ReadANumberBeforeDayZero()
    {
        const double SixInTheMorningTheDayBeforeDayZero = -1.25;
        var shown = DateTime.FromOADate(SixInTheMorningTheDayBeforeDayZero);
        TimeOnly time = new(SixInTheMorning, 0);

        await Assert.That(NumericConversion.ToDateOnly(SixInTheMorningTheDayBeforeDayZero)).IsEqualTo(DateOnly.FromDateTime(shown));
        await Assert.That(NumericConversion.ToTimeOnly(SixInTheMorningTheDayBeforeDayZero)).IsEqualTo(time);
        await Assert.That(TimeOnly.FromDateTime(shown)).IsEqualTo(time);
    }

    /// <summary>Checks each of the modern types becomes a number, held as itself or as an object, and any other type is left alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GenericToDouble_ConvertsDatesAndWideNumbers()
    {
        DateOnly date = new(Year, Month, Day);
        TimeOnly time = new(SixInTheMorning, 0);
        var half = (Half)TwoAndAHalf;
        Int128 signed = MinusThree;
        UInt128 unsigned = Four;
        object boxed = date;
        var text = "5";

        await Assert.That(NumericConversion.GenericToDouble(ref date)).IsEqualTo(NumericConversion.ToNumber(date));
        await Assert.That(NumericConversion.GenericToDouble(ref time)).IsEqualTo(Quarter);
        await Assert.That(NumericConversion.GenericToDouble(ref half)).IsEqualTo(TwoAndAHalf);
        await Assert.That(NumericConversion.GenericToDouble(ref signed)).IsEqualTo(MinusThree);
        await Assert.That(NumericConversion.GenericToDouble(ref unsigned)).IsEqualTo(Four);
        await Assert.That(NumericConversion.GenericToDouble(ref boxed)).IsEqualTo(NumericConversion.ToNumber(date));
        await Assert.That(NumericConversion.GenericToDouble(ref text)).IsEqualTo(Five);
    }

    /// <summary>Checks each of the modern types is made from a number, and any other type is left to the older rules.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DoubleToGeneric_MakesDatesAndWideNumbers()
    {
        var number = new DateTime(Year, Month, Day, SixInTheMorning, 0, 0, DateTimeKind.Unspecified).ToOADate();
        DateOnly expectedDate = new(Year, Month, Day);
        TimeOnly expectedTime = new(SixInTheMorning, 0);
        Int128 expectedSigned = Two;
        UInt128 expectedUnsigned = Four;
        NumericConversion.DoubleToGeneric(number, out DateOnly date);
        NumericConversion.DoubleToGeneric(number, out TimeOnly time);
        NumericConversion.DoubleToGeneric(TwoAndAHalf, out Half half);
        NumericConversion.DoubleToGeneric(TwoAndAHalf, out Int128 signed);
        NumericConversion.DoubleToGeneric(TwoAndAHalf + 1, out UInt128 unsigned);
        NumericConversion.DoubleToGeneric(TwoAndAHalf, out int older);

        await Assert.That(date).IsEqualTo(expectedDate);
        await Assert.That(time).IsEqualTo(expectedTime);
        await Assert.That((double)half).IsEqualTo(TwoAndAHalf);
        await Assert.That(signed).IsEqualTo(expectedSigned);
        await Assert.That(unsigned).IsEqualTo(expectedUnsigned);
        await Assert.That(older).IsEqualTo(Two);
    }

    /// <summary>Checks a series of any type takes dates, and draws each at its first moment.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GenericSeries_TakeDates()
    {
        DateOnly[] days = [new(Year, Month, Day), new(Year, Month, Day + 1)];
        using Plot plot = new();
        double[] values = [0, 1];
        var limits = plot.Add.Scatter(days, values).GetAxisLimits();

        await Assert.That(limits.Left).IsEqualTo(NumericConversion.ToNumber(days[0]));
        await Assert.That(limits.Right).IsEqualTo(NumericConversion.ToNumber(days[1]));
    }

    /// <summary>Checks a number too large for a 128-bit whole number, or below zero for one without a sign, is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DoubleToGeneric_RefusesAWideNumberOutsideTheRange()
    {
        await Assert.That(static () => NumericConversion.DoubleToGeneric(double.MaxValue, out Int128 _)).Throws<OverflowException>();
        await Assert.That(static () => NumericConversion.DoubleToGeneric(-1D, out UInt128 _)).Throws<OverflowException>();
    }
}
