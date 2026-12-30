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
using Button = CrissCross.Reactive.WinUI.UI.Controls.Button;
using ControlAppearance = CrissCross.Reactive.WinUI.UI.Controls.ControlAppearance;
using FontIcon = CrissCross.Reactive.WinUI.UI.Controls.FontIcon;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Button = CrissCross.WinUI.UI.Controls.Button;
using ControlAppearance = CrissCross.WinUI.UI.Controls.ControlAppearance;
using FontIcon = CrissCross.WinUI.UI.Controls.FontIcon;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="Button"/>.</summary>
public sealed partial class ButtonPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new Button(),
                SettingCheck.Of<Button, IconElement?>(
                    nameof(Button.Icon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.Icon = value,
                    static owner => owner.Icon),
                SettingCheck.Of<Button, IconElement?>(
                    nameof(Button.Icon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.SetValue(Button.IconProperty, value),
                    static owner => owner.Icon),
                SettingCheck.Of<Button, ControlAppearance>(
                    nameof(Button.Appearance),
                    Gen.Enum<ControlAppearance>(),
                    static (owner, value) => owner.Appearance = value,
                    static owner => owner.Appearance),
                SettingCheck.Of<Button, ControlAppearance>(
                    nameof(Button.Appearance),
                    Gen.Enum<ControlAppearance>(),
                    static (owner, value) => owner.SetValue(Button.AppearanceProperty, value),
                    static owner => owner.Appearance),
                SettingCheck.Of<Button, Brush>(
                    nameof(Button.MouseOverBackground),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.MouseOverBackground = value,
                    static owner => owner.MouseOverBackground),
                SettingCheck.Of<Button, Brush>(
                    nameof(Button.MouseOverBackground),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.SetValue(Button.MouseOverBackgroundProperty, value),
                    static owner => owner.MouseOverBackground),
                SettingCheck.Of<Button, Brush>(
                    nameof(Button.MouseOverBorderBrush),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.MouseOverBorderBrush = value,
                    static owner => owner.MouseOverBorderBrush),
                SettingCheck.Of<Button, Brush>(
                    nameof(Button.MouseOverBorderBrush),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.SetValue(Button.MouseOverBorderBrushProperty, value),
                    static owner => owner.MouseOverBorderBrush)) > 0)).IsTrue();

    /// <summary>Checks the settings from PressedForeground on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromPressedForeground_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new Button(),
                SettingCheck.Of<Button, Brush>(
                    nameof(Button.PressedForeground),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.PressedForeground = value,
                    static owner => owner.PressedForeground),
                SettingCheck.Of<Button, Brush>(
                    nameof(Button.PressedForeground),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.SetValue(Button.PressedForegroundProperty, value),
                    static owner => owner.PressedForeground),
                SettingCheck.Of<Button, Brush>(
                    nameof(Button.PressedBackground),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.PressedBackground = value,
                    static owner => owner.PressedBackground),
                SettingCheck.Of<Button, Brush>(
                    nameof(Button.PressedBackground),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.SetValue(Button.PressedBackgroundProperty, value),
                    static owner => owner.PressedBackground),
                SettingCheck.Of<Button, Brush>(
                    nameof(Button.PressedBorderBrush),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.PressedBorderBrush = value,
                    static owner => owner.PressedBorderBrush),
                SettingCheck.Of<Button, Brush>(
                    nameof(Button.PressedBorderBrush),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.SetValue(Button.PressedBorderBrushProperty, value),
                    static owner => owner.PressedBorderBrush)) > 0)).IsTrue();
}
