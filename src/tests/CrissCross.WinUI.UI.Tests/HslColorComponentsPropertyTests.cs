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
using HslColorComponents = CrissCross.Reactive.WinUI.UI.HslColorComponents;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using HslColorComponents = CrissCross.WinUI.UI.HslColorComponents;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="HslColorComponents"/>.</summary>
public sealed class HslColorComponentsPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new HslColorComponents(1, 1, 1),
                SettingCheck.With<HslColorComponents, double>(
                    nameof(HslColorComponents.Hue),
                    ValidValues.Number,
                    static (owner, value) => owner with { Hue = value },
                    static owner => owner.Hue),
                SettingCheck.With<HslColorComponents, double>(
                    nameof(HslColorComponents.Saturation),
                    ValidValues.Number,
                    static (owner, value) => owner with { Saturation = value },
                    static owner => owner.Saturation),
                SettingCheck.With<HslColorComponents, double>(
                    nameof(HslColorComponents.Lightness),
                    ValidValues.Number,
                    static (owner, value) => owner with { Lightness = value },
                    static owner => owner.Lightness)) > 0)).IsTrue();

    /// <summary>Checks two values are equal exactly when all their parts are.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Equality_ComparesEveryPart() =>
        await Assert.That(static () => Gen.Select(
            ValidValues.Number,
            ValidValues.Number,
            ValidValues.Number,
            static (hue, saturation, lightness) => new HslColorComponents(hue, saturation, lightness)).Equality()).ThrowsNothing();
}
