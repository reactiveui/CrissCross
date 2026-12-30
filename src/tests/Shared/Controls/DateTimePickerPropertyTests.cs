// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using Microsoft.UI.Xaml.Controls.Primitives;
using ToggleButton = CrissCross.Reactive.WinUI.UI.Controls.ToggleButton;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using Microsoft.UI.Xaml.Controls.Primitives;
using ToggleButton = CrissCross.WinUI.UI.Controls.ToggleButton;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows.Controls.Primitives;
using CrissCross.Reactive.WPF.UI;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows.Controls.Primitives;
using CrissCross.WPF.UI;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>DateTimePicker</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class DateTimePickerPropertyTests
#else
public sealed partial class DateTimePickerPropertyTests
#endif
{
    /// <summary>The year of the sample moments.</summary>
    private const int SampleYear = 2026;

    /// <summary>The month of the sample moments.</summary>
    private const int SampleMonth = 3;

    /// <summary>The day of the sample moments.</summary>
    private const int SampleDay = 14;

    /// <summary>The hour of the sample moments.</summary>
    private const int SampleHour = 9;

    /// <summary>The hour of the later sample moment.</summary>
    private const int LaterHour = 18;

    /// <summary>The minute of the sample moments.</summary>
    private const int SampleMinute = 30;

    /// <summary>Verifies SelectedDate keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedDate_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new DateTimePicker(),
            DateTimePicker.SelectedDateProperty,
            ObjectValues.Moments,
            static (owner, value) => owner.SelectedDate = value,
            static owner => owner.SelectedDate.GetValueOrDefault())).IsTrue();

    /// <summary>Verifies DisplayDateStart keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DisplayDateStart_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new DateTimePicker(),
            DateTimePicker.DisplayDateStartProperty,
            ObjectValues.Moments,
            static (owner, value) => owner.DisplayDateStart = value,
            static owner => owner.DisplayDateStart)).IsTrue();

    /// <summary>A new picker offers every later date, however long ago its class was loaded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DisplayDateEnd_StartsAtTheLastDate() =>
        await Assert.That(new DateTimePicker().DisplayDateEnd == DateTimeOffset.MaxValue).IsTrue();

    /// <summary>Verifies DisplayDateEnd keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DisplayDateEnd_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new DateTimePicker(),
            DateTimePicker.DisplayDateEndProperty,
            ObjectValues.Moments,
            static (owner, value) => owner.DisplayDateEnd = value,
            static owner => owner.DisplayDateEnd)).IsTrue();

    /// <summary>Verifies the day and the time of day follow the selection, and are missing while nothing is selected.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedDayAndTimeOfDay_FollowTheSelection()
    {
        DateTimePicker picker = new() { TimeProvider = new FixedClock() };
        var dayAtFirst = picker.SelectedDay;
        var timeAtFirst = picker.SelectedTimeOfDay;

        picker.SelectedDate = FixedClock.Moment(SampleDay, SampleHour, SampleMinute);
        var day = picker.SelectedDay;
        var time = picker.SelectedTimeOfDay;
        picker.SelectedDate = null;

        await Assert.That(dayAtFirst).IsNull();
        await Assert.That(timeAtFirst).IsNull();
        await Assert.That(day).IsEqualTo(new DateOnly(SampleYear, SampleMonth, SampleDay));
        await Assert.That(time).IsEqualTo(new TimeOnly(SampleHour, SampleMinute));
        await Assert.That(picker.SelectedDay).IsNull();
        await Assert.That(picker.SelectedTimeOfDay).IsNull();
    }

    /// <summary>Verifies a day that is set moves the selection and keeps its time, and no day selects nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedDay_MovesTheSelectionAndKeepsItsTime()
    {
        DateTimePicker picker = new() { TimeProvider = new FixedClock() };

        picker.SelectedDay = new DateOnly(SampleYear, SampleMonth, SampleDay);
        var fromNothing = picker.SelectedDate;
        picker.SelectedDate = FixedClock.Moment(SampleDay, SampleHour, SampleMinute);
        picker.SelectedDay = new DateOnly(SampleYear, SampleMonth, SampleDay + 1);
        var moved = picker.SelectedDate;
        picker.SelectedDay = null;

        await Assert.That(fromNothing).IsEqualTo(FixedClock.Moment(SampleDay, 0, 0));
        await Assert.That(moved).IsEqualTo(FixedClock.Moment(SampleDay + 1, SampleHour, SampleMinute));
        await Assert.That(picker.SelectedDate).IsNull();
        await Assert.That(picker.SelectedTimeOfDay).IsNull();
    }

    /// <summary>Verifies a time of day that is set moves the selection and keeps its day, and goes on today when no day is selected.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedTimeOfDay_MovesTheSelectionAndKeepsItsDay()
    {
        DateTimePicker picker = new() { TimeProvider = new FixedClock() };

        picker.SelectedTimeOfDay = new TimeOnly(SampleHour, SampleMinute);
        var onToday = picker.SelectedDate;
        picker.SelectedDate = FixedClock.Moment(SampleDay, SampleHour, SampleMinute);
        picker.SelectedTimeOfDay = new TimeOnly(LaterHour, 0);
        var moved = picker.SelectedDate;
        picker.SelectedTimeOfDay = null;

        await Assert.That(onToday).IsEqualTo(FixedClock.Moment(FixedClock.Today, SampleHour, SampleMinute));
        await Assert.That(moved).IsEqualTo(FixedClock.Moment(SampleDay, LaterHour, 0));
        await Assert.That(picker.SelectedDate).IsEqualTo(FixedClock.Moment(SampleDay, 0, 0));
        await Assert.That(picker.SelectedTimeOfDay).IsEqualTo(TimeOnly.MinValue);
    }

    /// <summary>A clock that stands still on one day, in a time zone that is two hours ahead all year.</summary>
    private sealed class FixedClock : TimeProvider
    {
        /// <summary>The day of the month that the clock stands on.</summary>
        internal const int Today = 2;

        /// <summary>The hours that the time zone is ahead of Coordinated Universal Time.</summary>
        private const int HoursAhead = 2;

        /// <summary>The name of the time zone.</summary>
        private const string ZoneName = "ahead";

        /// <summary>The offset of the time zone.</summary>
        private static readonly TimeSpan Offset = TimeSpan.FromHours(HoursAhead);

        /// <inheritdoc/>
        public override TimeZoneInfo LocalTimeZone { get; } = TimeZoneInfo.CreateCustomTimeZone(ZoneName, Offset, ZoneName, ZoneName);

        /// <inheritdoc/>
        public override DateTimeOffset GetUtcNow() => Moment(Today, SampleHour, 0).ToUniversalTime();

        /// <summary>Makes a moment of the sample month on the clock of the time zone.</summary>
        /// <param name="day">The day of the month.</param>
        /// <param name="hour">The hour.</param>
        /// <param name="minute">The minute.</param>
        /// <returns>The moment.</returns>
        internal static DateTimeOffset Moment(int day, int hour, int minute) => new(SampleYear, SampleMonth, day, hour, minute, 0, Offset);
    }
}
