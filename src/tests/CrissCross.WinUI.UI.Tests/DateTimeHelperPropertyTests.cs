// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CrissCross.Tests;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the calendar arithmetic and texts of the date controls against <see cref="DateTime"/>.</summary>
public sealed class DateTimeHelperPropertyTests
{
    /// <summary>More days, months or years than fit between the first and the last date.</summary>
    private const int Beyond = 4_000_000;

    /// <summary>The years of a decade.</summary>
    private const int Decade = 10;

    /// <summary>The months of a year.</summary>
    private const int Months = 12;

    /// <summary>Generates dates, the first and the last ones included.</summary>
    private static readonly Gen<DateTime> Dates = Gen.OneOf(Gen.DateTime, Gen.Const(DateTime.MinValue), Gen.Const(DateTime.MaxValue));

    /// <summary>Generates steps, small ones and ones that leave the calendar.</summary>
    private static readonly Gen<int> Steps = Gen.OneOf(Gen.Int[-500, 500], Gen.Int[-Beyond, Beyond]);

    /// <summary>Generates cultures, with and without a Gregorian calendar of their own.</summary>
    private static readonly Gen<CultureInfo> Cultures = Gen.OneOf(
        Gen.Const(CultureInfo.InvariantCulture),
        Gen.Const(CultureInfo.GetCultureInfo("en-US")),
        Gen.Const(CultureInfo.GetCultureInfo("de-DE")),
        Gen.Const(CultureInfo.GetCultureInfo("ar-SA")));

    /// <summary>Adding days, months and years gives the same date as the framework, or none past the ends of the calendar.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Add_AgreesWithDateTimeOrGivesNone() =>
        await Assert.That(PropertyCheck.Holds(
            Gen.Select(Dates, Steps, Drawn.Of),
            static input =>
            {
                var (date, step) = input;
                return DateTimeHelper.AddDays(date, step) == Try(date, step, static (d, s) => d.AddDays(s))
                    && DateTimeHelper.AddMonths(date, step) == Try(date, step, static (d, s) => d.AddMonths(s))
                    && DateTimeHelper.AddYears(date, step) == Try(date, step, static (d, s) => d.AddYears(s));
            })).IsGreaterThan(0);

    /// <summary>Setting the year and month keeps the day, or a smaller one when the month is shorter.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetYearMonth_ShowsTheMonthAskedFor() =>
        await Assert.That(PropertyCheck.Holds(
            Gen.Select(Gen.DateTime, Gen.DateTime, Drawn.Of),
            static input =>
            {
                var (date, month) = input;
                return DateTimeHelper.SetYearMonth(date, month) is { } result
                    && result.Year == month.Year
                    && result.Month == month.Month
                    && result.Day <= date.Day
                    && TimeOnly.FromDateTime(result) == TimeOnly.FromDateTime(date)
                    && DateTimeHelper.SetYear(date, month.Year)?.Year == month.Year;
            })).IsGreaterThan(0);

    /// <summary>Days and months compare as the calendar orders them, whatever the time of day.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Compare_OrdersByDayAndByMonth() =>
        await Assert.That(PropertyCheck.Holds(
            Gen.Select(Dates, Dates, Dates, Drawn.Of),
            static input =>
            {
                var (date, start, end) = input;
                var months = ((date.Year * Months) + date.Month) - ((start.Year * Months) + start.Month);
                var day = DateOnly.FromDateTime(date);
                var within = day >= DateOnly.FromDateTime(start) && day <= DateOnly.FromDateTime(end);
                return Math.Sign(DateTimeHelper.CompareDays(date, start)) == Math.Sign(DateOnly.FromDateTime(date).CompareTo(DateOnly.FromDateTime(start)))
                    && DateTimeHelper.CompareYearMonth(date, start) == months
                    && DateTimeHelper.InRange(date, start, end) == (start <= end && within);
            })).IsGreaterThan(0);

    /// <summary>A date falls in its decade, and loses its time or its day when asked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Parts_AreKeptOrDiscarded() =>
        await Assert.That(PropertyCheck.Holds(
                    Gen.Select(
                        Dates,
                        Gen.Enum<DateTimeKind>(),
                        static (firstValue, secondValue) => new DateAndKind(firstValue, secondValue)),
                    static input =>
            {
                var date = DateTime.SpecifyKind(input.Date, input.Kind);
                var first = DateTimeHelper.DiscardDayTime(date);
                var day = DateTimeHelper.DiscardTime(date)!.Value;
                return DateTimeHelper.DecadeOfDate(date) == date.Year / Decade * Decade
                    && DateTimeHelper.EndOfDecade(date) == (date.Year / Decade * Decade) + Decade - 1
                    && first == new DateTime(date.Year, date.Month, 1, 0, 0, 0, date.Kind)
                    && first.Kind == date.Kind
                    && DateOnly.FromDateTime(day) == DateOnly.FromDateTime(date)
                    && TimeOnly.FromDateTime(day) == TimeOnly.MinValue
                    && day.Kind == date.Kind
                    && DateTimeHelper.DiscardTime(null) is null;
            })).IsGreaterThan(0);

    /// <summary>The texts are those of the Gregorian calendar in the culture, and empty without a date.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Texts_UseTheGregorianCalendarOfTheCulture() =>
        await Assert.That(PropertyCheck.Holds(
            Gen.Select(Gen.DateTime, Cultures, Drawn.Of),
            static input =>
            {
                var (date, culture) = input;
                var format = DateTimeHelper.GetDateFormat(culture);
                return format.Calendar is GregorianCalendar
                    && DateTimeHelper.ToDayString(date, culture) == date.Day.ToString(format)
                    && DateTimeHelper.ToYearString(date, culture) == date.Year.ToString(format)
                    && DateTimeHelper.ToYearMonthPatternString(date, culture) == date.ToString("Y", format)
                    && DateTimeHelper.ToLongDateString(date, culture) == date.ToString("D", format)
                    && DateTimeHelper.ToAbbreviatedMonthString(date, culture) == format.AbbreviatedMonthNames[date.Month - 1]
                    && DateTimeHelper.ToDayString(null, culture).Length == 0
                    && DateTimeHelper.ToYearString(null, culture).Length == 0
                    && DateTimeHelper.ToLongDateString(null, culture).Length == 0
                    && DateTimeHelper.ToYearMonthPatternString(null, culture).Length == 0
                    && DateTimeHelper.ToAbbreviatedMonthString(null, culture).Length == 0;
            })).IsGreaterThan(0);

    /// <summary>Applies a step the way the framework does.</summary>
    /// <param name="date">The date.</param>
    /// <param name="step">The step.</param>
    /// <param name="add">Adds the step.</param>
    /// <returns>The new date, or none when the framework refuses the step.</returns>
    private static DateTime? Try(DateTime date, int step, Func<DateTime, int, DateTime> add)
    {
        try
        {
            return add(date, step);
        }
        catch (ArgumentException)
        {
            return null;
        }
    }
}
