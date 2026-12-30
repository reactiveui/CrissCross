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
using RgbColorComponents = CrissCross.Reactive.WinUI.UI.RgbColorComponents;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using RgbColorComponents = CrissCross.WinUI.UI.RgbColorComponents;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="RgbColorComponents"/>.</summary>
public sealed class RgbColorComponentsPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new RgbColorComponents(1, 1, 1),
                SettingCheck.With<RgbColorComponents, double>(
                    nameof(RgbColorComponents.Red),
                    ValidValues.Number,
                    static (owner, value) => owner with { Red = value },
                    static owner => owner.Red),
                SettingCheck.With<RgbColorComponents, double>(
                    nameof(RgbColorComponents.Green),
                    ValidValues.Number,
                    static (owner, value) => owner with { Green = value },
                    static owner => owner.Green),
                SettingCheck.With<RgbColorComponents, double>(
                    nameof(RgbColorComponents.Blue),
                    ValidValues.Number,
                    static (owner, value) => owner with { Blue = value },
                    static owner => owner.Blue)) > 0)).IsTrue();

    /// <summary>Checks two values are equal exactly when all their parts are.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Equality_ComparesEveryPart() =>
        await Assert.That(static () => Gen.Select(
            ValidValues.Number,
            ValidValues.Number,
            ValidValues.Number,
            static (red, green, blue) => new RgbColorComponents(red, green, blue)).Equality()).ThrowsNothing();
}
