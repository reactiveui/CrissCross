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
using ControlAppearance = CrissCross.Reactive.WinUI.UI.Controls.ControlAppearance;
using FontIcon = CrissCross.Reactive.WinUI.UI.Controls.FontIcon;
using MessageBoxChrome = CrissCross.Reactive.WinUI.UI.Controls.MessageBoxChrome;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using ControlAppearance = CrissCross.WinUI.UI.Controls.ControlAppearance;
using FontIcon = CrissCross.WinUI.UI.Controls.FontIcon;
using MessageBoxChrome = CrissCross.WinUI.UI.Controls.MessageBoxChrome;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="MessageBoxChrome"/>.</summary>
public sealed partial class MessageBoxChromePropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new MessageBoxChrome(),
                SettingCheck.Of<MessageBoxChrome, bool>(
                    nameof(MessageBoxChrome.ShowTitle),
                    Gen.Bool,
                    static (owner, value) => owner.ShowTitle = value,
                    static owner => owner.ShowTitle),
                SettingCheck.Of<MessageBoxChrome, bool>(
                    nameof(MessageBoxChrome.ShowTitle),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(MessageBoxChrome.ShowTitleProperty, value),
                    static owner => owner.ShowTitle),
                SettingCheck.Of<MessageBoxChrome, string>(
                    nameof(MessageBoxChrome.PrimaryButtonText),
                    Gen.String,
                    static (owner, value) => owner.PrimaryButtonText = value,
                    static owner => owner.PrimaryButtonText),
                SettingCheck.Of<MessageBoxChrome, string>(
                    nameof(MessageBoxChrome.PrimaryButtonText),
                    Gen.String,
                    static (owner, value) => owner.SetValue(MessageBoxChrome.PrimaryButtonTextProperty, value),
                    static owner => owner.PrimaryButtonText),
                SettingCheck.Of<MessageBoxChrome, string>(
                    nameof(MessageBoxChrome.SecondaryButtonText),
                    Gen.String,
                    static (owner, value) => owner.SecondaryButtonText = value,
                    static owner => owner.SecondaryButtonText),
                SettingCheck.Of<MessageBoxChrome, string>(
                    nameof(MessageBoxChrome.SecondaryButtonText),
                    Gen.String,
                    static (owner, value) => owner.SetValue(MessageBoxChrome.SecondaryButtonTextProperty, value),
                    static owner => owner.SecondaryButtonText),
                SettingCheck.Of<MessageBoxChrome, string>(
                    nameof(MessageBoxChrome.CloseButtonText),
                    Gen.String,
                    static (owner, value) => owner.CloseButtonText = value,
                    static owner => owner.CloseButtonText),
                SettingCheck.Of<MessageBoxChrome, string>(
                    nameof(MessageBoxChrome.CloseButtonText),
                    Gen.String,
                    static (owner, value) => owner.SetValue(MessageBoxChrome.CloseButtonTextProperty, value),
                    static owner => owner.CloseButtonText)) > 0)).IsTrue();

    /// <summary>Checks the settings from PrimaryButtonIcon on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromPrimaryButtonIcon_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new MessageBoxChrome(),
                SettingCheck.Of<MessageBoxChrome, IconElement?>(
                    nameof(MessageBoxChrome.PrimaryButtonIcon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.PrimaryButtonIcon = value,
                    static owner => owner.PrimaryButtonIcon),
                SettingCheck.Of<MessageBoxChrome, IconElement?>(
                    nameof(MessageBoxChrome.PrimaryButtonIcon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.SetValue(MessageBoxChrome.PrimaryButtonIconProperty, value),
                    static owner => owner.PrimaryButtonIcon),
                SettingCheck.Of<MessageBoxChrome, IconElement?>(
                    nameof(MessageBoxChrome.SecondaryButtonIcon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.SecondaryButtonIcon = value,
                    static owner => owner.SecondaryButtonIcon),
                SettingCheck.Of<MessageBoxChrome, IconElement?>(
                    nameof(MessageBoxChrome.SecondaryButtonIcon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.SetValue(MessageBoxChrome.SecondaryButtonIconProperty, value),
                    static owner => owner.SecondaryButtonIcon),
                SettingCheck.Of<MessageBoxChrome, IconElement?>(
                    nameof(MessageBoxChrome.CloseButtonIcon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.CloseButtonIcon = value,
                    static owner => owner.CloseButtonIcon),
                SettingCheck.Of<MessageBoxChrome, IconElement?>(
                    nameof(MessageBoxChrome.CloseButtonIcon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.SetValue(MessageBoxChrome.CloseButtonIconProperty, value),
                    static owner => owner.CloseButtonIcon),
                SettingCheck.Of<MessageBoxChrome, ControlAppearance>(
                    nameof(MessageBoxChrome.PrimaryButtonAppearance),
                    Gen.Enum<ControlAppearance>(),
                    static (owner, value) => owner.PrimaryButtonAppearance = value,
                    static owner => owner.PrimaryButtonAppearance),
                SettingCheck.Of<MessageBoxChrome, ControlAppearance>(
                    nameof(MessageBoxChrome.PrimaryButtonAppearance),
                    Gen.Enum<ControlAppearance>(),
                    static (owner, value) => owner.SetValue(MessageBoxChrome.PrimaryButtonAppearanceProperty, value),
                    static owner => owner.PrimaryButtonAppearance)) > 0)).IsTrue();

    /// <summary>Checks the settings from SecondaryButtonAppearance on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromSecondaryButtonAppearance_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new MessageBoxChrome(),
                SettingCheck.Of<MessageBoxChrome, ControlAppearance>(
                    nameof(MessageBoxChrome.SecondaryButtonAppearance),
                    Gen.Enum<ControlAppearance>(),
                    static (owner, value) => owner.SecondaryButtonAppearance = value,
                    static owner => owner.SecondaryButtonAppearance),
                SettingCheck.Of<MessageBoxChrome, ControlAppearance>(
                    nameof(MessageBoxChrome.SecondaryButtonAppearance),
                    Gen.Enum<ControlAppearance>(),
                    static (owner, value) => owner.SetValue(MessageBoxChrome.SecondaryButtonAppearanceProperty, value),
                    static owner => owner.SecondaryButtonAppearance),
                SettingCheck.Of<MessageBoxChrome, ControlAppearance>(
                    nameof(MessageBoxChrome.CloseButtonAppearance),
                    Gen.Enum<ControlAppearance>(),
                    static (owner, value) => owner.CloseButtonAppearance = value,
                    static owner => owner.CloseButtonAppearance),
                SettingCheck.Of<MessageBoxChrome, ControlAppearance>(
                    nameof(MessageBoxChrome.CloseButtonAppearance),
                    Gen.Enum<ControlAppearance>(),
                    static (owner, value) => owner.SetValue(MessageBoxChrome.CloseButtonAppearanceProperty, value),
                    static owner => owner.CloseButtonAppearance),
                SettingCheck.Of<MessageBoxChrome, bool>(
                    nameof(MessageBoxChrome.IsSecondaryButtonEnabled),
                    Gen.Bool,
                    static (owner, value) => owner.IsSecondaryButtonEnabled = value,
                    static owner => owner.IsSecondaryButtonEnabled),
                SettingCheck.Of<MessageBoxChrome, bool>(
                    nameof(MessageBoxChrome.IsSecondaryButtonEnabled),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(MessageBoxChrome.IsSecondaryButtonEnabledProperty, value),
                    static owner => owner.IsSecondaryButtonEnabled),
                SettingCheck.Of<MessageBoxChrome, bool>(
                    nameof(MessageBoxChrome.IsPrimaryButtonEnabled),
                    Gen.Bool,
                    static (owner, value) => owner.IsPrimaryButtonEnabled = value,
                    static owner => owner.IsPrimaryButtonEnabled),
                SettingCheck.Of<MessageBoxChrome, bool>(
                    nameof(MessageBoxChrome.IsPrimaryButtonEnabled),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(MessageBoxChrome.IsPrimaryButtonEnabledProperty, value),
                    static owner => owner.IsPrimaryButtonEnabled)) > 0)).IsTrue();
}
