// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Opens a calendar from a button so the user can choose a date.</summary>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
[Microsoft.UI.Xaml.Data.Bindable]
public partial class CalendarDatePicker : Microsoft.UI.Xaml.Controls.Button
{
    /// <summary>Property for <see cref="IsCalendarOpen"/>.</summary>
    public static readonly DependencyProperty IsCalendarOpenProperty = DependencyProperty.Register(
        nameof(IsCalendarOpen),
        typeof(bool),
        typeof(CalendarDatePicker),
        new(false, static (d, _) => ((CalendarDatePicker)d).UpdatePopup()));

    /// <summary>Property for <see cref="IsTodayHighlighted"/>.</summary>
    public static readonly DependencyProperty IsTodayHighlightedProperty = DependencyProperty.Register(
        nameof(IsTodayHighlighted),
        typeof(bool),
        typeof(CalendarDatePicker),
        new(ControlDefaults.IsTodayHighlighted, static (d, _) => ((CalendarDatePicker)d).UpdateCalendar()));

    /// <summary>Property for <see cref="Date"/>.</summary>
    public static readonly DependencyProperty DateProperty = DependencyProperty.Register(
        nameof(Date),
        typeof(DateTimeOffset?),
        typeof(CalendarDatePicker),
        new(null, static (d, _) => ((CalendarDatePicker)d).OnDateChanged()));

    /// <summary>Property for <see cref="FirstDayOfWeek"/>.</summary>
    public static readonly DependencyProperty FirstDayOfWeekProperty = DependencyProperty.Register(
        nameof(FirstDayOfWeek),
        typeof(DayOfWeek),
        typeof(CalendarDatePicker),
        new(DateTimeHelper.GetCurrentDateFormat().FirstDayOfWeek, static (d, _) => ((CalendarDatePicker)d).UpdateCalendar()));

    /// <summary>The space between the button and the calendar.</summary>
    private const double PopupGap = 1D;

    /// <summary>Stops the copies between the properties and the parts from repeating.</summary>
    private readonly ChangeGate _update = new();

    /// <summary>Initializes a new instance of the <see cref="CalendarDatePicker"/> class.</summary>
    public CalendarDatePicker()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(CalendarDatePicker));
        Click += static (sender, _) => ((CalendarDatePicker)sender).ToggleCalendar();
        Unloaded += UnloadedEvents.Create<CalendarDatePicker>(static element => element.IsCalendarOpen = false);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        // An icon can have only one parent, so each picker needs its own instead of one from the style.
        if (Icon is null && ReadLocalValue(IconProperty) == DependencyProperty.UnsetValue)
        {
            Icon = new SymbolIcon { Symbol = SymbolRegular.CalendarRtl24 };
        }

        base.OnApplyTemplate();
        UpdateIconState();
    }

    /// <summary>Moves keyboard focus to the calendar when the popup opens.</summary>
    /// <param name="sender">The popup that opened.</param>
    /// <param name="e">The open notification. The handler does not use it.</param>
    protected virtual void OnPopupOpened(object? sender, object e)
    {
        if (sender is not Popup { Child: Control child })
        {
            return;
        }

        _ = child.Focus(FocusState.Programmatic);
    }

    /// <summary>Closes the popup after the calendar selection changes, if the popup is open.</summary>
    /// <param name="sender">The calendar whose selection changed.</param>
    /// <param name="e">The selection change. The handler does not use its contents.</param>
    protected virtual void OnSelectedDatesChanged(object? sender, CalendarViewSelectedDatesChangedEventArgs e) => IsCalendarOpen = false;

    /// <summary>Opens the calendar, or closes it when it is open.</summary>
    private void ToggleCalendar() => IsCalendarOpen = !IsCalendarOpen;

    /// <summary>Shows or hides the popup to match <see cref="IsCalendarOpen"/>.</summary>
    private void UpdatePopup()
    {
        if (!IsCalendarOpen)
        {
            if (_state.Popup is not null)
            {
                _state.Popup.IsOpen = false;
            }

            return;
        }

        if (XamlRoot is null)
        {
            // A popup needs a window, so a picker outside of one opens when it loads.
            Loaded += OnLoadedWhileOpen;
            return;
        }

        InitializePopup();
        UpdateCalendar();
        _state.Calendar!.RequestedTheme = ActualTheme;
        _state.Popup!.XamlRoot = XamlRoot;
        _state.Popup.IsOpen = true;
    }

    /// <summary>Opens the calendar that was requested before the picker had a window.</summary>
    /// <param name="sender">The picker.</param>
    /// <param name="e">The load data. The handler does not use it.</param>
    private void OnLoadedWhileOpen(object sender, RoutedEventArgs e)
    {
        Loaded -= OnLoadedWhileOpen;
        UpdatePopup();
    }

    /// <summary>Creates the popup and its calendar on demand.</summary>
    private void InitializePopup()
    {
        if (_state.Popup is not null)
        {
            return;
        }

        Calendar? calendar = new();
        _state = _state with { Calendar = calendar };
        _state.Calendar.SelectedDatesChanged += OnCalendarSelectionChanged;
        Popup? popup = new()
        {
            PlacementTarget = this,
            DesiredPlacement = PopupPlacementMode.BottomEdgeAlignedLeft,
            Child = _state.Calendar,
            IsLightDismissEnabled = true,
            ShouldConstrainToRootBounds = false,
            VerticalOffset = PopupGap,
        };
        _state = _state with { Popup = popup };
        _state.Popup.Opened += OnPopupOpened;
        _state.Popup.Closed += (_, _) => IsCalendarOpen = false;
    }

    /// <summary>Shows a new date in the calendar and in <see cref="SelectedDay"/>.</summary>
    private void OnDateChanged()
    {
        UpdateCalendar();
        ShowSelectedDay();
    }

    /// <summary>Shows the date, the highlight of today and the first day of the week in the calendar.</summary>
    private void UpdateCalendar()
    {
        if (_state.Calendar is null || !_update.TryEnter())
        {
            return;
        }

        try
        {
            _state.Calendar.IsTodayHighlighted = IsTodayHighlighted;
            _state.Calendar.FirstDayOfWeek = Calendar.ToWindowsDay(FirstDayOfWeek);
            _state.Calendar.SelectedDate = Date;
        }
        finally
        {
            _update.Exit();
        }
    }

    /// <summary>Stores the date that the user selects.</summary>
    /// <param name="sender">The calendar.</param>
    /// <param name="args">The selection data.</param>
    private void OnCalendarSelectionChanged(CalendarView sender, CalendarViewSelectedDatesChangedEventArgs args)
    {
        if (sender.SelectedDates.Count == 0 || !_update.TryEnter())
        {
            return;
        }

        try
        {
            var day = Calendar.ToDay(sender.SelectedDates[0]);
            if (Date is { } date && Calendar.ToDay(date) == day)
            {
                return;
            }

            Date = day;
        }
        finally
        {
            _update.Exit();
        }

        OnSelectedDatesChanged(sender, args);
    }
}
