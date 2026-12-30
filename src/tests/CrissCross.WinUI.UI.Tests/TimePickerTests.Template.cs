// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using NativeTextBlock = Microsoft.UI.Xaml.Controls.TextBlock;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the columns and the header of a shown time picker.</summary>
public sealed partial class TimePickerTests
{
    /// <summary>The columns follow the time and the clock, and the header its setting.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Template_FollowsTheTimeClockAndHeader()
    {
        var picker = new TimePicker();
        var seen = string.Empty;

        await TestWindow.Show(picker, () =>
        {
            var root = (FrameworkElement)VisualTreeHelper.GetChild(picker, 0);
            var hour = TestWindow.Find<NativeTextBlock>(picker, "PART_Hour")!;
            var minute = TestWindow.Find<NativeTextBlock>(picker, "PART_Minute")!;
            var period = TestWindow.Find<NativeTextBlock>(picker, "PART_Period")!;
            var header = State(root, "HeaderStates");

            picker.SelectedTime = new TimeSpan(15, 7, 0);
            var full = $"{hour.Text}:{minute.Text} {State(root, "ClockStates")}";
            picker.ClockIdentifier = ClockIdentifier.Clock12Hour;
            picker.Header = "Start";
            seen = $"{header}|{full}|{hour.Text}:{minute.Text} {period.Text.Length > 0} {State(root, "ClockStates")} {State(root, "HeaderStates")}";
        });

        await Assert.That(seen).IsEqualTo("HeaderHidden|15:07 Clock24|3:07 True Clock12 HeaderVisible");
    }

    /// <summary>Reads the current state of a group of a template.</summary>
    /// <param name="root">The root of the template.</param>
    /// <param name="name">The group.</param>
    /// <returns>The state.</returns>
    private static string State(FrameworkElement root, string name)
    {
        foreach (var group in VisualStateManager.GetVisualStateGroups(root))
        {
            if (string.Equals(group.Name, name, StringComparison.Ordinal))
            {
                return group.CurrentState?.Name ?? string.Empty;
            }
        }

        return string.Empty;
    }
}
