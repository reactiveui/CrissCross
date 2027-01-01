// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Linq.Expressions;
using CsCheck;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Property tests for where the dates given to the chart API land on the date axis.</summary>
public sealed class PlotSeriesDataPropertyTests
{
    /// <summary>The name of every series made here.</summary>
    private const string SeriesName = "series";

    /// <summary>The first year the date axis can draw.</summary>
    private const int FirstYear = 100;

    /// <summary>The largest whole hour offset a date can carry.</summary>
    private const int LargestOffsetHours = 14;

    /// <summary>Clock times of every kind, well inside the range every time zone can convert.</summary>
    private static readonly Gen<DateTime> ClockTimes = Gen.Select(
        Gen.Long[new DateTime(FirstYear, 1, 1, 0, 0, 0, DateTimeKind.Unspecified).Ticks, DateTime.MaxValue.AddDays(-1).Ticks],
        Gen.Int[(int)DateTimeKind.Unspecified, (int)DateTimeKind.Local],
        static (ticks, kind) => new DateTime(ticks, (DateTimeKind)kind));

    /// <summary>Clock times, each with a whole hour offset to carry.</summary>
    private static readonly Gen<OffsetTime> OffsetTimes = Gen.Select(
        ClockTimes,
        Gen.Int[-LargestOffsetHours, LargestOffsetHours],
        static (time, hours) => new OffsetTime(time, hours));

    /// <summary>Dates the date axis can draw as themselves.</summary>
    private static readonly Gen<DateOnly> Dates =
        Gen.Int[new DateOnly(FirstYear, 1, 1).DayNumber, DateOnly.MaxValue.DayNumber].Select(DateOnly.FromDayNumber);

    /// <summary>Checks a date lands at its first moment, and missing dates are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DateTime_WithDates_DrawsAtTheStartOfEachDate()
    {
        static void Check() => Dates.Array.Sample(static dates =>
            IsAtClockTimes(
                PlotSeriesData.DateTime(SeriesName, 0, dates, new double[dates.Length]),
                Array.ConvertAll(dates, static date => date.ToDateTime(TimeOnly.MinValue))));

        await Assert.That(Check).ThrowsNothing();
        await Assert.That(static () => PlotSeriesData.DateTime(SeriesName, 0, (IReadOnlyList<DateOnly>)null!, []))
            .Throws<ArgumentNullException>();
    }

    /// <summary>Checks a clock time lands at the position version 6 drew it at.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DateTime_WithClockTimes_DrawsAtTheClockTime()
    {
        static void Check() => ClockTimes.Array.Sample(static times =>
            IsAtClockTimes(PlotSeriesData.DateTime(SeriesName, 0, times, new double[times.Length]), times));

        await Assert.That(Check).ThrowsNothing();
    }

    /// <summary>Checks a date with an offset lands at its clock time.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DateTime_WithOffsetDates_IgnoresTheOffset()
    {
        static void Check() => OffsetTimes.Array.Sample(static dates =>
        {
            var times = new DateTime[dates.Length];
            var offsets = new DateTimeOffset[dates.Length];
            for (var i = 0; i < dates.Length; i++)
            {
                times[i] = DateTime.SpecifyKind(dates[i].Time, DateTimeKind.Unspecified);
                offsets[i] = new(times[i], TimeSpan.FromHours(dates[i].Hours));
            }

            return IsAtClockTimes(PlotSeriesData.DateTime(SeriesName, 0, offsets, new double[offsets.Length]), times);
        });

        await Assert.That(Check).ThrowsNothing();
    }

    /// <summary>Checks a live point made from a clock time lands at that time.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FromDateTimeLive_WithClockTimes_DrawsAtTheClockTime()
    {
        static Task Check() => ClockTimes.SampleAsync(static async time =>
        {
            TimestampedValue point = new(time, 1);
            var source = ReactivePlotSource.FromDateTimeLive(
                new(SeriesName, 0),
                Observable.Return(point),
                PlotType.Signal);
            var update = await source.Updates.FirstAsync();

            await Assert.That(update.X[0]).IsEqualTo(time.ToOADate());
        });

        await Assert.That(Check).ThrowsNothing();
    }

    /// <summary>Checks missing dates are refused by both forms.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DateTime_WithoutDates_IsRefused()
    {
        await Assert.That(static () => PlotSeriesData.DateTime(SeriesName, 0, (IReadOnlyList<DateTime>)null!, []))
            .Throws<ArgumentNullException>();
        await Assert.That(static () => PlotSeriesData.DateTime(SeriesName, 0, (IReadOnlyList<DateTimeOffset>)null!, []))
            .Throws<ArgumentNullException>();
    }

