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
using TextBox = CrissCross.Reactive.WinUI.UI.Controls.TextBox;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using ElementPlacement = CrissCross.WinUI.UI.Controls.ElementPlacement;
using FontIcon = CrissCross.WinUI.UI.Controls.FontIcon;
using TextBox = CrissCross.WinUI.UI.Controls.TextBox;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="TextBox"/>.</summary>
public sealed partial class TextBoxPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new TextBox(),
                SettingCheck.Of<TextBox, IconElement?>(
                    nameof(TextBox.Icon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.Icon = value,
                    static owner => owner.Icon),
                SettingCheck.Of<TextBox, IconElement?>(
                    nameof(TextBox.Icon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.SetValue(TextBox.IconProperty, value),
                    static owner => owner.Icon),
                SettingCheck.Of<TextBox, ElementPlacement>(
                    nameof(TextBox.IconPlacement),
                    Gen.Enum<ElementPlacement>(),
                    static (owner, value) => owner.IconPlacement = value,
                    static owner => owner.IconPlacement),
                SettingCheck.Of<TextBox, ElementPlacement>(
                    nameof(TextBox.IconPlacement),
                    Gen.Enum<ElementPlacement>(),
                    static (owner, value) => owner.SetValue(TextBox.IconPlacementProperty, value),
                    static owner => owner.IconPlacement),
                SettingCheck.Of<TextBox, bool>(
                    nameof(TextBox.PlaceholderEnabled),
                    Gen.Bool,
                    static (owner, value) => owner.PlaceholderEnabled = value,
                    static owner => owner.PlaceholderEnabled),
                SettingCheck.Of<TextBox, bool>(
                    nameof(TextBox.PlaceholderEnabled),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(TextBox.PlaceholderEnabledProperty, value),
                    static owner => owner.PlaceholderEnabled),
                SettingCheck.Of<TextBox, bool>(
                    nameof(TextBox.ClearButtonEnabled),
                    Gen.Bool,
                    static (owner, value) => owner.ClearButtonEnabled = value,
                    static owner => owner.ClearButtonEnabled),
                SettingCheck.Of<TextBox, bool>(
                    nameof(TextBox.ClearButtonEnabled),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(TextBox.ClearButtonEnabledProperty, value),
                    static owner => owner.ClearButtonEnabled)) > 0)).IsTrue();

    /// <summary>Checks the settings from IsTextSelectionEnabled on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromIsTextSelectionEnabled_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new TextBox(),
                SettingCheck.Of<TextBox, bool>(
                    nameof(TextBox.IsTextSelectionEnabled),
                    Gen.Bool,
                    static (owner, value) => owner.IsTextSelectionEnabled = value,
                    static owner => owner.IsTextSelectionEnabled),
                SettingCheck.Of<TextBox, bool>(
                    nameof(TextBox.IsTextSelectionEnabled),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(TextBox.IsTextSelectionEnabledProperty, value),
                    static owner => owner.IsTextSelectionEnabled)) > 0)).IsTrue();
}
