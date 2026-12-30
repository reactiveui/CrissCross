// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>DateTimePicker</c>.</summary>
public sealed partial class DateTimePickerPropertyTests
{
    /// <summary>Verifies clearing the calendar's selection leaves the selected date as it was.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClearingTheCalendarSelection_KeepsTheSelectedDate()
    {
        var picker = new DateTimePicker();
        var calendar = (System.Windows.Controls.Calendar)picker.FindName("CalDisplay");
        calendar.SelectedDate = picker.TimeProvider.GetLocalNow().Date.AddDays(1);
        var before = picker.SelectedDate;
        calendar.SelectedDate = null;
        await Assert.That(before is not null && picker.SelectedDate == before).IsTrue();
    }

    /// <summary>Verifies a new picker has no date, an empty box and no day chosen on its calendar.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedDate_StartsAsNoDate()
    {
        var picker = new DateTimePicker();

        // A change to the range has no date to keep inside it.
        picker.DisplayDateStart = picker.TimeProvider.GetLocalNow();
        await Assert.That(picker.SelectedDate is null
            && picker.CalDisplay.SelectedDate is null
            && picker.DateDisplay.Text.Length == 0).IsTrue();
    }

    /// <summary>Verifies the box shows whichever date is selected, and is empty when the date is taken away.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task SelectedDate_IsShownInTheBox() =>
        await Assert.That(await UiProperty.Sample(
            static () => new DateTimePicker(),
            Gen.DateTime[new(2000, 1, 1, 0, 0, 0, DateTimeKind.Unspecified), new(2100, 1, 1, 0, 0, 0, DateTimeKind.Unspecified)],
            static (picker, date) =>
            {
                picker.SelectedDate = new DateTimeOffset(date.Ticks, TimeSpan.Zero);
                var shown = picker.DateDisplay.Text == date.ToString("dd.MM.yyyy HH:mm");
                picker.SelectedDate = null;
                return shown && picker.DateDisplay.Text.Length == 0;
            })).IsTrue();

    /// <summary>A change of the range moves a selected date back inside it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RangeChange_KeepsTheSelectedDateInside()
    {
        DateTimeOffset start = new(2000, 6, 15, 0, 0, 0, TimeSpan.Zero);
        var picker = new DateTimePicker { SelectedDate = start.AddYears(-1) };
        picker.DisplayDateEnd = start.AddYears(1);
        picker.DisplayDateStart = start;
        await Assert.That(picker.SelectedDate == start).IsTrue();
    }

    /// <summary>The end of the range is raised to a start that passes it, and is kept otherwise.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RangeStart_PastTheEnd_RaisesTheEnd() =>
        await Assert.That(await UiProperty.Sample(
            static () => new DateTimePicker(),
            Gen.Int[1, 36_500].Array[2],
            static (picker, days) =>
            {
                DateTimeOffset origin = new(2000, 1, 1, 0, 0, 0, TimeSpan.Zero);
                var end = origin.AddDays(days[0]);
                var start = origin.AddDays(days[1]);
                picker.DisplayDateStart = DateTimeOffset.MinValue;
                picker.DisplayDateEnd = end;
                picker.DisplayDateStart = start;
                return picker.DisplayDateEnd == (start > end ? start : end);
            })).IsTrue();

    /// <summary>Verifies the OK button closes the popup.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OkButton_ClosesThePopup()
    {
        var picker = new DateTimePicker();
        var popup = (System.Windows.Controls.Primitives.ToggleButton)picker.FindName("PopUpCalendarButton");
        var save = (System.Windows.Controls.Primitives.ButtonBase)picker.FindName("SaveTime");
        popup.IsChecked = true;
        save.RaiseEvent(new(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
        await Assert.That(popup.IsChecked == false).IsTrue();
    }

    /// <summary>Verifies the save handler closes the popup however it stood.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SaveTime_Click_ClosesThePopup() =>
        await Assert.That(await UiProperty.Sample(
            static () => new DateTimePicker(),
            Gen.Bool,
            static (picker, open) =>
            {
                var popup = (System.Windows.Controls.Primitives.ToggleButton)picker.FindName("PopUpCalendarButton");
                popup.IsChecked = open;
                ExposedSaveClick(picker, picker, new());
                return popup.IsChecked == false;
            })).IsTrue();

    /// <summary>Calls the protected handler of the save button; a subclass in this assembly cannot load the XAML.</summary>
    /// <param name="picker">The picker.</param>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The event.</param>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "SaveTime_Click")]
    private static extern void ExposedSaveClick(DateTimePicker picker, object sender, System.Windows.RoutedEventArgs e);
}
