// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Layout;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A control that lets the user select a date and a time. It shows a date picker and a time picker side by side.</summary>
[System.Diagnostics.DebuggerDisplay("DateTimePicker: {SelectedDate}")]
public class DateTimePicker : global::Avalonia.Controls.StackPanel
{
    /// <summary>Identifies the <see cref="SelectedDate"/> styled property.</summary>
    public static readonly StyledProperty<DateTimeOffset?> SelectedDateProperty =
        AvaloniaProperty.Register<DateTimePicker, DateTimeOffset?>(nameof(SelectedDate));

    /// <summary>Identifies the <see cref="SelectedDay"/> styled property.</summary>
    public static readonly StyledProperty<DateOnly?> SelectedDayProperty =
        AvaloniaProperty.Register<DateTimePicker, DateOnly?>(nameof(SelectedDay));

    /// <summary>Identifies the <see cref="SelectedTimeOfDay"/> styled property.</summary>
    public static readonly StyledProperty<TimeOnly?> SelectedTimeOfDayProperty =
        AvaloniaProperty.Register<DateTimePicker, TimeOnly?>(nameof(SelectedTimeOfDay));

    /// <summary>The child picker for the date.</summary>
    private readonly global::Avalonia.Controls.DatePicker _datePicker;

    /// <summary>The child picker for the time.</summary>
    private readonly global::Avalonia.Controls.TimePicker _timePicker;

    /// <summary>Whether the pickers and <see cref="SelectedDate"/> are being matched.</summary>
    private UpdateState _state;

    /// <summary>Initializes a new instance of the <see cref="DateTimePicker"/> class.</summary>
    public DateTimePicker()
    {
        const double defaultSpacing = 4.0;

        Orientation = Orientation.Horizontal;
        Spacing = defaultSpacing;

        _datePicker = new();
        _timePicker = new();

        Children.Add(_datePicker);
        Children.Add(_timePicker);

        _datePicker.SelectedDateChanged += (_, _) => UpdateSelectedDate();
        _timePicker.SelectedTimeChanged += (_, _) => UpdateSelectedDate();
    }

    /// <summary>
    /// Gets or sets the selected date and time. The pickers show the value that is set. When the user changes a picker, the value is rebuilt from both pickers,
    /// using the offset of the picked date. It becomes null if either picker has no selection.
    /// </summary>
    public DateTimeOffset? SelectedDate
    {
        get => GetValue(SelectedDateProperty);
        set => SetValue(SelectedDateProperty, value);
    }

    /// <summary>Gets or sets the clock that gives today and the local time zone to a day or a time of day that is set.</summary>
    /// <value>The clock. The default is the system clock.</value>
    public TimeProvider TimeProvider { get; set; } = TimeProvider.System;

    /// <summary>Gets or sets the day of the selection, by its clock time. A new day keeps the selected time of day, and no day selects nothing.</summary>
    public DateOnly? SelectedDay
    {
        get => GetValue(SelectedDayProperty);
        set => SetValue(SelectedDayProperty, value);
    }

    /// <summary>
    /// Gets or sets the time of day of the selection, by its clock time. A new time keeps the selected day, and is put on
    /// today when no day is selected.
    /// </summary>
    public TimeOnly? SelectedTimeOfDay
    {
        get => GetValue(SelectedTimeOfDayProperty);
        set => SetValue(SelectedTimeOfDayProperty, value);
    }

    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == SelectedDayProperty)
        {
            SelectDay();
            return;
        }

        if (change.Property == SelectedTimeOfDayProperty)
        {
            SelectTimeOfDay();
            return;
        }

        if (change.Property != SelectedDateProperty)
        {
            return;
        }

        SetCurrentValue(SelectedDayProperty, PickerDayAndTime.DayOf(SelectedDate));
        SetCurrentValue(SelectedTimeOfDayProperty, PickerDayAndTime.TimeOf(SelectedDate));
        ShowSelection();
    }

    /// <summary>Moves the selection to the selected day, unless that is the day it is on.</summary>
    private void SelectDay()
    {
        // The selection reports its own day back here, which must not select it again.
        if (Nullable.Equals(SelectedDay, PickerDayAndTime.DayOf(SelectedDate)))
        {
            return;
        }

        SetCurrentValue(SelectedDateProperty, PickerDayAndTime.WithDay(SelectedDate, SelectedDay, TimeProvider.LocalTimeZone));
    }

    /// <summary>Moves the selection to the selected time of day, unless that is the time it is at.</summary>
    private void SelectTimeOfDay()
    {
        // The selection reports its own time back here, which must not select it again.
        if (Nullable.Equals(SelectedTimeOfDay, PickerDayAndTime.TimeOf(SelectedDate)))
        {
            return;
        }

        SetCurrentValue(
            SelectedDateProperty,
            PickerDayAndTime.WithTime(SelectedDate, SelectedTimeOfDay, DateOnly.FromDateTime(TimeProvider.GetLocalNow().DateTime), TimeProvider.LocalTimeZone));

        // No time on a selected day means midnight. A day already at midnight does not change, so it reports no time back.
        SetCurrentValue(SelectedTimeOfDayProperty, PickerDayAndTime.TimeOf(SelectedDate));
    }

    /// <summary>Shows the selection in the two child pickers.</summary>
    private void ShowSelection()
    {
        if (_state.IsUpdating)
        {
            return;
        }

        _state = new(true);
        try
        {
            _datePicker.SelectedDate = SelectedDate;
            _timePicker.SelectedTime = SelectedDate?.TimeOfDay;
        }
        finally
        {
            _state = default;
        }
    }

    /// <summary>Rebuilds <see cref="SelectedDate"/> from the two child pickers.</summary>
    private void UpdateSelectedDate()
    {
        if (_state.IsUpdating)
        {
            return;
        }

        _state = new(true);
        try
        {
            DateTimeOffset? moment = null;
            if (_datePicker.SelectedDate is { } date && _timePicker.SelectedTime is { } time)
            {
                moment = new DateTimeOffset(date.Year, date.Month, date.Day, time.Hours, time.Minutes, time.Seconds, date.Offset);
            }

            SetCurrentValue(SelectedDateProperty, moment);
        }
        finally
        {
            _state = default;
        }
    }
}
