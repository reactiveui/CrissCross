// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using NativeButton = Microsoft.UI.Xaml.Controls.Button;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the list of hours and minutes of a time picker.</summary>
public sealed partial class TimePickerTests
{
    /// <summary>The list opens at the time and with the clock of the picker, and the next time reuses it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OpenFlyout_TakesTheSettingsOfThePicker()
    {
        var time = new TimeSpan(9, 30, 0);
        var picker = new TimePicker { Time = time, ClockIdentifier = ClockIdentifier.Clock12Hour, MinuteIncrement = 0 };
        var first = string.Empty;
        var second = string.Empty;
        var reused = false;
        await TestWindow.Show(picker, async () =>
        {
            picker.OpenFlyout();
            var flyout = picker.Flyout!;
            first = $"{flyout.ClockIdentifier} {flyout.MinuteIncrement} {flyout.Time == time}";
            _ = await TestWindow.WaitUntil(() => FindAccept(picker) is not null);
            flyout.Hide();
            _ = await TestWindow.WaitUntil(() => FindAccept(picker) is null);

            picker.ClockIdentifier = ClockIdentifier.Clock24Hour;
            picker.OpenFlyout();
            reused = ReferenceEquals(picker.Flyout, flyout);
            second = flyout.ClockIdentifier;
        });

        await Assert.That(first).IsEqualTo("12HourClock 1 True");
        await Assert.That(second).IsEqualTo("24HourClock");
        await Assert.That(reused).IsTrue();
    }

    /// <summary>Accepting the list selects its time.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Flyout_Accepted_SelectsTheTime()
    {
        var time = new TimeSpan(16, 45, 0);
        var picker = new TimePicker { Time = time };
        var selected = false;
        await TestWindow.Show(picker, async () =>
        {
            picker.OpenFlyout();
            _ = await TestWindow.WaitUntil(() => FindAccept(picker) is not null);
            PartTemplates.Click(FindAccept(picker)!);
            selected = await TestWindow.WaitUntil(() => picker.SelectedTime == time);
        });

        await Assert.That(selected).IsTrue();
    }

    /// <summary>Finds the button that accepts the time in the open list.</summary>
    /// <param name="picker">The picker.</param>
    /// <returns>The button, or <see langword="null"/> when no list is open.</returns>
    private static NativeButton? FindAccept(FrameworkElement picker)
    {
        foreach (var popup in VisualTreeHelper.GetOpenPopupsForXamlRoot(picker.XamlRoot))
        {
            if (popup.Child is { } child && TestWindow.Find<NativeButton>(child, "AcceptButton") is { } button)
            {
                return button;
            }
        }

        return null;
    }
}
