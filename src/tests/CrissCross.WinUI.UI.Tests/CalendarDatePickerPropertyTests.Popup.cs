// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using Picker = CrissCross.Reactive.WinUI.UI.Controls.CalendarDatePicker;
using PopupCalendar = CrissCross.Reactive.WinUI.UI.Controls.Calendar;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Picker = CrissCross.WinUI.UI.Controls.CalendarDatePicker;
using PopupCalendar = CrissCross.WinUI.UI.Controls.Calendar;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the popup of a shown <c>CalendarDatePicker</c>.</summary>
public sealed partial class CalendarDatePickerPropertyTests
{
    /// <summary>The hour of the day that is picked.</summary>
    private const int PickedHour = 12;

    /// <summary>The hour that a selected date keeps.</summary>
    private const int KeptHour = 15;

    /// <summary>A click opens the calendar, and the next click closes it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Click_OpensAndThenClosesTheCalendar()
    {
        var picker = new Picker();
        var opened = false;
        var closed = false;
        await TestWindow.Show(picker, async () =>
        {
            PartTemplates.Click(picker);
            opened = await TestWindow.WaitUntil(() => picker.IsCalendarOpen && ShownCalendar(picker) is not null);
            PartTemplates.Click(picker);
            closed = await TestWindow.WaitUntil(() => !picker.IsCalendarOpen && ShownCalendar(picker) is null);
        });

        await Assert.That(opened).IsTrue();
        await Assert.That(closed).IsTrue();
    }

    /// <summary>A calendar that was asked for before the picker had a window opens once it has one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsCalendarOpen_SetOutsideAWindow_OpensWhenLoaded()
    {
        var picker = new Picker { IsCalendarOpen = true };
        var opened = false;

        await TestWindow.Show(picker, async () => opened = await TestWindow.WaitUntil(() => ShownCalendar(picker) is not null));

        await Assert.That(opened).IsTrue();
    }

    /// <summary>A day picked in the popup is stored as its midnight, and the popup closes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PickingADay_StoresItAndClosesTheCalendar()
    {
        var picker = new Picker();
        var day = new DateTimeOffset(DateTime.Today.AddHours(PickedHour));
        var closed = false;
        await TestWindow.Show(picker, async () =>
        {
            picker.IsCalendarOpen = true;
            _ = await TestWindow.WaitUntil(() => ShownCalendar(picker) is not null);
            ShownCalendar(picker)!.SelectedDates.Add(day);
            closed = await TestWindow.WaitUntil(() => !picker.IsCalendarOpen);
        });

        await Assert.That(picker.Date).IsEqualTo(PopupCalendar.ToDay(day));
        await Assert.That(closed).IsTrue();
    }

    /// <summary>Picking the day that is already selected keeps its time and leaves the popup open.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PickingTheSelectedDay_KeepsTheTime()
    {
        var date = new DateTimeOffset(DateTime.Today.AddHours(KeptHour));
        var picker = new Picker { Date = date };
        var stayedOpen = false;
        await TestWindow.Show(picker, async () =>
        {
            picker.IsCalendarOpen = true;
            _ = await TestWindow.WaitUntil(() => ShownCalendar(picker) is not null);
            var calendar = ShownCalendar(picker)!;
            calendar.SelectedDates.Clear();
            calendar.SelectedDates.Add(date);
            stayedOpen = picker.IsCalendarOpen;
        });

        await Assert.That(picker.Date).IsEqualTo(date);
        await Assert.That(stayedOpen).IsTrue();
    }

    /// <summary>Finds the calendar in the open popup of a picker.</summary>
    /// <param name="picker">The picker.</param>
    /// <returns>The calendar, or <see langword="null"/> when no popup shows one.</returns>
    private static PopupCalendar? ShownCalendar(Picker picker)
    {
        foreach (var popup in VisualTreeHelper.GetOpenPopupsForXamlRoot(picker.XamlRoot))
        {
            if (popup.Child is PopupCalendar calendar)
            {
                return calendar;
            }
        }

        return null;
    }
}
