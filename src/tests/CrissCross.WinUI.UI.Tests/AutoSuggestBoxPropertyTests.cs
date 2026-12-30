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
using AutoSuggestBox = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestBox;
using FontIcon = CrissCross.Reactive.WinUI.UI.Controls.FontIcon;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using AutoSuggestBox = CrissCross.WinUI.UI.Controls.AutoSuggestBox;
using FontIcon = CrissCross.WinUI.UI.Controls.FontIcon;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="AutoSuggestBox"/>.</summary>
public sealed partial class AutoSuggestBoxPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new AutoSuggestBox(),
                SettingCheck.Of<AutoSuggestBox, bool>(
                    nameof(AutoSuggestBox.IsSuggestionListOpen),
                    Gen.Bool,
                    static (owner, value) => owner.IsSuggestionListOpen = value,
                    static owner => owner.IsSuggestionListOpen),
                SettingCheck.Of<AutoSuggestBox, bool>(
                    nameof(AutoSuggestBox.IsSuggestionListOpen),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(AutoSuggestBox.IsSuggestionListOpenProperty, value),
                    static owner => owner.IsSuggestionListOpen),
                SettingCheck.Of<AutoSuggestBox, string>(nameof(AutoSuggestBox.Text), Gen.String, static (owner, value) => owner.Text = value, static owner => owner.Text),
                SettingCheck.Of<AutoSuggestBox, string>(
                    nameof(AutoSuggestBox.Text),
                    Gen.String,
                    static (owner, value) => owner.SetValue(AutoSuggestBox.TextProperty, value),
                    static owner => owner.Text),
                SettingCheck.Of<AutoSuggestBox, string>(
                    nameof(AutoSuggestBox.PlaceholderText),
                    Gen.String,
                    static (owner, value) => owner.PlaceholderText = value,
                    static owner => owner.PlaceholderText),
                SettingCheck.Of<AutoSuggestBox, string>(
                    nameof(AutoSuggestBox.PlaceholderText),
                    Gen.String,
                    static (owner, value) => owner.SetValue(AutoSuggestBox.PlaceholderTextProperty, value),
                    static owner => owner.PlaceholderText),
                SettingCheck.Of<AutoSuggestBox, double>(
                    nameof(AutoSuggestBox.MaxSuggestionListHeight),
                    ValidValues.Length,
                    static (owner, value) => owner.MaxSuggestionListHeight = value,
                    static owner => owner.MaxSuggestionListHeight),
                SettingCheck.Of<AutoSuggestBox, double>(
                    nameof(AutoSuggestBox.MaxSuggestionListHeight),
                    ValidValues.Length,
                    static (owner, value) => owner.SetValue(AutoSuggestBox.MaxSuggestionListHeightProperty, value),
                    static owner => owner.MaxSuggestionListHeight),
                SettingCheck.Of<AutoSuggestBox, bool>(
                    nameof(AutoSuggestBox.UpdateTextOnSelect),
                    Gen.Bool,
                    static (owner, value) => owner.UpdateTextOnSelect = value,
                    static owner => owner.UpdateTextOnSelect)) > 0)).IsTrue();

    /// <summary>Checks the settings from UpdateTextOnSelect on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromUpdateTextOnSelect_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new AutoSuggestBox(),
                SettingCheck.Of<AutoSuggestBox, bool>(
                    nameof(AutoSuggestBox.UpdateTextOnSelect),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(AutoSuggestBox.UpdateTextOnSelectProperty, value),
                    static owner => owner.UpdateTextOnSelect),
                SettingCheck.Of<AutoSuggestBox, IconElement?>(
                    nameof(AutoSuggestBox.Icon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.Icon = value,
                    static owner => owner.Icon),
                SettingCheck.Of<AutoSuggestBox, IconElement?>(
                    nameof(AutoSuggestBox.Icon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.SetValue(AutoSuggestBox.IconProperty, value),
                    static owner => owner.Icon)) > 0)).IsTrue();
}
