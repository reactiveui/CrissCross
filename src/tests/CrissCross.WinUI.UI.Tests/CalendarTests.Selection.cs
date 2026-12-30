// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml.Controls;

#if REACTIVE_SHIM
using Subject = CrissCross.Reactive.WinUI.UI.Controls.Calendar;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Subject = CrissCross.WinUI.UI.Controls.Calendar;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how the range and the selection of a <c>Calendar</c> follow each other.</summary>
public sealed partial class CalendarTests
{
    /// <summary>A year after the range.</summary>
    private const int LaterYear = 2050;

    /// <summary>The longest wait for work that the calendar queued.</summary>
    private static readonly TimeSpan QueueTimeout = TimeSpan.FromMinutes(2);

    /// <summary>The first day of the range.</summary>
    private static readonly DateTimeOffset First = Noon(2024, 5, 10);

    /// <summary>A day in the range.</summary>
    private static readonly DateTimeOffset Middle = Noon(2024, 5, 15);

    /// <summary>The last day of the range.</summary>
    private static readonly DateTimeOffset Last = Noon(2024, 5, 20);

    /// <summary>An end before the start allows only the start.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetRange_EndBeforeStart_AllowsOnlyTheStart()
    {
        var calendar = new Subject();

        calendar.SetRange(Last, First);

        await Assert.That(calendar.MinDate).IsEqualTo(Last);
        await Assert.That(calendar.MaxDate).IsEqualTo(Last);
    }

    /// <summary>A range that starts after the old one ends replaces both limits.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetRange_AfterTheCurrentRange_MovesBothLimits()
    {
        var calendar = new Subject();
        calendar.SetRange(First, Last);
        var start = Noon(LaterYear, 1, 1);
        var end = Noon(LaterYear + 1, 1, 1);

        calendar.SetRange(start, end);

        await Assert.That(calendar.MinDate).IsEqualTo(start);
        await Assert.That(calendar.MaxDate).IsEqualTo(end);
    }

    /// <summary>A day that the user selects is stored as its midnight.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedDates_Added_StoresTheDayAtMidnight()
    {
        var calendar = new Subject();
        calendar.SetRange(First, Last);

        calendar.SelectedDates.Add(Middle);

        await Assert.That(calendar.SelectedDate).IsEqualTo(Subject.ToDay(Middle));
        await Assert.That(calendar.SelectedDates.Count).IsEqualTo(1);
    }

    /// <summary>A calendar that allows no selection keeps the date and selects no day.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedDate_WithoutASelectionMode_SelectsNoDay()
    {
        var calendar = new Subject { SelectionMode = CalendarViewSelectionMode.None };
        calendar.SetRange(First, Last);

        calendar.SelectedDate = Middle;

        await Assert.That(calendar.SelectedDates.Count).IsEqualTo(0);
        await Assert.That(calendar.SelectedDate).IsEqualTo(Middle);
    }

    /// <summary>A second click on the selected day, which clears it, selects it again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedDates_ClearedInSingleMode_SelectsTheDayAgain()
    {
        var calendar = new Subject();
        calendar.SetRange(First, Last);
        calendar.SelectedDate = Middle;

        calendar.SelectedDates.Clear();
        await Drain(calendar);

        await Assert.That(calendar.SelectedDates.Count).IsEqualTo(1);
        await Assert.That(calendar.SelectedDate).IsEqualTo(Middle);
    }

    /// <summary>A calendar that allows several days loses the selected date when the user clears them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedDates_ClearedInMultipleMode_ClearsTheDate()
    {
        var calendar = new Subject { SelectionMode = CalendarViewSelectionMode.Multiple };
        calendar.SetRange(First, Last);
        calendar.SelectedDate = Middle;

        calendar.SelectedDates.Clear();
        await Drain(calendar);

        await Assert.That(calendar.SelectedDate).IsNull();
    }

    /// <summary>The selected day follows the selected date, and is empty when no date is selected.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedDate_Set_ShowsItsDay()
    {
        var calendar = new Subject();
        calendar.SetRange(First, Last);

        calendar.SelectedDate = Middle;
        var shown = calendar.SelectedDay;
        calendar.SelectedDate = null;

        await Assert.That(shown).IsEqualTo(DateOnly.FromDateTime(Middle.DateTime));
        await Assert.That(calendar.SelectedDay).IsNull();
    }

    /// <summary>A new selected day moves the selected date to that day and keeps its time of day.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedDay_Set_MovesTheDateAndKeepsItsTime()
    {
        var calendar = new Subject();
        calendar.SetRange(First, Last);
        calendar.SelectedDate = Middle;

        calendar.SelectedDay = DateOnly.FromDateTime(Last.DateTime);

        await Assert.That(calendar.SelectedDate?.DateTime).IsEqualTo(Last.DateTime);
        await Assert.That(calendar.SelectedDates.Count).IsEqualTo(1);
    }

    /// <summary>A selected day on a calendar with no date starts at midnight, and no day clears the date.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedDay_SetWithNoDate_StartsAtMidnight_AndNullClearsIt()
    {
        var calendar = new Subject();
        calendar.SetRange(First, Last);

        calendar.SelectedDay = DateOnly.FromDateTime(Middle.DateTime);
        var start = calendar.SelectedDate;
        calendar.SelectedDay = null;

        await Assert.That(start?.DateTime).IsEqualTo(Middle.Date);
        await Assert.That(calendar.SelectedDate).IsNull();
        await Assert.That(calendar.SelectedDates.Count).IsEqualTo(0);
    }

    /// <summary>Makes a local noon, which is the same day whatever offset the calendar reports it with.</summary>
    /// <param name="year">The year.</param>
    /// <param name="month">The month.</param>
    /// <param name="day">The day.</param>
    /// <returns>The date.</returns>
    private static DateTimeOffset Noon(int year, int month, int day) => new(new DateTime(year, month, day, 12, 0, 0, DateTimeKind.Local));

    /// <summary>Waits until the work that is queued on the thread of the calendar has run.</summary>
    /// <param name="calendar">The calendar.</param>
    /// <returns>A task representing the wait.</returns>
    private static async Task Drain(Subject calendar)
    {
        var drained = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _ = calendar.DispatcherQueue.TryEnqueue(DispatcherQueuePriority.Low, () => _ = drained.TrySetResult());
        await drained.Task.WaitAsync(QueueTimeout);
    }
}
