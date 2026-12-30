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
using HueSlider = CrissCross.Reactive.WinUI.UI.HueSlider;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using HueSlider = CrissCross.WinUI.UI.HueSlider;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="HueSlider"/>.</summary>
public sealed partial class HueSliderPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new HueSlider(),
                SettingCheck.Of<HueSlider, double>(nameof(HueSlider.Value), ValidValues.Number, static (owner, value) => owner.Value = value, static owner => owner.Value),
                SettingCheck.Of<HueSlider, double>(
                    nameof(HueSlider.Value),
                    ValidValues.Number,
                    static (owner, value) => owner.SetValue(HueSlider.ValueProperty, value),
                    static owner => owner.Value),
                SettingCheck.Of<HueSlider, double>(
                    nameof(HueSlider.SmallChange),
                    ValidValues.Number,
                    static (owner, value) => owner.SmallChange = value,
                    static owner => owner.SmallChange),
                SettingCheck.Of<HueSlider, double>(
                    nameof(HueSlider.SmallChange),
                    ValidValues.Number,
                    static (owner, value) => owner.SetValue(HueSlider.SmallChangeProperty, value),
                    static owner => owner.SmallChange)) > 0)).IsTrue();
}
