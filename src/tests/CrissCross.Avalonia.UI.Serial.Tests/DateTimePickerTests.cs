// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
#if REACTIVELIST_REACTIVE
using DateTimePicker = CrissCross.Reactive.Avalonia.UI.Controls.DateTimePicker;
#else
using DateTimePicker = CrissCross.Avalonia.UI.Controls.DateTimePicker;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the date and time pickers and the selected moment follow each other.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class DateTimePickerTests
{
    /// <summary>The hour of a later time of day.</summary>
    private const int LaterHour = 18;

    /// <summary>A moment with an offset that is not a whole hour.</summary>
    private static readonly DateTimeOffset Moment = new(2026, 3, 14, 15, 9, 0, new(5, 30, 0));

    /// <summary>Checks a moment is selected only while both pickers have a value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Picking_NeedsADateAndATime()
    {
        var picker = new DateTimePicker();
        var (date, time) = GetPickers(picker);

        date.SelectedDate = new(Moment.Date, Moment.Offset);
        await Assert.That(picker.SelectedDate).IsNull();
        await Assert.That(date.SelectedDate.HasValue).IsTrue();
        time.SelectedTime = Moment.TimeOfDay;
        await Assert.That(picker.SelectedDate).IsEqualTo(Moment);
        await Assert.That(picker.SelectedDate!.Value.Offset).IsEqualTo(Moment.Offset);
        date.SelectedDate = null;
        await Assert.That(picker.SelectedDate).IsNull();
        await Assert.That(time.SelectedTime).IsEqualTo(Moment.TimeOfDay);
    }

    /// <summary>Checks a moment set from code is shown, kept exactly, and cleared again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MomentFromCode_IsShownInThePickers()
    {
        var exact = Moment.AddTicks(1);
        var picker = new DateTimePicker { SelectedDate = exact };
        var (date, time) = GetPickers(picker);

        await Assert.That(date.SelectedDate!.Value.Date).IsEqualTo(Moment.Date);
        await Assert.That(time.SelectedTime).IsEqualTo(exact.TimeOfDay);
        await Assert.That(picker.SelectedDate).IsEqualTo(exact);
        date.SelectedDate = date.SelectedDate.Value.AddDays(1);
        await Assert.That(picker.SelectedDate).IsEqualTo(Moment.AddDays(1));
        picker.SelectedDate = null;
        await Assert.That(date.SelectedDate).IsNull();
        await Assert.That(time.SelectedTime).IsNull();
    }

    /// <summary>Checks the day and the time of day follow the selection, whether it comes from code or from the pickers.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DayAndTimeOfDay_FollowTheSelection()
    {
        var picker = new DateTimePicker { TimeProvider = new FixedClock() };
        var dayAtFirst = picker.SelectedDay;
        var timeAtFirst = picker.SelectedTimeOfDay;
        var (date, _) = GetPickers(picker);

        picker.SelectedDate = Moment;
        var day = picker.SelectedDay;
        var time = picker.SelectedTimeOfDay;
        date.SelectedDate = date.SelectedDate!.Value.AddDays(1);
        var dayFromThePicker = picker.SelectedDay;
        picker.SelectedDate = null;

        await Assert.That(dayAtFirst).IsNull();
        await Assert.That(timeAtFirst).IsNull();
        await Assert.That(day).IsEqualTo(DateOnly.FromDateTime(Moment.DateTime));
        await Assert.That(time).IsEqualTo(TimeOnly.FromDateTime(Moment.DateTime));
        await Assert.That(dayFromThePicker).IsEqualTo(DateOnly.FromDateTime(Moment.DateTime).AddDays(1));
        await Assert.That(picker.SelectedDay).IsNull();
        await Assert.That(picker.SelectedTimeOfDay).IsNull();
    }

    /// <summary>Checks a day that is set moves the selection and keeps its time, and no day selects nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedDay_MovesTheSelectionAndKeepsItsTime()
    {
        var picker = new DateTimePicker { TimeProvider = new FixedClock() };
        var day = DateOnly.FromDateTime(Moment.DateTime);
        var (date, time) = GetPickers(picker);

        picker.SelectedDay = day;
        var fromNothing = picker.SelectedDate;
        picker.SelectedDate = FixedClock.At(Moment.DateTime);
        picker.SelectedDay = day.AddDays(1);
        var moved = picker.SelectedDate;
        var shownDay = date.SelectedDate;
        picker.SelectedDay = null;

        await Assert.That(fromNothing).IsEqualTo(FixedClock.At(Moment.Date));
        await Assert.That(moved).IsEqualTo(FixedClock.At(Moment.DateTime.AddDays(1)));
        await Assert.That(shownDay).IsEqualTo(moved);
        await Assert.That(picker.SelectedDate).IsNull();
        await Assert.That(time.SelectedTime).IsNull();
    }

    /// <summary>Checks clearing the time of a day that is already at midnight reads back as midnight, like any other cleared time.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedTimeOfDay_ClearedOnADayAtMidnight_ReadsMidnight()
    {
        var picker = new DateTimePicker { TimeProvider = new FixedClock() };

        picker.SelectedDay = DateOnly.FromDateTime(Moment.DateTime);
        picker.SelectedTimeOfDay = null;

        await Assert.That(picker.SelectedDate).IsEqualTo(FixedClock.At(Moment.Date));
        await Assert.That(picker.SelectedTimeOfDay).IsEqualTo(TimeOnly.MinValue);
    }

    /// <summary>Checks a time of day that is set moves the selection and keeps its day, and goes on today when no day is selected.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedTimeOfDay_MovesTheSelectionAndKeepsItsDay()
    {
        var picker = new DateTimePicker { TimeProvider = new FixedClock() };
        var time = TimeOnly.FromDateTime(Moment.DateTime);
        TimeOnly evening = new(LaterHour, 0);

        picker.SelectedTimeOfDay = time;
        var onToday = picker.SelectedDate;
        picker.SelectedDate = FixedClock.At(Moment.DateTime);
        picker.SelectedTimeOfDay = evening;
        var moved = picker.SelectedDate;
        picker.SelectedTimeOfDay = null;

        await Assert.That(onToday).IsEqualTo(FixedClock.At(FixedClock.Today.ToDateTime(time)));
        await Assert.That(moved).IsEqualTo(FixedClock.At(DateOnly.FromDateTime(Moment.DateTime).ToDateTime(evening)));
        await Assert.That(picker.SelectedDate).IsEqualTo(FixedClock.At(Moment.Date));
        await Assert.That(picker.SelectedTimeOfDay).IsEqualTo(TimeOnly.MinValue);
    }

    /// <summary>Gets the pickers inside the control.</summary>
    /// <param name="picker">The control.</param>
    /// <returns>The pickers.</returns>
    private static Drawn<DatePicker, TimePicker> GetPickers(DateTimePicker picker) =>
        new((DatePicker)picker.Children[0], (TimePicker)picker.Children[1]);

    /// <summary>A clock that stands still on one day, in a time zone that is two hours ahead all year.</summary>
    private sealed class FixedClock : TimeProvider
    {
        /// <summary>The hours that the time zone is ahead of Coordinated Universal Time.</summary>
        private const int HoursAhead = 2;

        /// <summary>The year of the day that the clock stands on.</summary>
        private const int TodayYear = 2026;

        /// <summary>The name of the time zone.</summary>
        private const string ZoneName = "ahead";

        /// <summary>The offset of the time zone.</summary>
        private static readonly TimeSpan Offset = TimeSpan.FromHours(HoursAhead);

        /// <summary>Gets the day that the clock stands on.</summary>
        public static DateOnly Today { get; } = new(TodayYear, 1, 1);

        /// <inheritdoc/>
        public override TimeZoneInfo LocalTimeZone { get; } = TimeZoneInfo.CreateCustomTimeZone(ZoneName, Offset, ZoneName, ZoneName);

        /// <inheritdoc/>
        public override DateTimeOffset GetUtcNow() => At(Today.ToDateTime(TimeOnly.MinValue)).ToUniversalTime();

        /// <summary>Makes a moment on the clock of the time zone.</summary>
        /// <param name="clock">The date and time on that clock.</param>
        /// <returns>The moment.</returns>
        internal static DateTimeOffset At(DateTime clock) => new(DateTime.SpecifyKind(clock, DateTimeKind.Unspecified), Offset);
    }
}
