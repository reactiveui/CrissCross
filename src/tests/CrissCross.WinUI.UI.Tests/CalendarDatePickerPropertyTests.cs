// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;
using Windows.UI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Controls;
using CalendarDatePicker = CrissCross.Reactive.WinUI.UI.Controls.CalendarDatePicker;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CalendarDatePicker = CrissCross.WinUI.UI.Controls.CalendarDatePicker;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="CalendarDatePicker"/>.</summary>
public sealed partial class CalendarDatePickerPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new CalendarDatePicker(),
                SettingCheck.Of<CalendarDatePicker, bool>(
                    nameof(CalendarDatePicker.IsTodayHighlighted),
                    Gen.Bool,
                    static (owner, value) => owner.IsTodayHighlighted = value,
                    static owner => owner.IsTodayHighlighted),
                SettingCheck.Of<CalendarDatePicker, bool>(
                    nameof(CalendarDatePicker.IsTodayHighlighted),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(CalendarDatePicker.IsTodayHighlightedProperty, value),
                    static owner => owner.IsTodayHighlighted),
                SettingCheck.Of<CalendarDatePicker, bool>(
                    nameof(CalendarDatePicker.IsCalendarOpen),
                    Gen.Bool,
                    static (owner, value) => owner.IsCalendarOpen = value,
                    static owner => owner.IsCalendarOpen),
                SettingCheck.Of<CalendarDatePicker, bool>(
                    nameof(CalendarDatePicker.IsCalendarOpen),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(CalendarDatePicker.IsCalendarOpenProperty, value),
                    static owner => owner.IsCalendarOpen),
                SettingCheck.Of<CalendarDatePicker, DayOfWeek>(
                    nameof(CalendarDatePicker.FirstDayOfWeek),
                    Gen.Enum<DayOfWeek>(),
                    static (owner, value) => owner.FirstDayOfWeek = value,
                    static owner => owner.FirstDayOfWeek),
                SettingCheck.Of<CalendarDatePicker, DayOfWeek>(
                    nameof(CalendarDatePicker.FirstDayOfWeek),
                    Gen.Enum<DayOfWeek>(),
                    static (owner, value) => owner.SetValue(CalendarDatePicker.FirstDayOfWeekProperty, value),
                    static owner => owner.FirstDayOfWeek),
                SettingCheck.Of<CalendarDatePicker, DateTimeOffset?>(
                    nameof(CalendarDatePicker.Date),
                    Gen.DateTimeOffset.Nullable(),
                    static (owner, value) => owner.Date = value,
                    static owner => owner.Date),
                SettingCheck.Of<CalendarDatePicker, DateTimeOffset?>(
                    nameof(CalendarDatePicker.Date),
                    Gen.DateTimeOffset.Nullable(),
                    static (owner, value) => owner.SetValue(CalendarDatePicker.DateProperty, value),
                    static owner => owner.Date)) > 0)).IsTrue();
}
