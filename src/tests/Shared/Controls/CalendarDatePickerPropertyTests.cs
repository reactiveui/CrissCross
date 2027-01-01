// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CalendarDatePicker = CrissCross.Reactive.WinUI.UI.Controls.CalendarDatePicker;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using CalendarDatePicker = CrissCross.WinUI.UI.Controls.CalendarDatePicker;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>CalendarDatePicker</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class CalendarDatePickerPropertyTests
#else
public sealed partial class CalendarDatePickerPropertyTests
#endif
{
    /// <summary>Verifies IsTodayHighlighted keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsTodayHighlighted_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CalendarDatePicker(),
            CalendarDatePicker.IsTodayHighlightedProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsTodayHighlighted = value,
            static owner => owner.IsTodayHighlighted)).IsTrue();

    /// <summary>Verifies IsCalendarOpen keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsCalendarOpen_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CalendarDatePicker(),
            CalendarDatePicker.IsCalendarOpenProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsCalendarOpen = value,
            static owner => owner.IsCalendarOpen)).IsTrue();

    /// <summary>Verifies FirstDayOfWeek keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(OtherCalendars = true)]
    public async Task FirstDayOfWeek_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CalendarDatePicker(),
            CalendarDatePicker.FirstDayOfWeekProperty,
            Gen.Enum<DayOfWeek>(),
            static (owner, value) => owner.FirstDayOfWeek = value,
            static owner => owner.FirstDayOfWeek)).IsTrue();

    /// <summary>Verifies Date keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Date_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CalendarDatePicker(),
            CalendarDatePicker.DateProperty,
            ObjectValues.OptionalMoments,
            static (owner, value) => owner.Date = value,
            static owner => owner.Date)).IsTrue();

    /// <summary>Verifies the selected day follows the date, and moves the date when it is set, keeping the time of day.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedDay_FollowsAndMovesTheDate()
    {
        const int Year = 2026;
        const int Month = 3;
        const int Day = 14;
        const int Hour = 9;
        DateOnly day = new(Year, Month, Day);
        DateTimeOffset moment = new(Year, Month, Day, Hour, 0, 0, TimeSpan.Zero);
        CalendarDatePicker picker = new();
        var dayAtFirst = picker.SelectedDay;

        picker.Date = moment;
        var followed = picker.SelectedDay;
        picker.SelectedDay = day.AddDays(1);
        var moved = picker.Date;
        picker.SelectedDay = null;
        var cleared = picker.Date;
        picker.SelectedDay = day;

        await Assert.That(dayAtFirst).IsNull();
        await Assert.That(followed).IsEqualTo(day);
        await Assert.That(moved!.Value.DateTime).IsEqualTo(moment.DateTime.AddDays(1));
        await Assert.That(cleared).IsNull();
        await Assert.That(picker.Date!.Value.DateTime).IsEqualTo(day.ToDateTime(TimeOnly.MinValue));
        await Assert.That(picker.SelectedDay).IsEqualTo(day);
    }

    /// <summary>Verifies any day set is read back from the picker and its dependency property and moves the date to that day at the time it had, and no day clears the date.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedDay_RoundTripsThroughItsDependencyPropertyAndKeepsTheTime() =>
        await Assert.That(await UiProperty.Sample(
            static () => new CalendarDatePicker(),
            Gen.Select(ObjectValues.OptionalMoments, ObjectValues.OptionalMoments, static (earlier, chosen) => new DayPick(AtNoon(earlier), chosen)),
            static (owner, pick) =>
            {
                owner.Date = pick.Earlier;
                DateOnly? day = pick.Chosen is { } chosen ? DateOnly.FromDateTime(chosen.DateTime) : null;
                owner.SelectedDay = day;
                var time = pick.Earlier is { } earlier ? TimeOnly.FromDateTime(earlier.DateTime) : TimeOnly.MinValue;
                return owner.SelectedDay == day
                    && Equals(owner.GetValue(CalendarDatePicker.SelectedDayProperty), (object?)day)
                    && owner.Date?.DateTime == day?.ToDateTime(time);
            })).IsTrue();

    /// <summary>Moves a date into the hour after noon, far from the hours a time zone skips or repeats.</summary>
    /// <param name="moment">The date, if there is one.</param>
    /// <returns>The date in the hour after noon.</returns>
    private static DateTimeOffset? AtNoon(DateTimeOffset? moment)
    {
        const int Noon = 12;
        return moment is { } given ? new DateTimeOffset(given.Date.AddHours(Noon).AddMinutes(given.Minute), TimeSpan.Zero) : null;
    }

    /// <summary>The date a picker has, and the day then chosen on it.</summary>
    /// <param name="Earlier">The date the picker has first, if any.</param>
    /// <param name="Chosen">A date on the day that is chosen, if any.</param>
    private readonly record struct DayPick(DateTimeOffset? Earlier, DateTimeOffset? Chosen);
}
