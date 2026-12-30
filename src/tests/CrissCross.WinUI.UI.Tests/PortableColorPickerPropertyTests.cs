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
using PortableColorPicker = CrissCross.Reactive.WinUI.UI.PortableColorPicker;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using PickerType = CrissCross.WinUI.UI.PickerType;
using PortableColorPicker = CrissCross.WinUI.UI.PortableColorPicker;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="PortableColorPicker"/>.</summary>
public sealed partial class PortableColorPickerPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new PortableColorPicker(),
                SettingCheck.Of<PortableColorPicker, double>(
                    nameof(PortableColorPicker.SmallChange),
                    ValidValues.Number,
                    static (owner, value) => owner.SmallChange = value,
                    static owner => owner.SmallChange),
                SettingCheck.Of<PortableColorPicker, double>(
                    nameof(PortableColorPicker.SmallChange),
                    ValidValues.Number,
                    static (owner, value) => owner.SetValue(PortableColorPicker.SmallChangeProperty, value),
                    static owner => owner.SmallChange),
                SettingCheck.Of<PortableColorPicker, bool>(
                    nameof(PortableColorPicker.ShowAlpha),
                    Gen.Bool,
                    static (owner, value) => owner.ShowAlpha = value,
                    static owner => owner.ShowAlpha),
                SettingCheck.Of<PortableColorPicker, bool>(
                    nameof(PortableColorPicker.ShowAlpha),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(PortableColorPicker.ShowAlphaProperty, value),
                    static owner => owner.ShowAlpha),
                SettingCheck.Of<PortableColorPicker, PickerType>(
                    nameof(PortableColorPicker.PickerType),
                    Gen.Enum<PickerType>(),
                    static (owner, value) => owner.PickerType = value,
                    static owner => owner.PickerType),
                SettingCheck.Of<PortableColorPicker, PickerType>(
                    nameof(PortableColorPicker.PickerType),
                    Gen.Enum<PickerType>(),
                    static (owner, value) => owner.SetValue(PortableColorPicker.PickerTypeProperty, value),
                    static owner => owner.PickerType)) > 0)).IsTrue();
}
