// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests for <see cref="DateLabels"/>.</summary>
public sealed class DateLabelsTests
{
    /// <summary>The text <c>ar-SA</c>.</summary>
    private const string SaudiCulture = "ar-SA";

    /// <summary>The text <c>MMM yyyy</c>.</summary>
    private const string MonthAndYear = "MMM yyyy";

    /// <summary>The format the labels are written in.</summary>
    private const string Format = "yyyy-MM-dd";

    /// <summary>A year before the first the Um Al Qura calendar holds.</summary>
    private const int EarlyYear = 1850;

    /// <summary>A year after the last the Um Al Qura calendar holds.</summary>
    private const int LateYear = 2150;

    /// <summary>A year the Um Al Qura calendar holds.</summary>
    private const int HeldYear = 2000;

    /// <summary>The years the Thai Buddhist calendar counts ahead of the Gregorian one.</summary>
    private const int BuddhistYears = 543;

    /// <summary>A date the calendar of the culture cannot hold is written in the Gregorian calendar.</summary>
    /// <param name="year">The year.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(SaudiCulture)]
    [Arguments(EarlyYear)]
    [Arguments(LateYear)]
    public async Task Format_WritesADateOutsideTheCalendarInTheGregorianOne(int year)
    {
        DateTimeOffset date = new(year, 1, 1, 0, 0, 0, TimeSpan.Zero);

        await Assert.That(DateLabels.Format(date, Format)).IsEqualTo(string.Create(CultureInfo.InvariantCulture, $"{year}-01-01"));
    }

    /// <summary>A date the calendar of the culture holds is written in that calendar.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(SaudiCulture, "th-TH")]
    public async Task Format_WritesADateInsideTheCalendarInThatCalendar()
    {
        DateTimeOffset date = new(HeldYear, 1, 1, 0, 0, 0, TimeSpan.Zero);

        await Assert.That(DateLabels.Format(date, Format)).IsEqualTo(date.ToString(Format, CultureInfo.CurrentCulture));
        await Assert.That(DateLabels.Format(date, Format)).IsNotEqualTo(date.ToString(Format, CultureInfo.InvariantCulture));
    }

    /// <summary>The Thai calendar holds every date, so dates far from today keep its years.</summary>
    /// <param name="year">The year.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures("th-TH")]
    [Arguments(EarlyYear)]
    [Arguments(LateYear)]
    public async Task Format_KeepsTheThaiYearOfADistantDate(int year)
    {
        DateTimeOffset date = new(year, 1, 1, 0, 0, 0, TimeSpan.Zero);

        await Assert.That(DateLabels.Format(date, "yyyy")).IsEqualTo((year + BuddhistYears).ToString(CultureInfo.CurrentCulture));
    }

    /// <summary>A period of a financial axis is named in Gregorian months where the culture's calendar has its own.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(SaudiCulture)]
    public async Task FormatGregorianPeriod_NamesTheGregorianMonthUnderAHijriCalendar()
    {
        DateTimeOffset date = new(HeldYear, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var gregorian = InCalendar(SaudiCulture, new GregorianCalendar());

        await Assert.That(DateLabels.FormatGregorianPeriod(date, MonthAndYear)).IsEqualTo(date.ToString(MonthAndYear, gregorian));
        await Assert.That(DateLabels.FormatGregorianPeriod(date, MonthAndYear)).IsNotEqualTo(DateLabels.Format(date, MonthAndYear));
    }

    /// <summary>A calendar with the Gregorian months keeps its own years on a financial axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures("th-TH")]
    public async Task FormatGregorianPeriod_KeepsTheThaiYear()
    {
        DateTimeOffset date = new(HeldYear, 1, 1, 0, 0, 0, TimeSpan.Zero);

        await Assert.That(DateLabels.FormatGregorianPeriod(date, "yyyy")).IsEqualTo((HeldYear + BuddhistYears).ToString(CultureInfo.CurrentCulture));
    }

    /// <summary>The month ticks of a financial axis start and name Gregorian months under a Hijri calendar.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(SaudiCulture)]
    public async Task Months_MarkGregorianMonthsUnderAHijriCalendar()
    {
        DateTimeOffset[] dates = [new(HeldYear, 2, 29, 0, 0, 0, TimeSpan.Zero), new(HeldYear, 3, 1, 0, 0, 0, TimeSpan.Zero)];
        var gregorian = InCalendar(SaudiCulture, new GregorianCalendar());

        var ticks = new TickGenerators.Financial.Months().GetTicks(dates, 0, 1);

        await Assert.That(ticks.Count).IsEqualTo(1);
        await Assert.That(ticks[0].Label).IsEqualTo(dates[1].ToString("MMM", gregorian));
    }

    /// <summary>The Gregorian format of a culture is made once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FormatFor_MakesTheGregorianFormatOnce()
    {
        var culture = InCalendar(SaudiCulture, new UmAlQuraCalendar());
        var first = DateLabels.FormatFor(new(EarlyYear, 1, 1, 0, 0, 0, DateTimeKind.Unspecified), culture);

        var second = DateLabels.FormatFor(new(LateYear, 1, 1, 0, 0, 0, DateTimeKind.Unspecified), culture);

        await Assert.That(second).IsSameReferenceAs(first);
        await Assert.That(first.Calendar).IsTypeOf<GregorianCalendar>();
        await Assert.That(culture.DateTimeFormat.Calendar).IsTypeOf<UmAlQuraCalendar>();
    }

    /// <summary>A culture that offers no Gregorian calendar writes such a date the invariant way.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FormatFor_WithoutAGregorianCalendar_IsInvariant()
    {
        NoGregorianCulture culture = new();
        culture.DateTimeFormat.Calendar = new UmAlQuraCalendar();

        var format = DateLabels.FormatFor(new(EarlyYear, 1, 1, 0, 0, 0, DateTimeKind.Unspecified), culture);

        await Assert.That(format).IsSameReferenceAs(DateTimeFormatInfo.InvariantInfo);
    }

    /// <summary>Copies a culture onto a calendar.</summary>
    /// <param name="name">The culture.</param>
    /// <param name="calendar">The calendar.</param>
    /// <returns>The copy.</returns>
    private static CultureInfo InCalendar(string name, Calendar calendar)
    {
        var culture = (CultureInfo)CultureInfo.GetCultureInfo(name).Clone();
        culture.DateTimeFormat.Calendar = calendar;
        return culture;
    }

    /// <summary>A culture of Saudi Arabia that offers only its own calendar.</summary>
    private sealed class NoGregorianCulture() : CultureInfo(SaudiCulture, false)
    {
        /// <inheritdoc/>
        public override Calendar[] OptionalCalendars => [new UmAlQuraCalendar()];
    }
}
