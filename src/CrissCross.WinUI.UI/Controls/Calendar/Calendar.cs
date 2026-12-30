// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using WindowsDayOfWeek = Windows.Globalization.DayOfWeek;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows months, years and decades, and lets the user select a day.</summary>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
public partial class Calendar : CalendarView
{
    /// <summary>Property for <see cref="SelectedDate"/>.</summary>
    public static readonly DependencyProperty SelectedDateProperty = DependencyProperty.Register(
        nameof(SelectedDate),
        typeof(DateTimeOffset?),
        typeof(Calendar),
        new(null, static (d, _) => ((Calendar)d).OnSelectedDateChanged()));

    /// <summary>Property for <see cref="SelectedDay"/>.</summary>
    public static readonly DependencyProperty SelectedDayProperty = DependencyProperty.Register(
        nameof(SelectedDay),
        typeof(DateOnly?),
        typeof(Calendar),
        new(null, static (d, e) => ((Calendar)d).SelectDay((DateOnly?)e.NewValue)));

    /// <summary>The first year that the calendar can show.</summary>
    private const int FirstYear = 1602;

    /// <summary>The last year that the calendar can show.</summary>
    private const int LastYear = 9998;

    /// <summary>The last month of a year.</summary>
    private const int LastMonth = 12;

    /// <summary>The last day of the last month.</summary>
    private const int LastDay = 31;

    /// <summary>Stops the copies between the properties and the parts from repeating.</summary>
    private readonly ChangeGate _update = new();

    /// <summary>Initializes a new instance of the <see cref="Calendar"/> class.</summary>
    public Calendar()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(Calendar));
        SelectedDatesChanged += OnSelectedDatesChanged;
    }

    /// <summary>Gets or sets the selected day. The default is null, which means no day is selected.</summary>
    /// <remarks>A day outside the allowed range stays in this property but shows no selection. Set null to clear the selection. A day that the user selects starts at midnight.</remarks>
    public DateTimeOffset? SelectedDate
    {
        get => (DateTimeOffset?)GetValue(SelectedDateProperty);
        set => SetValue(SelectedDateProperty, value);
    }

    /// <summary>Gets or sets the selected day, by the clock time of <see cref="SelectedDate"/>.</summary>
    /// <value>The day, or <see langword="null"/> when no day is selected. A new day keeps the time of day of <see cref="SelectedDate"/>, or starts at midnight.</value>
    public DateOnly? SelectedDay
    {
        get => (DateOnly?)GetValue(SelectedDayProperty);
        set => SetValue(SelectedDayProperty, value);
    }

    /// <summary>Converts a day of the week to the type that the calendar uses.</summary>
    /// <param name="day">The day.</param>
    /// <returns>The same day.</returns>
    internal static WindowsDayOfWeek ToWindowsDay(DayOfWeek day) => (WindowsDayOfWeek)(int)day;

    /// <summary>Removes the time from a date.</summary>
    /// <param name="date">The date.</param>
    /// <returns>Midnight at the start of the same day, in the local time zone.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static DateTimeOffset ToDay(DateTimeOffset date) =>
        CrissCross.ControlRules.LocalDateTimes.WithOffset(DateTime.SpecifyKind(date.Date, DateTimeKind.Unspecified), TimeZoneInfo.Local);

    /// <summary>Moves a date into the range of years that the calendar can show.</summary>
    /// <param name="date">The date.</param>
    /// <returns>The date, or the nearest day that the calendar can show.</returns>
    internal static DateTimeOffset ToShownDate(DateTimeOffset date) => date.Year switch
    {
        < FirstYear => new(FirstYear, 1, 1, 0, 0, 0, TimeSpan.Zero),
        > LastYear => new(LastYear, LastMonth, LastDay, 0, 0, 0, TimeSpan.Zero),
        _ => date,
    };

    /// <summary>Finds the day that the calendar can show as selected.</summary>
    /// <param name="date">The selected date.</param>
    /// <param name="first">The first day of the calendar.</param>
    /// <param name="last">The last day of the calendar.</param>
    /// <returns>The date, or <see langword="null"/> when it is outside the calendar.</returns>
    internal static DateTimeOffset? GetShownSelection(DateTimeOffset? date, DateTimeOffset first, DateTimeOffset last) =>
        date is { } value && value.Date >= first.Date && value.Date <= last.Date ? value : null;

    /// <summary>Limits the days that the user can select.</summary>
    /// <param name="start">The first day.</param>
    /// <param name="end">The last day. An end before the start allows only the start.</param>
    internal void SetRange(DateTimeOffset start, DateTimeOffset end)
    {
        var first = ToShownDate(start);
        var last = ToShownDate(end < start ? start : end);
        if (first == MinDate && last == MaxDate)
        {
            return;
        }

        // The calendar rejects a first day after the last day, even for a moment.
        if (first > MaxDate)
        {
            MaxDate = last;
            MinDate = first;
        }
        else
        {
            MinDate = first;
            MaxDate = last;
        }

        ShowSelectedDate();
    }

    /// <summary>Copies the day of a new <see cref="SelectedDate"/> to <see cref="SelectedDay"/>, then selects it in the calendar.</summary>
    private void OnSelectedDateChanged()
    {
        SetValue(SelectedDayProperty, CrissCross.ControlRules.PickerDayAndTime.DayOf(SelectedDate));
        ShowSelectedDate();
    }

    /// <summary>Moves <see cref="SelectedDate"/> to a day, unless that is the day it is on.</summary>
    /// <param name="day">The day to select, or null to select nothing.</param>
    private void SelectDay(DateOnly? day)
    {
        // The date reports its own day back here, which must not select it again.
        if (Nullable.Equals(day, CrissCross.ControlRules.PickerDayAndTime.DayOf(SelectedDate)))
        {
            return;
        }

        SelectedDate = CrissCross.ControlRules.PickerDayAndTime.WithDay(SelectedDate, day, TimeZoneInfo.Local);
    }

    /// <summary>Selects the day of <see cref="SelectedDate"/>.</summary>
    private void ShowSelectedDate()
    {
        if (!_update.TryEnter())
        {
            return;
        }

        try
        {
            var date = SelectionMode == CalendarViewSelectionMode.None ? null : GetShownSelection(SelectedDate, MinDate, MaxDate);
            if (date is { } same && SelectedDates.Count == 1 && ToDay(SelectedDates[0]) == ToDay(same))
            {
                return;
            }

            SelectedDates.Clear();
            if (date is not { } shown)
            {
                return;
            }

            SelectedDates.Add(shown);
            SetDisplayDate(shown);
        }
        finally
        {
            _update.Exit();
        }
    }

    /// <summary>Stores the day that the user selects.</summary>
    /// <param name="sender">The calendar.</param>
    /// <param name="args">The selection data. The handler does not use it.</param>
    private void OnSelectedDatesChanged(CalendarView sender, CalendarViewSelectedDatesChangedEventArgs args)
    {
        if (_update.IsRunning)
        {
            return;
        }

        if (SelectedDates.Count == 0 && SelectionMode == CalendarViewSelectionMode.Single)
        {
            // A second click on the selected day clears it. The day must stay selected, but the calendar cannot change while it reports.
            _ = DispatcherQueue.TryEnqueue(ShowSelectedDate);
            return;
        }

        // No change runs here, so this one starts.
        _ = _update.TryEnter();
        try
        {
            SelectedDate = SelectedDates.Count > 0 ? ToDay(SelectedDates[0]) : null;
        }
        finally
        {
            _update.Exit();
        }
    }
}
