// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using NativeComboBox = Microsoft.UI.Xaml.Controls.ComboBox;
using NativeTextBlock = Microsoft.UI.Xaml.Controls.TextBlock;
using NativeToggleButton = Microsoft.UI.Xaml.Controls.Primitives.ToggleButton;
using SystemTimeProvider = System.TimeProvider;
#if REACTIVELIST_REACTIVE
using Calendar = CrissCross.Reactive.WinUI.UI.Controls.Calendar;
#else
using Calendar = CrissCross.WinUI.UI.Controls.Calendar;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Lets the user choose a date and time from a popup calendar with hour and minute fields.</summary>
[TemplatePart(Name = TogglePart, Type = typeof(NativeToggleButton))]
[TemplatePart(Name = DisplayPart, Type = typeof(NativeTextBlock))]
[TemplatePart(Name = PopupPart, Type = typeof(Popup))]
[TemplatePart(Name = CalendarPart, Type = typeof(Calendar))]
[TemplatePart(Name = HoursPart, Type = typeof(NativeComboBox))]
[TemplatePart(Name = MinutesPart, Type = typeof(NativeComboBox))]
[TemplatePart(Name = SavePart, Type = typeof(ButtonBase))]
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
public partial class DateTimePicker : Control
{
    /// <summary>The name of the button in the template.</summary>
    private const string TogglePart = "PART_Toggle";

    /// <summary>The name of the date and time text in the template.</summary>
    private const string DisplayPart = "PART_Display";

    /// <summary>The name of the popup in the template.</summary>
    private const string PopupPart = "PART_Popup";

    /// <summary>The name of the calendar in the template.</summary>
    private const string CalendarPart = "PART_Calendar";

    /// <summary>The name of the hour list in the template.</summary>
    private const string HoursPart = "PART_Hours";

    /// <summary>The name of the minute list in the template.</summary>
    private const string MinutesPart = "PART_Minutes";

    /// <summary>The name of the button that saves the time in the template.</summary>
    private const string SavePart = "PART_Save";

    /// <summary>The hours in a day.</summary>
    private const int HoursInDay = 24;

    /// <summary>The minutes in an hour.</summary>
    private const int MinutesInHour = 60;

    /// <summary>The step between the choices in the minute list.</summary>
    private const int MinuteStep = 5;

    /// <summary>The hour that the list shows while nothing is selected.</summary>
    private const int InitialHour = 8;

    /// <summary>Stops the copies between the properties and the parts from repeating.</summary>
    private readonly ChangeGate _update = new();

    /// <summary>Stops an adjustment of the range from repeating.</summary>
    private readonly ChangeGate _rangeUpdate = new();

    /// <summary>The values that change.</summary>
    private DateTimePickerState _state;

