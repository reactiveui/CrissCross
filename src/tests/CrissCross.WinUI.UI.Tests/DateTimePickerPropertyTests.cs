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
using CrissCross.Reactive.WinUI.UI;
using DateTimePicker = CrissCross.Reactive.WinUI.UI.DateTimePicker;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using DateTimePicker = CrissCross.WinUI.UI.DateTimePicker;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="DateTimePicker"/>.</summary>
public sealed partial class DateTimePickerPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new DateTimePicker(),
                SettingCheck.Of<DateTimePicker, DateTimeOffset>(
                    nameof(DateTimePicker.SelectedDate),
                    Gen.DateTimeOffset,
                    static (owner, value) => owner.SelectedDate = value,
                    static owner => owner.SelectedDate.GetValueOrDefault()),
                SettingCheck.Of<DateTimePicker, DateTimeOffset>(
                    nameof(DateTimePicker.SelectedDate),
                    Gen.DateTimeOffset,
                    static (owner, value) => owner.SetValue(DateTimePicker.SelectedDateProperty, value),
                    static owner => owner.SelectedDate.GetValueOrDefault())) > 0)).IsTrue();

    /// <summary>Checks DisplayDateEnd, which also changes other settings, on its own.</summary>
    /// <returns>A task that completes with the check.</returns>
    [Test]
    public async Task DisplayDateEnd_KeepsItsValue() =>
        await Assert.That((SettingCheck.Holds(
                static () => new DateTimePicker(),
                SettingCheck.Of<DateTimePicker, DateTimeOffset>(
                    nameof(DateTimePicker.DisplayDateEnd),
                    Gen.DateTimeOffset,
                    static (owner, value) => owner.DisplayDateEnd = value,
                    static owner => owner.DisplayDateEnd),
                SettingCheck.Of<DateTimePicker, DateTimeOffset>(
                    nameof(DateTimePicker.DisplayDateEnd),
                    Gen.DateTimeOffset,
                    static (owner, value) => owner.SetValue(DateTimePicker.DisplayDateEndProperty, value),
                    static owner => owner.DisplayDateEnd)) > 0)).IsTrue();

    /// <summary>Checks DisplayDateStart, which also changes other settings, on its own.</summary>
    /// <returns>A task that completes with the check.</returns>
    [Test]
    public async Task DisplayDateStart_KeepsItsValue() =>
        await Assert.That((SettingCheck.Holds(
                static () => new DateTimePicker(),
                SettingCheck.Of<DateTimePicker, DateTimeOffset>(
                    nameof(DateTimePicker.DisplayDateStart),
                    Gen.DateTimeOffset,
                    static (owner, value) => owner.DisplayDateStart = value,
                    static owner => owner.DisplayDateStart),
                SettingCheck.Of<DateTimePicker, DateTimeOffset>(
                    nameof(DateTimePicker.DisplayDateStart),
                    Gen.DateTimeOffset,
                    static (owner, value) => owner.SetValue(DateTimePicker.DisplayDateStartProperty, value),
                    static owner => owner.DisplayDateStart)) > 0)).IsTrue();
}
