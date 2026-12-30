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
using FluentNavigationWindowChrome = CrissCross.Reactive.WinUI.UI.Controls.FluentNavigationWindowChrome;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using FluentNavigationWindowChrome = CrissCross.WinUI.UI.Controls.FluentNavigationWindowChrome;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="FluentNavigationWindowChrome"/>.</summary>
public sealed partial class FluentNavigationWindowChromePropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new FluentNavigationWindowChrome(),
                SettingCheck.Of<FluentNavigationWindowChrome, ImageSource?>(
                    nameof(FluentNavigationWindowChrome.TitleIcon),
                    Gen.Const(static () => (ImageSource)new BitmapImage()).Null(),
                    static (owner, value) => owner.TitleIcon = value,
                    static owner => owner.TitleIcon),
                SettingCheck.Of<FluentNavigationWindowChrome, ImageSource?>(
                    nameof(FluentNavigationWindowChrome.TitleIcon),
                    Gen.Const(static () => (ImageSource)new BitmapImage()).Null(),
                    static (owner, value) => owner.SetValue(FluentNavigationWindowChrome.TitleIconProperty, value),
                    static owner => owner.TitleIcon),
                SettingCheck.Of<FluentNavigationWindowChrome, object?>(
                    nameof(FluentNavigationWindowChrome.TitleContent),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.TitleContent = value,
                    static owner => owner.TitleContent),
                SettingCheck.Of<FluentNavigationWindowChrome, object?>(
                    nameof(FluentNavigationWindowChrome.TitleContent),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.SetValue(FluentNavigationWindowChrome.TitleContentProperty, value),
                    static owner => owner.TitleContent),
                SettingCheck.Of<FluentNavigationWindowChrome, object?>(
                    nameof(FluentNavigationWindowChrome.TitleHeader),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.TitleHeader = value,
                    static owner => owner.TitleHeader),
                SettingCheck.Of<FluentNavigationWindowChrome, object?>(
                    nameof(FluentNavigationWindowChrome.TitleHeader),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.SetValue(FluentNavigationWindowChrome.TitleHeaderProperty, value),
                    static owner => owner.TitleHeader),
                SettingCheck.Of<FluentNavigationWindowChrome, object?>(
                    nameof(FluentNavigationWindowChrome.TopContent),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.TopContent = value,
                    static owner => owner.TopContent),
                SettingCheck.Of<FluentNavigationWindowChrome, object?>(
                    nameof(FluentNavigationWindowChrome.TopContent),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.SetValue(FluentNavigationWindowChrome.TopContentProperty, value),
                    static owner => owner.TopContent)) > 0)).IsTrue();

    /// <summary>Checks the settings from LeftContent on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromLeftContent_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new FluentNavigationWindowChrome(),
                SettingCheck.Of<FluentNavigationWindowChrome, object?>(
                    nameof(FluentNavigationWindowChrome.LeftContent),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.LeftContent = value,
                    static owner => owner.LeftContent),
                SettingCheck.Of<FluentNavigationWindowChrome, object?>(
                    nameof(FluentNavigationWindowChrome.LeftContent),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.SetValue(FluentNavigationWindowChrome.LeftContentProperty, value),
                    static owner => owner.LeftContent),
                SettingCheck.Of<FluentNavigationWindowChrome, object?>(
                    nameof(FluentNavigationWindowChrome.RightContent),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.RightContent = value,
                    static owner => owner.RightContent),
                SettingCheck.Of<FluentNavigationWindowChrome, object?>(
                    nameof(FluentNavigationWindowChrome.RightContent),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.SetValue(FluentNavigationWindowChrome.RightContentProperty, value),
                    static owner => owner.RightContent),
                SettingCheck.Of<FluentNavigationWindowChrome, object?>(
                    nameof(FluentNavigationWindowChrome.BottomContent),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.BottomContent = value,
                    static owner => owner.BottomContent),
                SettingCheck.Of<FluentNavigationWindowChrome, object?>(
                    nameof(FluentNavigationWindowChrome.BottomContent),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.SetValue(FluentNavigationWindowChrome.BottomContentProperty, value),
                    static owner => owner.BottomContent),
                SettingCheck.Of<FluentNavigationWindowChrome, bool>(
                    nameof(FluentNavigationWindowChrome.ShowMaximize),
                    Gen.Bool,
                    static (owner, value) => owner.ShowMaximize = value,
                    static owner => owner.ShowMaximize),
                SettingCheck.Of<FluentNavigationWindowChrome, bool>(
                    nameof(FluentNavigationWindowChrome.ShowMaximize),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(FluentNavigationWindowChrome.ShowMaximizeProperty, value),
                    static owner => owner.ShowMaximize)) > 0)).IsTrue();

    /// <summary>Checks the settings from ShowMinimize on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromShowMinimize_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new FluentNavigationWindowChrome(),
                SettingCheck.Of<FluentNavigationWindowChrome, bool>(
                    nameof(FluentNavigationWindowChrome.ShowMinimize),
                    Gen.Bool,
                    static (owner, value) => owner.ShowMinimize = value,
                    static owner => owner.ShowMinimize),
                SettingCheck.Of<FluentNavigationWindowChrome, bool>(
                    nameof(FluentNavigationWindowChrome.ShowMinimize),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(FluentNavigationWindowChrome.ShowMinimizeProperty, value),
                    static owner => owner.ShowMinimize),
                SettingCheck.Of<FluentNavigationWindowChrome, bool>(
                    nameof(FluentNavigationWindowChrome.ShowHelp),
                    Gen.Bool,
                    static (owner, value) => owner.ShowHelp = value,
                    static owner => owner.ShowHelp),
                SettingCheck.Of<FluentNavigationWindowChrome, bool>(
                    nameof(FluentNavigationWindowChrome.ShowHelp),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(FluentNavigationWindowChrome.ShowHelpProperty, value),
                    static owner => owner.ShowHelp),
                SettingCheck.Of<FluentNavigationWindowChrome, bool>(
                    nameof(FluentNavigationWindowChrome.ShowClose),
                    Gen.Bool,
                    static (owner, value) => owner.ShowClose = value,
                    static owner => owner.ShowClose),
                SettingCheck.Of<FluentNavigationWindowChrome, bool>(
                    nameof(FluentNavigationWindowChrome.ShowClose),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(FluentNavigationWindowChrome.ShowCloseProperty, value),
                    static owner => owner.ShowClose)) > 0)).IsTrue();
}