    /// <summary>Initializes a new instance of the <see cref="DateTimePicker"/> class.</summary>
    /// <remarks>Nothing is selected at first. The time lists start at 8:00 for the first day the user picks.</remarks>
    public DateTimePicker() => DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(DateTimePicker));

    /// <summary>Combines a day and a time, and moves a time that has passed today to the next whole hour.</summary>
    /// <param name="day">The selected day.</param>
    /// <param name="time">The selected time of day.</param>
    /// <param name="now">The current local time.</param>
    /// <returns>The date and time. After 23:00 the next whole hour is midnight of the next day.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static DateTime Combine(DateOnly day, TimeOnly time, DateTime now) =>
        CrissCross.ControlRules.PickerTimes.NotInThePast(day.ToDateTime(TimeOnly.MinValue), time.ToTimeSpan(), now);

    /// <summary>Checks whether the parts already show a selection, so that a report from them is not input from the user.</summary>
    /// <param name="selection">The selected local time.</param>
    /// <param name="day">The day in the calendar.</param>
    /// <param name="time">The time in the lists.</param>
    /// <returns><see langword="true"/> when the day, the hour and the minute step match.</returns>
    internal static bool IsShown(DateTime selection, DateOnly day, TimeOnly time) =>
        day == DateOnly.FromDateTime(selection)
        && time.Hour == selection.Hour
        && time.Minute == selection.Minute - (selection.Minute % MinuteStep);

    /// <summary>Adds the offset of a time zone to a local time.</summary>
    /// <param name="local">The local time.</param>
    /// <param name="timeZone">The time zone.</param>
    /// <returns>The time with its offset.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static DateTimeOffset ToOffset(DateTime local, TimeZoneInfo timeZone) => CrissCross.ControlRules.LocalDateTimes.WithOffset(local, timeZone);

    /// <summary>Moves a date into a range.</summary>
    /// <param name="date">The date.</param>
    /// <param name="start">The earliest result.</param>
    /// <param name="end">The latest result. The start wins when the end is before it.</param>
    /// <returns>The date, or the nearest limit.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static DateTimeOffset Limit(DateTimeOffset date, DateTimeOffset start, DateTimeOffset end) =>
        CrissCross.ControlRules.PickerTimes.Limit(date, start, end);

    /// <summary>Updates the selection from the popup controls and closes the popup.</summary>
    /// <param name="sender">The button that requested the save.</param>
    /// <param name="e">The click event data.</param>
    protected void SaveTime_Click(object sender, RoutedEventArgs e)
    {
        ReadParts();
        _state.Popup?.IsOpen = false;
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        DetachParts();
        _state = _state with
        {
            Toggle = GetTemplateChild(TogglePart) as NativeToggleButton,
            Display = GetTemplateChild(DisplayPart) as NativeTextBlock,
            Popup = GetTemplateChild(PopupPart) as Popup,
            Calendar = GetTemplateChild(CalendarPart) as Calendar,
            Hours = GetTemplateChild(HoursPart) as NativeComboBox,
            Minutes = GetTemplateChild(MinutesPart) as NativeComboBox,
            Save = GetTemplateChild(SavePart) as ButtonBase,
        };
        FillList(_state.Hours, HoursInDay, 1);
        FillList(_state.Minutes, MinutesInHour, MinuteStep);
        ShowSelection();
        AttachParts();
    }

    /// <summary>Adds the numbers from zero to an empty list.</summary>
    /// <param name="list">The list, or <see langword="null"/> when the template has none.</param>
    /// <param name="limit">The first number that is too large.</param>
    /// <param name="step">The difference between two numbers.</param>
    private static void FillList(NativeComboBox? list, int limit, int step)
    {
        if (list is null || list.Items.Count > 0)
        {
            return;
        }

        for (var number = 0; number < limit; number += step)
        {
            list.Items.Add(number.ToString(CultureInfo.InvariantCulture));
        }
    }

    /// <summary>The default and the change callback of the selected date.</summary>
    /// <returns>The metadata.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static PropertyMetadata SelectedDateMetadata() =>
        new(null, static (d, _) => ((DateTimePicker)d).OnSelectedDateChanged());

    /// <summary>The default and the change callback of the start of the range.</summary>
    /// <returns>The metadata.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static PropertyMetadata DisplayDateStartMetadata() =>
        new(DateTimeOffset.MinValue, static (d, _) => ((DateTimePicker)d).OnRangeChanged());

    /// <summary>The default and the change callback of the end of the range.</summary>
    /// <returns>The metadata.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static PropertyMetadata DisplayDateEndMetadata() =>
        new(CrissCross.ControlRules.ControlDefaults.DisplayDateEnd, static (d, _) => ((DateTimePicker)d).OnRangeChanged());

    /// <summary>Starts to follow the parts of a new template.</summary>
    private void AttachParts()
    {
        _state.Toggle?.Checked += OnToggleChecked;
        _state.Calendar?.SelectedDatesChanged += OnCalendarSelectionChanged;
        _state.Hours?.SelectionChanged += OnTimeSelectionChanged;
        _state.Minutes?.SelectionChanged += OnTimeSelectionChanged;
        _state.Save?.Click += SaveTime_Click;
        _state.Popup?.PlacementTarget = this;
        _state.Popup?.Closed += OnPopupClosed;
    }

    /// <summary>Stops following the parts of the old template.</summary>
    private void DetachParts()
    {
        _state.Toggle?.Checked -= OnToggleChecked;
        _state.Calendar?.SelectedDatesChanged -= OnCalendarSelectionChanged;
        _state.Hours?.SelectionChanged -= OnTimeSelectionChanged;
        _state.Minutes?.SelectionChanged -= OnTimeSelectionChanged;
        _state.Save?.Click -= SaveTime_Click;
        _state.Popup?.Closed -= OnPopupClosed;
        _state.Popup?.IsOpen = false;
    }

    /// <summary>Keeps a new selection in the range and shows it.</summary>
    private void OnSelectedDateChanged()
    {
        if (SelectedDate is { } selected)
        {
            var limited = Limit(selected, DisplayDateStart, DisplayDateEnd);
            if (limited != selected)
            {
                // The limited date arrives here again.
                SelectedDate = limited;
                return;
            }
        }

        ShowSelection();
        ShowSelectedDayAndTime();
    }

    /// <summary>Moves the end to the start when needed, and keeps the selection in the new range.</summary>
    private void OnRangeChanged()
    {
        if (!_rangeUpdate.TryEnter())
        {
            return;
        }

        try
        {
            if (DisplayDateEnd < DisplayDateStart)
            {
                DisplayDateEnd = DisplayDateStart;
            }
        }
        finally
        {
            _rangeUpdate.Exit();
        }

        OnSelectedDateChanged();
    }

    /// <summary>Shows the selection in the text, the calendar and the lists.</summary>
    private void ShowSelection()
    {
        if (!_update.TryEnter())
        {
            return;
        }

        try
        {
            DateTimeOffset? shown;
            do
            {
                // A change handler of a part can select another date while the parts update, so they update again.
                shown = SelectedDate;
                DateTimeOffset? local = shown is { } selected ? TimeZoneInfo.ConvertTime(selected, TimeProvider.LocalTimeZone) : null;
                ShowTime(local);
                _state.Calendar?.SetRange(DisplayDateStart, DisplayDateEnd);
                _state.Calendar?.SelectedDate = local;
            }
            while (!Nullable.Equals(shown, SelectedDate));
        }
        finally
        {
            _update.Exit();
        }
    }

    /// <summary>Shows a time in the text and the lists.</summary>
    /// <param name="local">The local time, or <see langword="null"/> when nothing is selected.</param>
    private void ShowTime(DateTimeOffset? local)
    {
        _state.Display?.Text = local?.ToString(DateTimeFormat, CultureInfo.CurrentCulture) ?? string.Empty;
        _state.Hours?.SelectedIndex = local?.Hour ?? InitialHour;
        _state.Minutes?.SelectedIndex = (local?.Minute ?? 0) / MinuteStep;
    }

    /// <summary>Selects a day and a time that the user chose, unless the selection already shows them.</summary>
    /// <param name="day">The day in the calendar.</param>
    /// <returns>Whether the selection changes.</returns>
    private bool SelectParts(DateOnly day)
    {
        var time = new TimeOnly(Math.Max(0, _state.Hours?.SelectedIndex ?? 0), Math.Max(0, _state.Minutes?.SelectedIndex ?? 0) * MinuteStep);
        if (SelectedDate is { } selected && IsShown(TimeZoneInfo.ConvertTime(selected, TimeProvider.LocalTimeZone).DateTime, day, time))
        {
            return false;
        }

        var local = Combine(day, time, TimeProvider.GetLocalNow().DateTime);
        SelectedDate = ToOffset(local, TimeProvider.LocalTimeZone);
        return true;
    }

    /// <summary>Selects the day and the time that the parts show.</summary>
    private void ReadParts()
    {
        if (_update.IsRunning || _state.Calendar is null)
        {
            return;
        }

        if (_state.Calendar.SelectedDates.Count > 0)
        {
            if (!SelectParts(DateOnly.FromDateTime(_state.Calendar.SelectedDates[0].Date)))
            {
                return;
            }
        }
        else if (SelectedDate is null)
        {
            // Without a day there is nothing to select, and the time the user chose stays in the lists.
            return;
        }

        // The selection can equal the old one after an adjustment, and then the parts still show the user's input.
        ShowSelection();
    }

    /// <summary>Opens the popup.</summary>
    /// <param name="sender">The button.</param>
    /// <param name="e">The check data. The handler does not use it.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnToggleChecked(object sender, RoutedEventArgs e) => _state.Popup?.IsOpen = true;

    /// <summary>Resets the button when the popup closes.</summary>
    /// <param name="sender">The popup.</param>
    /// <param name="e">The event data. The handler does not use it.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnPopupClosed(object? sender, object e) => _state.Toggle?.IsChecked = false;

    /// <summary>Uses a day that the user selects.</summary>
    /// <param name="sender">The calendar.</param>
    /// <param name="args">The selection data. The handler does not use it.</param>
    /// <remarks>The calendar cannot change its selection while it reports one, so the picker waits until it has finished.</remarks>
    private void OnCalendarSelectionChanged(CalendarView sender, CalendarViewSelectedDatesChangedEventArgs args)
    {
        if (_update.IsRunning)
        {
            return;
        }

        _ = DispatcherQueue.TryEnqueue(ReadParts);
    }

    /// <summary>Uses an hour or a minute that the user selects.</summary>
    /// <param name="sender">The list.</param>
    /// <param name="e">The selection data. The handler does not use it.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnTimeSelectionChanged(object sender, SelectionChangedEventArgs e) => ReadParts();
}
