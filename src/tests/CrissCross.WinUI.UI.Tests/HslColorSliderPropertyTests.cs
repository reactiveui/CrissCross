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
using CrissCross.Reactive.WinUI.UI.UIExtensions;
using HslColorSlider = CrissCross.Reactive.WinUI.UI.UIExtensions.HslColorSlider;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.UIExtensions;
using HslColorSlider = CrissCross.WinUI.UI.UIExtensions.HslColorSlider;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="HslColorSlider"/>.</summary>
public sealed partial class HslColorSliderPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new HslColorSlider(),
                SettingCheck.Of<HslColorSlider, string>(
                    nameof(HslColorSlider.SliderHslType),
                    Gen.String,
                    static (owner, value) => owner.SliderHslType = value,
                    static owner => owner.SliderHslType),
                SettingCheck.Of<HslColorSlider, string>(
                    nameof(HslColorSlider.SliderHslType),
                    Gen.String,
                    static (owner, value) => owner.SetValue(HslColorSlider.SliderHslTypeProperty, value),
                    static owner => owner.SliderHslType)) > 0)).IsTrue();
}
