// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;

namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;

namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using CrissCross.Reactive.WPF.UI.Converters;

namespace CrissCross.Reactive.WPF.UI.Controls;
#else
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using CrissCross.WPF.UI.Converters;

namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public partial class CalendarDatePicker
{
#if NET
    /// <summary>Property for <see cref="SelectedDay"/>.</summary>
    public static readonly DependencyProperty SelectedDayProperty = DependencyProperty.Register(
        nameof(SelectedDay),
        typeof(DateOnly?),
        typeof(CalendarDatePicker),
        new(null, static (d, e) => ((CalendarDatePicker)d).SelectDay((DateOnly?)e.NewValue)));
#endif

    /// <summary>The values that change while the instance is in use.</summary>
    private CalendarDatePickerState _state;

    /// <summary>Gets or sets a value indicating whether the calendar highlights today. The default is false.</summary>
    public bool IsTodayHighlighted
    {
        get => (bool)GetValue(IsTodayHighlightedProperty);
        set => SetValue(IsTodayHighlightedProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets a value indicating whether the calendar popup is open.</summary>
    [Bindable(true)]
    public bool IsCalendarOpen
    {
        get => (bool)GetValue(IsCalendarOpenProperty);
        set => SetValue(IsCalendarOpenProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets the first day shown in each week. The default comes from the current culture.</summary>
    public DayOfWeek FirstDayOfWeek
    {
        get => (DayOfWeek)GetValue(FirstDayOfWeekProperty);
        set => SetValue(FirstDayOfWeekProperty, value);
    }

    /// <summary>Gets or sets the selected date. The default is null, which means no date is selected.</summary>
    [Bindable(true)]
    public DateTimeOffset? Date
    {
        get => (DateTimeOffset?)GetValue(DateProperty);
        set => SetValue(DateProperty, value);
    }

#if NET
    /// <summary>Gets or sets the selected day, by the clock time of <see cref="Date"/>.</summary>
    /// <value>The selected day, or <see langword="null"/> when nothing is selected. A new day keeps the time of day of <see cref="Date"/>.</value>
    [Bindable(true)]
    public DateOnly? SelectedDay
    {
        get => (DateOnly?)GetValue(SelectedDayProperty);
        set => SetValue(SelectedDayProperty, value);
    }

    /// <summary>Copies the day of <see cref="Date"/> to <see cref="SelectedDay"/>.</summary>
    private void ShowSelectedDay() =>
#if CRISSCROSS_WINUI
        SetValue(SelectedDayProperty, CrissCross.ControlRules.PickerDayAndTime.DayOf(Date));
#else
        SetCurrentValue(SelectedDayProperty, CrissCross.ControlRules.PickerDayAndTime.DayOf(Date));
#endif

    /// <summary>Moves <see cref="Date"/> to a day, unless that is the day it is on.</summary>
    /// <param name="day">The day to select, or null to select nothing.</param>
    private void SelectDay(DateOnly? day)
    {
        // The date reports its own day back here, which must not select it again.
        if (Nullable.Equals(day, CrissCross.ControlRules.PickerDayAndTime.DayOf(Date)))
        {
            return;
        }

        Date = CrissCross.ControlRules.PickerDayAndTime.WithDay(Date, day, TimeZoneInfo.Local);
    }
#endif
}
