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
using HsvColorSlider = CrissCross.Reactive.WinUI.UI.UIExtensions.HsvColorSlider;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.UIExtensions;
using HsvColorSlider = CrissCross.WinUI.UI.UIExtensions.HsvColorSlider;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="HsvColorSlider"/>.</summary>
public sealed partial class HsvColorSliderPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new HsvColorSlider(),
                SettingCheck.Of<HsvColorSlider, string>(
                    nameof(HsvColorSlider.SliderHsvType),
                    Gen.String,
                    static (owner, value) => owner.SliderHsvType = value,
                    static owner => owner.SliderHsvType),
                SettingCheck.Of<HsvColorSlider, string>(
                    nameof(HsvColorSlider.SliderHsvType),
                    Gen.String,
                    static (owner, value) => owner.SetValue(HsvColorSlider.SliderHsvTypeProperty, value),
                    static owner => owner.SliderHsvType)) > 0)).IsTrue();
}
