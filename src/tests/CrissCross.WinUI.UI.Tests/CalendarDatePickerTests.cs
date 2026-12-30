// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Media;
using WindowsDayOfWeek = Windows.Globalization.DayOfWeek;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the calendar that <see cref="CalendarDatePicker"/> opens.</summary>
public sealed class CalendarDatePickerTests
{
    /// <summary>The distance of the second date from the first.</summary>
    private const int DaysLater = 10;

    /// <summary>The opened calendar follows the date, the first weekday and the today highlight, and opens again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OpenedCalendar_FollowsThePickerAndReopens()
    {
        var first = new DateTimeOffset(2024, 5, 10, 12, 0, 0, TimeSpan.Zero);
        var second = first.AddDays(DaysLater);
        var picker = new CalendarDatePicker { Date = first, FirstDayOfWeek = DayOfWeek.Monday, IsTodayHighlighted = true };
        var seen = string.Empty;

        await TestWindow.Show(picker, async () =>
        {
            picker.IsCalendarOpen = true;
            var calendar = await OpenCalendar(picker);
            var copied = $"{calendar.SelectedDate == first} {calendar.FirstDayOfWeek == WindowsDayOfWeek.Monday} {calendar.IsTodayHighlighted}";

            picker.Date = second;
            picker.FirstDayOfWeek = DayOfWeek.Sunday;
            picker.IsTodayHighlighted = false;
            var changed = $"{calendar.SelectedDate == second} {calendar.FirstDayOfWeek == WindowsDayOfWeek.Sunday} {calendar.IsTodayHighlighted}";

            picker.IsCalendarOpen = false;
            _ = await TestWindow.WaitUntil(() => VisualTreeHelper.GetOpenPopupsForXamlRoot(picker.XamlRoot).Count == 0);
            picker.IsCalendarOpen = true;
            var again = await OpenCalendar(picker);
            seen = $"{copied}|{changed}|{ReferenceEquals(again, calendar)} {again.SelectedDate == second}";
            picker.IsCalendarOpen = false;
        });

        await Assert.That(seen).IsEqualTo("True True True|True True False|True True");
    }

    /// <summary>Waits for the calendar of a picker to be on screen.</summary>
    /// <param name="picker">The picker.</param>
    /// <returns>The calendar.</returns>
    /// <exception cref="InvalidOperationException">No calendar opened.</exception>
    private static async Task<Calendar> OpenCalendar(CalendarDatePicker picker)
    {
        Calendar? calendar = null;
        _ = await TestWindow.WaitUntil(() =>
        {
            foreach (var popup in VisualTreeHelper.GetOpenPopupsForXamlRoot(picker.XamlRoot))
            {
                calendar = popup.Child as Calendar ?? calendar;
            }

            return calendar is not null;
        });
        return calendar ?? throw new InvalidOperationException("The calendar did not open.");
    }
}
