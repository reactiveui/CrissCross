// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;
using Windows.UI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Controls;
using ClockIdentifier = CrissCross.Reactive.WinUI.UI.Controls.ClockIdentifier;
using TimePicker = CrissCross.Reactive.WinUI.UI.Controls.TimePicker;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using ClockIdentifier = CrissCross.WinUI.UI.Controls.ClockIdentifier;
using TimePicker = CrissCross.WinUI.UI.Controls.TimePicker;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="TimePicker"/>.</summary>
public sealed partial class TimePickerPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new TimePicker(),
                SettingCheck.Of<TimePicker, object?>(
                    nameof(TimePicker.Header),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.Header = value,
                    static owner => owner.Header),
                SettingCheck.Of<TimePicker, object?>(
                    nameof(TimePicker.Header),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.SetValue(TimePicker.HeaderProperty, value),
                    static owner => owner.Header),
                SettingCheck.Of<TimePicker, TimeSpan?>(
                    nameof(TimePicker.SelectedTime),
                    ValidValues.Count.Select(static seconds => TimeSpan.FromSeconds(seconds)).Nullable(),
                    static (owner, value) => owner.SelectedTime = value,
                    static owner => owner.SelectedTime),
                SettingCheck.Of<TimePicker, TimeSpan?>(
                    nameof(TimePicker.SelectedTime),
                    ValidValues.Count.Select(static seconds => TimeSpan.FromSeconds(seconds)).Nullable(),
                    static (owner, value) => owner.SetValue(TimePicker.SelectedTimeProperty, value),
                    static owner => owner.SelectedTime),
                SettingCheck.Of<TimePicker, int>(
                    nameof(TimePicker.MinuteIncrement),
                    ValidValues.Whole,
                    static (owner, value) => owner.MinuteIncrement = value,
                    static owner => owner.MinuteIncrement),
                SettingCheck.Of<TimePicker, int>(
                    nameof(TimePicker.MinuteIncrement),
                    ValidValues.Whole,
                    static (owner, value) => owner.SetValue(TimePicker.MinuteIncrementProperty, value),
                    static owner => owner.MinuteIncrement)) > 0)).IsTrue();

    /// <summary>The time and the selected time follow each other. An empty selection keeps the last time.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Time_AndSelectedTime_FollowEachOther()
    {
        var failures = 0;
        var inputs = 0;
        var time = ValidValues.Count.Select(static seconds => TimeSpan.FromSeconds(seconds));
        Gen.Select(Gen.Bool, time.Nullable(), Drawn.Of).Array[1, 8].Sample(
            writes =>
            {
                inputs++;
                var picker = new TimePicker();
                var expected = TimeSpan.Zero;
                foreach (var (useSelected, value) in writes)
                {
                    if (useSelected)
                    {
                        picker.SelectedTime = value;
                        expected = value ?? expected;
                        failures += picker.SelectedTime == value && picker.Time == expected ? 0 : 1;
                    }
                    else if (value is { } next && next != expected)
                    {
                        picker.Time = next;
                        expected = next;
                        failures += picker.SelectedTime == next && picker.Time == next ? 0 : 1;
                    }
                }
            },
            threads: 1);
        _ = Task.CompletedTask;

        await Assert.That(failures).IsEqualTo(0);
        await Assert.That(inputs).IsGreaterThan(0);
    }

    /// <summary>Checks the settings from ClockIdentifier on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromClockIdentifier_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new TimePicker(),
                SettingCheck.Of<TimePicker, ClockIdentifier>(
                    nameof(TimePicker.ClockIdentifier),
                    Gen.Enum<ClockIdentifier>(),
                    static (owner, value) => owner.ClockIdentifier = value,
                    static owner => owner.ClockIdentifier),
                SettingCheck.Of<TimePicker, ClockIdentifier>(
                    nameof(TimePicker.ClockIdentifier),
                    Gen.Enum<ClockIdentifier>(),
                    static (owner, value) => owner.SetValue(TimePicker.ClockIdentifierProperty, value),
                    static owner => owner.ClockIdentifier)) > 0)).IsTrue();
}