    /// <summary>Checks untyped empty timestamps compile and give an empty series.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DateTime_WithAnEmptyLiteral_GivesAnEmptySeries()
    {
        var series = PlotSeriesData.DateTime(SeriesName, 0, [], []);

        await Assert.That(series.X.Count).IsEqualTo(0);
    }

    /// <summary>Checks an untyped null binds to the form that takes clock times.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DateTime_WithANullLiteral_BindsToClockTimes()
    {
        Expression<Func<PlotSeriesData>> call = static () => PlotSeriesData.DateTime(SeriesName, 0, null!, null!);
        var timestamps = ((MethodCallExpression)call.Body).Arguments[2];

        await Assert.That(timestamps.Type == typeof(IReadOnlyList<DateTime>)).IsTrue();
    }

    /// <summary>Checks the first and last clock times in a collection expression draw in every time zone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DateTime_WithACollectionOfTheExtremeClockTimes_DrawsThem()
    {
        var series = PlotSeriesData.DateTime(SeriesName, 0, [DateTime.MinValue, DateTime.MaxValue], [0, 0]);

        await Assert.That(IsAtClockTimes(series, [DateTime.MinValue, DateTime.MaxValue])).IsTrue();
    }

    /// <summary>Checks dates with offsets in a collection expression land at their clock times.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DateTime_WithACollectionOfOffsetDates_DrawsAtTheClockTime()
    {
        static void Check() => OffsetTimes.Sample(static input =>
        {
            var clockTime = DateTime.SpecifyKind(input.Time, DateTimeKind.Unspecified);
            DateTimeOffset date = new(clockTime, TimeSpan.FromHours(input.Hours));

            return IsAtClockTimes(PlotSeriesData.DateTime(SeriesName, 0, [date], [0]), [clockTime]);
        });

        await Assert.That(Check).ThrowsNothing();
    }

    /// <summary>Checks untyped clock times in a collection expression still land at their clock times.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DateTime_WithACollectionOfClockTimes_DrawsAtTheClockTime()
    {
        static void Check() => ClockTimes.Sample(static time =>
            IsAtClockTimes(PlotSeriesData.DateTime(SeriesName, 0, [time], [0]), [time]));

        await Assert.That(Check).ThrowsNothing();
    }

    /// <summary>Checks any times of day are drawn at the part of the day that has passed, in order, on a date axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TimeOfDay_DrawsEachTimeAtThePartOfTheDayThatHasPassed()
    {
        static void Check() => Gen.Long[0, TimeSpan.TicksPerDay - 1].Array.Sample(static ticks =>
        {
            var times = Array.ConvertAll(ticks, static value => new TimeOnly(value));
            var series = PlotSeriesData.TimeOfDay(SeriesName, 1, times, new double[times.Length]);
            var isMatch = series.X.Count == times.Length && series.XAxisKind == PlotXAxisKind.OADate && series.Key == new PlotSeriesKey(SeriesName, 1);
            for (var i = 0; isMatch && i < times.Length; i++)
            {
                isMatch = series.X[i] is >= 0 and < 1
                    && BitConverter.DoubleToInt64Bits(series.X[i]) == BitConverter.DoubleToInt64Bits((double)ticks[i] / TimeSpan.TicksPerDay)
                    && NumericConversion.ToTimeOnly(series.X[i]) == times[i];
            }

            return isMatch;
        });

        await Assert.That(Check).ThrowsNothing();
    }

    /// <summary>Gets whether each point of a series is at its clock time.</summary>
    /// <param name="series">The series.</param>
    /// <param name="times">The clock times.</param>
    /// <returns>Whether every position matches.</returns>
    private static bool IsAtClockTimes(PlotSeriesData series, DateTime[] times)
    {
        var isMatch = series.X.Count == times.Length;
        for (var i = 0; isMatch && i < times.Length; i++)
        {
            isMatch = BitConverter.DoubleToInt64Bits(series.X[i]) == BitConverter.DoubleToInt64Bits(times[i].ToOADate());
        }

        return isMatch;
    }

    /// <summary>A clock time and the whole hour offset it carries.</summary>
    /// <param name="Time">The clock time.</param>
    /// <param name="Hours">The offset in hours.</param>
    private readonly record struct OffsetTime(DateTime Time, int Hours);
}
