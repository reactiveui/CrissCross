// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;
using Windows.UI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive;
using CrissCross.Reactive.WinUI.UI.Controls;
using DateTimeRange = CrissCross.Reactive.DateTimeRange;
using DateTimeRangePicker = CrissCross.Reactive.WinUI.UI.Controls.DateTimeRangePicker;
using DateTimeRangePreset = CrissCross.Reactive.DateTimeRangePreset;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross;
using CrissCross.WinUI.UI.Controls;
using DateTimeRange = CrissCross.DateTimeRange;
using DateTimeRangePicker = CrissCross.WinUI.UI.Controls.DateTimeRangePicker;
using DateTimeRangePreset = CrissCross.DateTimeRangePreset;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="DateTimeRangePicker"/>.</summary>
public sealed partial class DateTimeRangePickerPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new DateTimeRangePicker(),
                SettingCheck.Of<DateTimeRangePicker, DateTimeOffset?>(
                    nameof(DateTimeRangePicker.Start),
                    Gen.DateTimeOffset.Nullable(),
                    static (owner, value) => owner.Start = value,
                    static owner => owner.Start),
                SettingCheck.Of<DateTimeRangePicker, DateTimeOffset?>(
                    nameof(DateTimeRangePicker.Start),
                    Gen.DateTimeOffset.Nullable(),
                    static (owner, value) => owner.SetValue(DateTimeRangePicker.StartProperty, value),
                    static owner => owner.Start),
                SettingCheck.Of<DateTimeRangePicker, DateTimeOffset?>(
                    nameof(DateTimeRangePicker.End),
                    Gen.DateTimeOffset.Nullable(),
                    static (owner, value) => owner.End = value,
                    static owner => owner.End),
                SettingCheck.Of<DateTimeRangePicker, DateTimeOffset?>(
                    nameof(DateTimeRangePicker.End),
                    Gen.DateTimeOffset.Nullable(),
                    static (owner, value) => owner.SetValue(DateTimeRangePicker.EndProperty, value),
                    static owner => owner.End),
                SettingCheck.Of<DateTimeRangePicker, DateTimeRangePreset>(
                    nameof(DateTimeRangePicker.SelectedPreset),
                    Gen.Enum<DateTimeRangePreset>(),
                    static (owner, value) => owner.SelectedPreset = value,
                    static owner => owner.SelectedPreset),
                SettingCheck.Of<DateTimeRangePicker, DateTimeRangePreset>(
                    nameof(DateTimeRangePicker.SelectedPreset),
                    Gen.Enum<DateTimeRangePreset>(),
                    static (owner, value) => owner.SetValue(DateTimeRangePicker.SelectedPresetProperty, value),
                    static owner => owner.SelectedPreset)) > 0)).IsTrue();

    /// <summary>Checks CurrentRange, which also changes other settings, on its own.</summary>
    /// <returns>A task that completes with the check.</returns>
    [Test]
    public async Task CurrentRange_KeepsItsValue() =>
        await Assert.That((SettingCheck.Holds(
                static () => new DateTimeRangePicker(),
                SettingCheck.Of<DateTimeRangePicker, DateTimeRange?>(
                    nameof(DateTimeRangePicker.CurrentRange),
                    Gen.Select(Gen.DateTimeOffset.Nullable(), Gen.DateTimeOffset.Nullable(), static (@start, @end) => new DateTimeRange(@start, @end)).Null(),
                    static (owner, value) => owner.CurrentRange = value,
                    static owner => owner.CurrentRange),
                SettingCheck.Of<DateTimeRangePicker, DateTimeRange?>(
                    nameof(DateTimeRangePicker.CurrentRange),
                    Gen.Select(Gen.DateTimeOffset.Nullable(), Gen.DateTimeOffset.Nullable(), static (@start, @end) => new DateTimeRange(@start, @end)).Null(),
                    static (owner, value) => owner.SetValue(DateTimeRangePicker.CurrentRangeProperty, value),
                    static owner => owner.CurrentRange)) > 0)).IsTrue();

    /// <summary>Checks the settings from RangeLabel on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromRangeLabel_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new DateTimeRangePicker(),
                SettingCheck.Of<DateTimeRangePicker, string?>(
                    nameof(DateTimeRangePicker.RangeLabel),
                    Gen.String.Null(),
                    static (owner, value) => owner.RangeLabel = value,
                    static owner => owner.RangeLabel),
                SettingCheck.Of<DateTimeRangePicker, string?>(
                    nameof(DateTimeRangePicker.RangeLabel),
                    Gen.String.Null(),
                    static (owner, value) => owner.SetValue(DateTimeRangePicker.RangeLabelProperty, value),
                    static owner => owner.RangeLabel),
                SettingCheck.Of<DateTimeRangePicker, DateTimeOffset>(
                    nameof(DateTimeRangePicker.ReferenceTime),
                    Gen.DateTimeOffset,
                    static (owner, value) => owner.ReferenceTime = value,
                    static owner => owner.ReferenceTime),
                SettingCheck.Of<DateTimeRangePicker, DateTimeOffset>(
                    nameof(DateTimeRangePicker.ReferenceTime),
                    Gen.DateTimeOffset,
                    static (owner, value) => owner.SetValue(DateTimeRangePicker.ReferenceTimeProperty, value),
                    static owner => owner.ReferenceTime),
                SettingCheck.Of<DateTimeRangePicker, ICommand?>(
                    nameof(DateTimeRangePicker.RangeChangedCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.RangeChangedCommand = value,
                    static owner => owner.RangeChangedCommand),
                SettingCheck.Of<DateTimeRangePicker, ICommand?>(
                    nameof(DateTimeRangePicker.RangeChangedCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.SetValue(DateTimeRangePicker.RangeChangedCommandProperty, value),
                    static owner => owner.RangeChangedCommand)) > 0)).IsTrue();
}
