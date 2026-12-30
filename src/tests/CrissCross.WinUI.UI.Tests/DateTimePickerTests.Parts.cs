// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Automation.Provider;
using Microsoft.UI.Xaml.Controls.Primitives;
using NativeComboBox = Microsoft.UI.Xaml.Controls.ComboBox;
#if REACTIVE_SHIM
using Calendar = CrissCross.Reactive.WinUI.UI.Controls.Calendar;
using DateTimePicker = CrissCross.Reactive.WinUI.UI.DateTimePicker;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Calendar = CrissCross.WinUI.UI.Controls.Calendar;
using DateTimePicker = CrissCross.WinUI.UI.DateTimePicker;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what a shown <see cref="DateTimePicker"/> does when its parts are used.</summary>
public sealed partial class DateTimePickerTests
{
    /// <summary>The hour chosen in the list.</summary>
    private const int Hour = 14;

    /// <summary>The position chosen in the minute list, in steps of five minutes.</summary>
    private const int MinuteIndex = 3;

    /// <summary>The days between today and the chosen day.</summary>
    private const int DaysAhead = 2;

    /// <summary>The minutes between two entries of the minute list.</summary>
    private const int Step = 5;

    /// <summary>The popup opens from the toggle, the parts set the date, and a new template takes the parts over.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Parts_SetTheDate()
    {
        var picker = new DateTimePicker();
        var opened = false;
        var released = false;
        var chosen = default(DateTime);
        var expected = default(DateTime);
        var replaced = false;
        await TestWindow.Show(picker, async () =>
        {
            var toggle = TestWindow.Find<ToggleButton>(picker, "PART_Toggle")!;
            var popup = TestWindow.Find<Popup>(picker, "PART_Popup")!;
            var content = (Microsoft.UI.Xaml.FrameworkElement)popup.Child;
            toggle.IsChecked = true;
            opened = await TestWindow.WaitUntil(() => popup.IsOpen);

            var calendar = TestWindow.Find<Calendar>(content, "PART_Calendar")!;
            var day = DateTime.Today.AddDays(DaysAhead);
            calendar.SelectedDate = new DateTimeOffset(day);
            TestWindow.Find<NativeComboBox>(content, "PART_Hours")!.SelectedIndex = Hour;
            TestWindow.Find<NativeComboBox>(content, "PART_Minutes")!.SelectedIndex = MinuteIndex;
            expected = day.AddHours(Hour).AddMinutes(MinuteIndex * Step);
            _ = await TestWindow.WaitUntil(() => Local(picker) == expected);
            chosen = Local(picker);

            var save = TestWindow.Find<ButtonBase>(content, "PART_Save")!;
            ((IInvokeProvider)new ButtonAutomationPeer((Microsoft.UI.Xaml.Controls.Button)save)).Invoke();
            released = await TestWindow.WaitUntil(() => !popup.IsOpen && toggle.IsChecked == false);

            var template = picker.Template;
            picker.Template = new();
            _ = picker.ApplyTemplate();
            picker.Template = template;
            _ = picker.ApplyTemplate();
            picker.UpdateLayout();
            replaced = TestWindow.Find<ToggleButton>(picker, "PART_Toggle") is { } next && !ReferenceEquals(next, toggle);
        });

        await Assert.That(opened).IsTrue();
        await Assert.That(chosen).IsEqualTo(expected);
        await Assert.That(released).IsTrue();
        await Assert.That(replaced).IsTrue();
    }

    /// <summary>Gets the selected date in the local zone of the picker.</summary>
    /// <param name="picker">The picker.</param>
    /// <returns>The local date and time.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static DateTime Local(DateTimePicker picker) =>
        TimeZoneInfo.ConvertTime(picker.SelectedDate.GetValueOrDefault(), picker.TimeProvider.LocalTimeZone).DateTime;
}
