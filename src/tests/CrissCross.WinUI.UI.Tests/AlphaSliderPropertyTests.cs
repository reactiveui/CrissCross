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
using AlphaSlider = CrissCross.Reactive.WinUI.UI.AlphaSlider;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using AlphaSlider = CrissCross.WinUI.UI.AlphaSlider;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="AlphaSlider"/>.</summary>
public sealed partial class AlphaSliderPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new AlphaSlider(),
                SettingCheck.Of<AlphaSlider, double>(
                    nameof(AlphaSlider.SmallChange),
                    ValidValues.Number,
                    static (owner, value) => owner.SmallChange = value,
                    static owner => owner.SmallChange),
                SettingCheck.Of<AlphaSlider, double>(
                    nameof(AlphaSlider.SmallChange),
                    ValidValues.Number,
                    static (owner, value) => owner.SetValue(AlphaSlider.SmallChangeProperty, value),
                    static owner => owner.SmallChange)) > 0)).IsTrue();
}
