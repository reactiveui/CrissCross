// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if NET
using CrissCross.ControlRules;
#endif
using SystemTimeProvider = System.TimeProvider;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public partial class DateTimePicker
{
    /// <summary>Property for <see cref="SelectedDate"/>.</summary>
    public static readonly DependencyProperty SelectedDateProperty = DependencyProperty.Register(
        nameof(SelectedDate),
        typeof(DateTimeOffset?),
        typeof(DateTimePicker),
        SelectedDateMetadata());

    /// <summary>Property for <see cref="DisplayDateStart"/>.</summary>
    public static readonly DependencyProperty DisplayDateStartProperty = DependencyProperty.Register(
        nameof(DisplayDateStart),
        typeof(DateTimeOffset),
        typeof(DateTimePicker),
        DisplayDateStartMetadata());

    /// <summary>Property for <see cref="DisplayDateEnd"/>.</summary>
    public static readonly DependencyProperty DisplayDateEndProperty = DependencyProperty.Register(
        nameof(DisplayDateEnd),
        typeof(DateTimeOffset),
        typeof(DateTimePicker),
        DisplayDateEndMetadata());

#if NET
    /// <summary>Property for <see cref="SelectedDay"/>.</summary>
    public static readonly DependencyProperty SelectedDayProperty = DependencyProperty.Register(
        nameof(SelectedDay),
        typeof(DateOnly?),
        typeof(DateTimePicker),
        new(null, static (d, e) => ((DateTimePicker)d).SelectDay((DateOnly?)e.NewValue)));

    /// <summary>Property for <see cref="SelectedTimeOfDay"/>.</summary>
    public static readonly DependencyProperty SelectedTimeOfDayProperty = DependencyProperty.Register(
        nameof(SelectedTimeOfDay),
        typeof(TimeOnly?),
        typeof(DateTimePicker),
        new(null, static (d, e) => ((DateTimePicker)d).SelectTimeOfDay((TimeOnly?)e.NewValue)));
#endif

    /// <summary>The display format for the date and the 24-hour time.</summary>
    private const string DateTimeFormat = "dd.MM.yyyy HH:mm";

    /// <summary>Gets or sets the clock used to check whether a selected time has passed.</summary>
    /// <value>The clock. The default is the system clock.</value>
    public SystemTimeProvider TimeProvider { get; set; } = SystemTimeProvider.System;

    /// <summary>Gets or sets the selected date and time.</summary>
    /// <value>The selection with its time offset, or <see langword="null"/> when nothing is selected.</value>
    public DateTimeOffset? SelectedDate
    {
        get => (DateTimeOffset?)GetValue(SelectedDateProperty);
        set => SetValue(SelectedDateProperty, value);
    }

    /// <summary>Gets or sets the start of the selectable date range.</summary>
    /// <value>The earliest allowed date and time. The default is the minimum date-time offset.</value>
    public DateTimeOffset DisplayDateStart
    {
        get => (DateTimeOffset)GetValue(DisplayDateStartProperty);
        set => SetValue(DisplayDateStartProperty, value);
    }

    /// <summary>Gets or sets the end of the selectable date range.</summary>
    /// <value>The latest allowed date and time. Changing the range raises the end to the start if needed.</value>
    public DateTimeOffset DisplayDateEnd
    {
        get => (DateTimeOffset)GetValue(DisplayDateEndProperty);
        set => SetValue(DisplayDateEndProperty, value);
    }

#if NET
    /// <summary>Gets or sets the day of the selection, as the picker shows it.</summary>
    /// <value>The selected day, or <see langword="null"/> when nothing is selected. A new day keeps the selected time of day.</value>
    public DateOnly? SelectedDay
    {
        get => (DateOnly?)GetValue(SelectedDayProperty);
        set => SetValue(SelectedDayProperty, value);
    }

    /// <summary>Gets or sets the time of day of the selection, as the picker shows it.</summary>
    /// <value>
    /// The selected time of day, or <see langword="null"/> when nothing is selected. A new time keeps the selected day, and
    /// is put on today when no day is selected.
    /// </value>
    public TimeOnly? SelectedTimeOfDay
    {
        get => (TimeOnly?)GetValue(SelectedTimeOfDayProperty);
        set => SetValue(SelectedTimeOfDayProperty, value);
    }

    /// <summary>Gets the selection on the clock that the picker shows it on.</summary>
#if CRISSCROSS_WINUI
    private DateTimeOffset? ShownSelection => SelectedDate is { } selected ? TimeZoneInfo.ConvertTime(selected, TimeProvider.LocalTimeZone) : null;
#else
    private DateTimeOffset? ShownSelection => SelectedDate;
#endif

    /// <summary>Copies the day and the time of day of the selection to their own properties.</summary>
    private void ShowSelectedDayAndTime()
    {
        var shown = ShownSelection;
#if CRISSCROSS_WINUI
        SetValue(SelectedDayProperty, PickerDayAndTime.DayOf(shown));
        SetValue(SelectedTimeOfDayProperty, PickerDayAndTime.TimeOf(shown));
#else
        // A binding on either property stays in place.
        SetCurrentValue(SelectedDayProperty, PickerDayAndTime.DayOf(shown));
        SetCurrentValue(SelectedTimeOfDayProperty, PickerDayAndTime.TimeOf(shown));
#endif
    }

    /// <summary>Moves the selection to a day, unless that is the day it is on.</summary>
    /// <param name="day">The day to select, or null to select nothing.</param>
    private void SelectDay(DateOnly? day)
    {
        var shown = ShownSelection;

        // The selection reports its own day back here, which must not select it again.
        if (Nullable.Equals(day, PickerDayAndTime.DayOf(shown)))
        {
            return;
        }

        SelectedDate = PickerDayAndTime.WithDay(shown, day, TimeProvider.LocalTimeZone);
    }

    /// <summary>Moves the selection to a time of day, unless that is the time it is at.</summary>
    /// <param name="time">The time of day to select, or null for midnight.</param>
    private void SelectTimeOfDay(TimeOnly? time)
    {
        var shown = ShownSelection;

        // The selection reports its own time back here, which must not select it again.
        if (Nullable.Equals(time, PickerDayAndTime.TimeOf(shown)))
        {
            return;
        }

        SelectedDate = PickerDayAndTime.WithTime(shown, time, DateOnly.FromDateTime(TimeProvider.GetLocalNow().DateTime), TimeProvider.LocalTimeZone);

        // No time on a selected day means midnight. A day already at midnight does not change, so it reports no time back.
        ShowSelectedDayAndTime();
    }
#endif
}
