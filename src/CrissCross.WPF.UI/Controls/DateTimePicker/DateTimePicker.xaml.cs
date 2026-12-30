// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using CrissCross.ControlRules;
using SystemTimeProvider = System.TimeProvider;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Lets the user choose a calendar date and time from a popup.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public partial class DateTimePicker : UserControl
{
    /// <summary>Initializes a new instance of the <see cref="DateTimePicker"/> class.</summary>
    public DateTimePicker()
    {
        InitializeComponent();
        CalDisplay.SelectedDatesChanged += CalDisplay_SelectedDatesChanged;
        CalDisplay.PreviewMouseUp += DateTimePickerCallbacks.CalDisplayPreviewMouseUp;
    }

    /// <summary>Reads the number a time field has selected.</summary>
    /// <param name="selected">The selected item, or null when nothing is selected.</param>
    /// <returns>The text of the item, or zero when there is none.</returns>
    internal static string ItemText(object? selected) => (selected as ComboBoxItem)?.Content?.ToString() ?? "0";

    /// <summary>Reads the time the two lists show. A list the template has not made yet counts as zero.</summary>
    /// <param name="hours">The hour list.</param>
    /// <param name="minutes">The minute list.</param>
    /// <returns>The time.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static TimeSpan SelectedTime(Selector? hours, Selector? minutes) =>
        TimeSpan.Parse($"{ItemText(hours?.SelectedItem)}:{ItemText(minutes?.SelectedItem)}");

    /// <summary>Updates the selection from the popup controls and closes the popup.</summary>
    /// <param name="sender">The button that requested the save.</param>
    /// <param name="e">The routed click event data.</param>
    protected void SaveTime_Click(object sender, RoutedEventArgs e)
    {
        CalDisplay_SelectedDatesChanged(SaveTime, EventArgs.Empty);
        PopUpCalendarButton.IsChecked = false;
    }

    /// <summary>The default and the change callback of the selected date.</summary>
    /// <returns>The metadata.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static FrameworkPropertyMetadata SelectedDateMetadata() =>
        new(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, DateTimePickerCallbacks.SelectionShown);

    /// <summary>The default and the change callback of the start of the range.</summary>
    /// <returns>The metadata.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static PropertyMetadata DisplayDateStartMetadata() =>
        new(DateTimeOffset.MinValue, DateTimePickerCallbacks.RangeChanged);

    /// <summary>The default and the change callback of the end of the range.</summary>
    /// <returns>The metadata.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static PropertyMetadata DisplayDateEndMetadata() =>
        new(ControlDefaults.DisplayDateEnd, DateTimePickerCallbacks.RangeChanged);

    /// <summary>Ensures the display date range is valid.</summary>
    private void CoerceDisplayDateRange() =>
        DisplayDateEnd = DisplayDateStart > DisplayDateEnd ? DisplayDateStart : DisplayDateEnd;

    /// <summary>Ensures the selected date remains within the display range.</summary>
    private void CoerceSelectedDate()
    {
        if (SelectedDate is not { } selected)
        {
            return;
        }

        SelectedDate = PickerTimes.Limit(selected, DisplayDateStart, DisplayDateEnd);
    }

    /// <summary>Combines the calendar day with the adjusted clock time and selects the result.</summary>
    /// <param name="sender">The control that triggered the update, if any.</param>
    /// <param name="e">The data for the triggering event.</param>
    private void CalDisplay_SelectedDatesChanged(object? sender, EventArgs e)
    {
        // The calendar has no day after the user clears its selection, and there is then nothing to combine.
        if (CalDisplay.SelectedDate is not { } selectedDate)
        {
            return;
        }

        SelectedDate = new(PickerTimes.NotInThePast(selectedDate, GetSelectedTime(), TimeProvider.GetLocalNow().DateTime));
    }

    /// <summary>Reads the hour and minute fields.</summary>
    /// <returns>The selected time of day. Each unselected field contributes zero.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private TimeSpan GetSelectedTime() => SelectedTime(Hours, Min);

    /// <summary>Updates the displayed selection when the hour or minute changes.</summary>
    /// <param name="sender">The time selector whose value changed.</param>
    /// <param name="e">The selection change data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void Time_SelectionChanged(object sender, SelectionChangedEventArgs e) =>
        CalDisplay_SelectedDatesChanged(sender, e);

    /// <summary>Provides static callbacks used by dependency properties and mouse events.</summary>
    private static class DateTimePickerCallbacks
    {
        /// <summary>Follows a change to either boundary of the range.</summary>
        internal static readonly PropertyChangedCallback RangeChanged = DateChanged;

        /// <summary>Writes the selected date in the box, which is empty while no date is selected.</summary>
        internal static readonly PropertyChangedCallback SelectionShown = static (d, e) =>
        {
            var picker = (DateTimePicker)d;
            picker.DateDisplay.Text = ((DateTimeOffset?)e.NewValue)?.DateTime.ToString(DateTimeFormat) ?? string.Empty;
#if NET
            picker.ShowSelectedDayAndTime();
#endif
        };

        /// <summary>Releases an active calendar capture when the mouse button is released.</summary>
        /// <param name="sender">The event sender.</param>
        /// <param name="e">The mouse event arguments.</param>
        internal static void CalDisplayPreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            if (Mouse.Captured is not CalendarItem)
            {
                return;
            }

            _ = Mouse.Capture(null);
        }

        /// <summary>Coerces dates when a range boundary changes.</summary>
        /// <param name="d">The source dependency object.</param>
        /// <param name="e">The property change arguments.</param>
        private static void DateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            _ = e;
            var dateTimePicker = (DateTimePicker)d;

            dateTimePicker.CoerceDisplayDateRange();
            dateTimePicker.CoerceSelectedDate();
            dateTimePicker.CalDisplay_SelectedDatesChanged(null, EventArgs.Empty);
        }
    }
}
