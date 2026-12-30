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
using CrissCross.Reactive.WinUI.UI.Controls;
using BezelButton = CrissCross.Reactive.WinUI.UI.Controls.BezelButton;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using BezelButton = CrissCross.WinUI.UI.Controls.BezelButton;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="BezelButton"/>.</summary>
public sealed partial class BezelButtonPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new BezelButton(),
                SettingCheck.Of<BezelButton, Brush>(
                    nameof(BezelButton.GlareOpacityMask),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.GlareOpacityMask = value,
                    static owner => owner.GlareOpacityMask),
                SettingCheck.Of<BezelButton, Brush>(
                    nameof(BezelButton.GlareOpacityMask),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.SetValue(BezelButton.GlareOpacityMaskProperty, value),
                    static owner => owner.GlareOpacityMask),
                SettingCheck.Of<BezelButton, Brush>(
                    nameof(BezelButton.PressedBrush),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.PressedBrush = value,
                    static owner => owner.PressedBrush),
                SettingCheck.Of<BezelButton, Brush>(
                    nameof(BezelButton.PressedBrush),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.SetValue(BezelButton.PressedBrushProperty, value),
                    static owner => owner.PressedBrush)) > 0)).IsTrue();
}
