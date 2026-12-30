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
using ElementPlacement = CrissCross.Reactive.WinUI.UI.Controls.ElementPlacement;
using FontIcon = CrissCross.Reactive.WinUI.UI.Controls.FontIcon;
using PasswordBox = CrissCross.Reactive.WinUI.UI.Controls.PasswordBox;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using ElementPlacement = CrissCross.WinUI.UI.Controls.ElementPlacement;
using FontIcon = CrissCross.WinUI.UI.Controls.FontIcon;
using PasswordBox = CrissCross.WinUI.UI.Controls.PasswordBox;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="PasswordBox"/>.</summary>
public sealed partial class PasswordBoxPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new PasswordBox(),
                SettingCheck.Of<PasswordBox, string>(nameof(PasswordBox.Password), Gen.String, static (owner, value) => owner.Password = value, static owner => owner.Password),
                SettingCheck.Of<PasswordBox, string>(
                    nameof(PasswordBox.Password),
                    Gen.String,
                    static (owner, value) => owner.SetValue(PasswordBox.PasswordProperty, value),
                    static owner => owner.Password),
                SettingCheck.Of<PasswordBox, char>(
                    nameof(PasswordBox.PasswordChar),
                    Gen.Char,
                    static (owner, value) => owner.PasswordChar = value,
                    static owner => owner.PasswordChar),
                SettingCheck.Of<PasswordBox, char>(
                    nameof(PasswordBox.PasswordChar),
                    Gen.Char,
                    static (owner, value) => owner.SetValue(PasswordBox.PasswordCharProperty, value),
                    static owner => owner.PasswordChar),
                SettingCheck.Of<PasswordBox, bool>(
                    nameof(PasswordBox.RevealButtonEnabled),
                    Gen.Bool,
                    static (owner, value) => owner.RevealButtonEnabled = value,
                    static owner => owner.RevealButtonEnabled),
                SettingCheck.Of<PasswordBox, bool>(
                    nameof(PasswordBox.RevealButtonEnabled),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(PasswordBox.RevealButtonEnabledProperty, value),
                    static owner => owner.RevealButtonEnabled),
                SettingCheck.Of<PasswordBox, int>(
                    nameof(PasswordBox.MaxLength),
                    ValidValues.Count,
                    static (owner, value) => owner.MaxLength = value,
                    static owner => owner.MaxLength),
                SettingCheck.Of<PasswordBox, int>(
                    nameof(PasswordBox.MaxLength),
                    ValidValues.Count,
                    static (owner, value) => owner.SetValue(PasswordBox.MaxLengthProperty, value),
                    static owner => owner.MaxLength),
                SettingCheck.Of<PasswordBox, IconElement?>(
                    nameof(PasswordBox.Icon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.Icon = value,
                    static owner => owner.Icon)) > 0)).IsTrue();

    /// <summary>Checks the settings from Icon on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromIcon_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new PasswordBox(),
                SettingCheck.Of<PasswordBox, IconElement?>(
                    nameof(PasswordBox.Icon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.SetValue(PasswordBox.IconProperty, value),
                    static owner => owner.Icon),
                SettingCheck.Of<PasswordBox, ElementPlacement>(
                    nameof(PasswordBox.IconPlacement),
                    Gen.Enum<ElementPlacement>(),
                    static (owner, value) => owner.IconPlacement = value,
                    static owner => owner.IconPlacement),
                SettingCheck.Of<PasswordBox, ElementPlacement>(
                    nameof(PasswordBox.IconPlacement),
                    Gen.Enum<ElementPlacement>(),
                    static (owner, value) => owner.SetValue(PasswordBox.IconPlacementProperty, value),
                    static owner => owner.IconPlacement),
                SettingCheck.Of<PasswordBox, string>(
                    nameof(PasswordBox.PlaceholderText),
                    Gen.String,
                    static (owner, value) => owner.PlaceholderText = value,
                    static owner => owner.PlaceholderText),
                SettingCheck.Of<PasswordBox, string>(
                    nameof(PasswordBox.PlaceholderText),
                    Gen.String,
                    static (owner, value) => owner.SetValue(PasswordBox.PlaceholderTextProperty, value),
                    static owner => owner.PlaceholderText),
                SettingCheck.Of<PasswordBox, bool>(
                    nameof(PasswordBox.PlaceholderEnabled),
                    Gen.Bool,
                    static (owner, value) => owner.PlaceholderEnabled = value,
                    static owner => owner.PlaceholderEnabled),
                SettingCheck.Of<PasswordBox, bool>(
                    nameof(PasswordBox.PlaceholderEnabled),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(PasswordBox.PlaceholderEnabledProperty, value),
                    static owner => owner.PlaceholderEnabled),
                SettingCheck.Of<PasswordBox, bool>(
                    nameof(PasswordBox.ClearButtonEnabled),
                    Gen.Bool,
                    static (owner, value) => owner.ClearButtonEnabled = value,
                    static owner => owner.ClearButtonEnabled)) > 0)).IsTrue();

    /// <summary>Checks the settings from ClearButtonEnabled on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromClearButtonEnabled_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new PasswordBox(),
                SettingCheck.Of<PasswordBox, bool>(
                    nameof(PasswordBox.ClearButtonEnabled),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(PasswordBox.ClearButtonEnabledProperty, value),
                    static owner => owner.ClearButtonEnabled)) > 0)).IsTrue();
}
