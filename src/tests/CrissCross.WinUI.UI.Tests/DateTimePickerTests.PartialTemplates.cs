// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
using NativeComboBox = Microsoft.UI.Xaml.Controls.ComboBox;
using NativeTextBlock = Microsoft.UI.Xaml.Controls.TextBlock;

#if REACTIVE_SHIM
using Calendar = CrissCross.Reactive.WinUI.UI.Controls.Calendar;
using DateTimePicker = CrissCross.Reactive.WinUI.UI.DateTimePicker;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Calendar = CrissCross.WinUI.UI.Controls.Calendar;
using DateTimePicker = CrissCross.WinUI.UI.DateTimePicker;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks a <see cref="DateTimePicker"/> whose parts change while it updates, or whose template lacks parts.</summary>
public sealed partial class DateTimePickerTests
{
    /// <summary>The name of the popup in the template.</summary>
    private const string PopupName = "PART_Popup";

    /// <summary>The name of the button in the template.</summary>
    private const string ToggleName = "PART_Toggle";

    /// <summary>The name of the hour list in the template.</summary>
    private const string HoursName = "PART_Hours";

    /// <summary>The name of the calendar in the template.</summary>
    private const string CalendarName = "PART_Calendar";

    /// <summary>An hour of the morning.</summary>
    private const int Morning = 10;

    /// <summary>An hour of the evening.</summary>
    private const int Evening = 17;

    /// <summary>A date that a part's change handler selects while the parts update reaches all parts.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedDate_SetByAPartHandler_ShowsTheNewDate()
    {
        var first = LocalDate(DaysAhead, Morning);
        var second = LocalDate(DaysAhead + 1, Evening);
        var picker = new DateTimePicker();
        var hour = -1;
        var day = default(DateTime);
        await TestWindow.Show(picker, () =>
        {
            var content = (FrameworkElement)TestWindow.Find<Popup>(picker, PopupName)!.Child;
            var toggle = TestWindow.Find<ToggleButton>(picker, ToggleName)!;
            toggle.IsChecked = true;
            var hours = TestWindow.Find<NativeComboBox>(content, HoursName)!;
            hours.SelectionChanged += (_, _) => picker.SelectedDate = second;

            picker.SelectedDate = first;

            hour = hours.SelectedIndex;
            day = TestWindow.Find<Calendar>(content, CalendarName)!.SelectedDate!.Value.Date;
        });

        await Assert.That(picker.SelectedDate).IsEqualTo(second);
        await Assert.That(hour).IsEqualTo(second.Hour);
        await Assert.That(day).IsEqualTo(second.Date);
    }

    /// <summary>A time without a day selects nothing and stays in the list.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Hours_ChangedWithoutADay_SelectsNothing()
    {
        var picker = new DateTimePicker();
        var shown = -1;
        await TestWindow.Show(picker, () =>
        {
            var content = (FrameworkElement)TestWindow.Find<Popup>(picker, PopupName)!.Child;
            TestWindow.Find<ToggleButton>(picker, ToggleName)!.IsChecked = true;
            var hours = TestWindow.Find<NativeComboBox>(content, HoursName)!;
            hours.SelectedIndex = Hour;
            shown = hours.SelectedIndex;
        });

        await Assert.That(picker.SelectedDate).IsNull();
        await Assert.That(shown).IsEqualTo(Hour);
    }

    /// <summary>While the calendar has lost its day, a change of the time shows the selection again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Hours_ChangedWhileTheCalendarHasNoDay_ShowsTheSelectionAgain()
    {
        var selected = LocalDate(DaysAhead, Morning);
        var picker = new DateTimePicker { SelectedDate = selected };
        var shown = -1;
        await TestWindow.Show(picker, () =>
        {
            var content = (FrameworkElement)TestWindow.Find<Popup>(picker, PopupName)!.Child;
            TestWindow.Find<ToggleButton>(picker, ToggleName)!.IsChecked = true;
            var hours = TestWindow.Find<NativeComboBox>(content, HoursName)!;
            TestWindow.Find<Calendar>(content, CalendarName)!.SelectedDates.Clear();
            hours.SelectedIndex = Hour;
            shown = hours.SelectedIndex;
        });

        await Assert.That(picker.SelectedDate).IsEqualTo(selected);
        await Assert.That(shown).IsEqualTo(selected.Hour);
    }

    /// <summary>A template with a calendar and no time lists selects the start of the picked day.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Calendar_WithoutTimeLists_SelectsTheStartOfTheDay()
    {
        var day = DateTime.Today.AddDays(DaysAhead);
        var picker = new DateTimePicker { Template = PartTemplates.Load("<c:Calendar x:Name=\"PART_Calendar\" />") };
        var picked = false;
        await TestWindow.Show(picker, async () =>
        {
            TestWindow.Find<Calendar>(picker, CalendarName)!.SelectedDates.Add(new(day.AddHours(Morning)));
            picked = await TestWindow.WaitUntil(() => picker.SelectedDate is not null);
        });

        await Assert.That(picked).IsTrue();
        await Assert.That(Local(picker)).IsEqualTo(day);
    }

    /// <summary>A button in a template without a popup can be checked and does nothing else.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Toggle_WithoutAPopup_OpensNothing()
    {
        var picker = new DateTimePicker { Template = PartTemplates.Load("<ToggleButton x:Name=\"PART_Toggle\" />") };
        var isChecked = false;
        var popups = -1;
        await TestWindow.Show(picker, () =>
        {
            var toggle = TestWindow.Find<ToggleButton>(picker, ToggleName)!;
            toggle.IsChecked = true;
            isChecked = toggle.IsChecked == true;
            popups = VisualTreeHelper.GetOpenPopupsForXamlRoot(picker.XamlRoot).Count;
        });

        await Assert.That(isChecked).IsTrue();
        await Assert.That(popups).IsEqualTo(0);
    }

    /// <summary>A popup in a template without a button can close.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Popup_WithoutAToggle_Closes()
    {
        const string parts = "<Popup x:Name=\"PART_Popup\"><Border Width=\"20\" Height=\"20\" /></Popup><TextBlock x:Name=\"PART_Display\" />";
        var picker = new DateTimePicker { Template = PartTemplates.Load(parts) };
        var closed = false;
        var text = "unset";
        await TestWindow.Show(picker, async () =>
        {
            var popup = TestWindow.Find<NativeTextBlock>(picker, "PART_Display");
            text = popup!.Text;
            var part = (Popup)((Microsoft.UI.Xaml.Controls.Grid)VisualTreeHelper.GetChild(picker, 0)).Children[0];
            var report = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            part.Closed += (_, _) => _ = report.TrySetResult();
            part.IsOpen = true;
            part.IsOpen = false;
            closed = await UiWait.Within(report.Task);
        });

        await Assert.That(closed).IsTrue();
        await Assert.That(text).IsEmpty();
    }

    /// <summary>Makes a local time some days from today.</summary>
    /// <param name="daysAhead">The days from today.</param>
    /// <param name="hour">The hour.</param>
    /// <returns>The date and time.</returns>
    private static DateTimeOffset LocalDate(int daysAhead, int hour) => new(DateTime.Today.AddDays(daysAhead).AddHours(hour));
}
