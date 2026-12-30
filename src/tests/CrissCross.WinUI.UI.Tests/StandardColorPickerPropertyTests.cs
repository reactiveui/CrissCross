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
using PickerType = CrissCross.Reactive.WinUI.UI.PickerType;
using StandardColorPicker = CrissCross.Reactive.WinUI.UI.StandardColorPicker;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using PickerType = CrissCross.WinUI.UI.PickerType;
using StandardColorPicker = CrissCross.WinUI.UI.StandardColorPicker;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="StandardColorPicker"/>.</summary>
public sealed partial class StandardColorPickerPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new StandardColorPicker(),
                SettingCheck.Of<StandardColorPicker, double>(
                    nameof(StandardColorPicker.SmallChange),
                    ValidValues.Number,
                    static (owner, value) => owner.SmallChange = value,
                    static owner => owner.SmallChange),
                SettingCheck.Of<StandardColorPicker, double>(
                    nameof(StandardColorPicker.SmallChange),
                    ValidValues.Number,
                    static (owner, value) => owner.SetValue(StandardColorPicker.SmallChangeProperty, value),
                    static owner => owner.SmallChange),
                SettingCheck.Of<StandardColorPicker, bool>(
                    nameof(StandardColorPicker.ShowAlpha),
                    Gen.Bool,
                    static (owner, value) => owner.ShowAlpha = value,
                    static owner => owner.ShowAlpha),
                SettingCheck.Of<StandardColorPicker, bool>(
                    nameof(StandardColorPicker.ShowAlpha),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(StandardColorPicker.ShowAlphaProperty, value),
                    static owner => owner.ShowAlpha),
                SettingCheck.Of<StandardColorPicker, Visibility>(
                    nameof(StandardColorPicker.ShowHex),
                    Gen.Enum<Visibility>(),
                    static (owner, value) => owner.ShowHex = value,
                    static owner => owner.ShowHex),
                SettingCheck.Of<StandardColorPicker, Visibility>(
                    nameof(StandardColorPicker.ShowHex),
                    Gen.Enum<Visibility>(),
                    static (owner, value) => owner.SetValue(StandardColorPicker.ShowHexProperty, value),
                    static owner => owner.ShowHex),
                SettingCheck.Of<StandardColorPicker, Visibility>(
                    nameof(StandardColorPicker.ShowSliders),
                    Gen.Enum<Visibility>(),
                    static (owner, value) => owner.ShowSliders = value,
                    static owner => owner.ShowSliders),
                SettingCheck.Of<StandardColorPicker, Visibility>(
                    nameof(StandardColorPicker.ShowSliders),
                    Gen.Enum<Visibility>(),
                    static (owner, value) => owner.SetValue(StandardColorPicker.ShowSlidersProperty, value),
                    static owner => owner.ShowSliders)) > 0)).IsTrue();

    /// <summary>Checks the settings from ShowColorSwap on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromShowColorSwap_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new StandardColorPicker(),
                SettingCheck.Of<StandardColorPicker, Visibility>(
                    nameof(StandardColorPicker.ShowColorSwap),
                    Gen.Enum<Visibility>(),
                    static (owner, value) => owner.ShowColorSwap = value,
                    static owner => owner.ShowColorSwap),
                SettingCheck.Of<StandardColorPicker, Visibility>(
                    nameof(StandardColorPicker.ShowColorSwap),
                    Gen.Enum<Visibility>(),
                    static (owner, value) => owner.SetValue(StandardColorPicker.ShowColorSwapProperty, value),
                    static owner => owner.ShowColorSwap),
                SettingCheck.Of<StandardColorPicker, Visibility>(
                    nameof(StandardColorPicker.ShowPickerType),
                    Gen.Enum<Visibility>(),
                    static (owner, value) => owner.ShowPickerType = value,
                    static owner => owner.ShowPickerType),
                SettingCheck.Of<StandardColorPicker, Visibility>(
                    nameof(StandardColorPicker.ShowPickerType),
                    Gen.Enum<Visibility>(),
                    static (owner, value) => owner.SetValue(StandardColorPicker.ShowPickerTypeProperty, value),
                    static owner => owner.ShowPickerType),
                SettingCheck.Of<StandardColorPicker, PickerType>(
                    nameof(StandardColorPicker.PickerType),
                    Gen.Enum<PickerType>(),
                    static (owner, value) => owner.PickerType = value,
                    static owner => owner.PickerType),
                SettingCheck.Of<StandardColorPicker, PickerType>(
                    nameof(StandardColorPicker.PickerType),
                    Gen.Enum<PickerType>(),
                    static (owner, value) => owner.SetValue(StandardColorPicker.PickerTypeProperty, value),
                    static owner => owner.PickerType)) > 0)).IsTrue();
}
