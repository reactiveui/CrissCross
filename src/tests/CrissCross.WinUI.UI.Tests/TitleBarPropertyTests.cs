// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;
using Windows.UI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Appearance;
using CrissCross.Reactive.WinUI.UI.Controls;
using ApplicationTheme = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationTheme;
using FontIcon = CrissCross.Reactive.WinUI.UI.Controls.FontIcon;
using TitleBar = CrissCross.Reactive.WinUI.UI.Controls.TitleBar;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Appearance;
using CrissCross.WinUI.UI.Controls;
using ApplicationTheme = CrissCross.WinUI.UI.Appearance.ApplicationTheme;
using FontIcon = CrissCross.WinUI.UI.Controls.FontIcon;
using TitleBar = CrissCross.WinUI.UI.Controls.TitleBar;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="TitleBar"/>.</summary>
public sealed partial class TitleBarPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new TitleBar(),
                SettingCheck.Of<TitleBar, ApplicationTheme>(
                    nameof(TitleBar.ApplicationTheme),
                    Gen.Enum<ApplicationTheme>(),
                    static (owner, value) => owner.ApplicationTheme = value,
                    static owner => owner.ApplicationTheme),
                SettingCheck.Of<TitleBar, ApplicationTheme>(
                    nameof(TitleBar.ApplicationTheme),
                    Gen.Enum<ApplicationTheme>(),
                    static (owner, value) => owner.SetValue(TitleBar.ApplicationThemeProperty, value),
                    static owner => owner.ApplicationTheme),
                SettingCheck.Of<TitleBar, string>(nameof(TitleBar.Title), Gen.String, static (owner, value) => owner.Title = value, static owner => owner.Title),
                SettingCheck.Of<TitleBar, string>(
                    nameof(TitleBar.Title),
                    Gen.String,
                    static (owner, value) => owner.SetValue(TitleBar.TitleProperty, value),
                    static owner => owner.Title),
                SettingCheck.Of<TitleBar, object>(
                    nameof(TitleBar.Header),
                    Gen.String.Select(static text => (object)text),
                    static (owner, value) => owner.Header = value,
                    static owner => owner.Header),
                SettingCheck.Of<TitleBar, object>(
                    nameof(TitleBar.Header),
                    Gen.String.Select(static text => (object)text),
                    static (owner, value) => owner.SetValue(TitleBar.HeaderProperty, value),
                    static owner => owner.Header),
                SettingCheck.Of<TitleBar, object>(
                    nameof(TitleBar.TitleContent),
                    Gen.String.Select(static text => (object)text),
                    static (owner, value) => owner.TitleContent = value,
                    static owner => owner.TitleContent),
                SettingCheck.Of<TitleBar, object>(
                    nameof(TitleBar.TitleContent),
                    Gen.String.Select(static text => (object)text),
                    static (owner, value) => owner.SetValue(TitleBar.TitleContentProperty, value),
                    static owner => owner.TitleContent),
                SettingCheck.Of<TitleBar, Brush>(
                    nameof(TitleBar.ButtonsForeground),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.ButtonsForeground = value,
                    static owner => owner.ButtonsForeground)) > 0)).IsTrue();

    /// <summary>Checks the settings from ButtonsForeground on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromButtonsForeground_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new TitleBar(),
                SettingCheck.Of<TitleBar, Brush>(
                    nameof(TitleBar.ButtonsForeground),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.SetValue(TitleBar.ButtonsForegroundProperty, value),
                    static owner => owner.ButtonsForeground),
                SettingCheck.Of<TitleBar, Brush>(
                    nameof(TitleBar.ButtonsBackground),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.ButtonsBackground = value,
                    static owner => owner.ButtonsBackground),
                SettingCheck.Of<TitleBar, Brush>(
                    nameof(TitleBar.ButtonsBackground),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.SetValue(TitleBar.ButtonsBackgroundProperty, value),
                    static owner => owner.ButtonsBackground),
                SettingCheck.Of<TitleBar, bool>(
                    nameof(TitleBar.ForceShutdown),
                    Gen.Bool,
                    static (owner, value) => owner.ForceShutdown = value,
                    static owner => owner.ForceShutdown),
                SettingCheck.Of<TitleBar, bool>(
                    nameof(TitleBar.ForceShutdown),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(TitleBar.ForceShutdownProperty, value),
                    static owner => owner.ForceShutdown),
                SettingCheck.Of<TitleBar, bool>(nameof(TitleBar.ShowMaximize), Gen.Bool, static (owner, value) => owner.ShowMaximize = value, static owner => owner.ShowMaximize),
                SettingCheck.Of<TitleBar, bool>(
                    nameof(TitleBar.ShowMaximize),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(TitleBar.ShowMaximizeProperty, value),
                    static owner => owner.ShowMaximize),
                SettingCheck.Of<TitleBar, bool>(nameof(TitleBar.ShowMinimize), Gen.Bool, static (owner, value) => owner.ShowMinimize = value, static owner => owner.ShowMinimize),
                SettingCheck.Of<TitleBar, bool>(
                    nameof(TitleBar.ShowMinimize),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(TitleBar.ShowMinimizeProperty, value),
                    static owner => owner.ShowMinimize),
                SettingCheck.Of<TitleBar, bool>(nameof(TitleBar.ShowHelp), Gen.Bool, static (owner, value) => owner.ShowHelp = value, static owner => owner.ShowHelp),
                SettingCheck.Of<TitleBar, bool>(
                    nameof(TitleBar.ShowHelp),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(TitleBar.ShowHelpProperty, value),
                    static owner => owner.ShowHelp),
                SettingCheck.Of<TitleBar, bool>(nameof(TitleBar.ShowClose), Gen.Bool, static (owner, value) => owner.ShowClose = value, static owner => owner.ShowClose)) > 0)).IsTrue();

    /// <summary>Checks the settings from ShowClose on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromShowClose_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new TitleBar(),
                SettingCheck.Of<TitleBar, bool>(
                    nameof(TitleBar.ShowClose),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(TitleBar.ShowCloseProperty, value),
                    static owner => owner.ShowClose),
                SettingCheck.Of<TitleBar, bool>(nameof(TitleBar.CanMaximize), Gen.Bool, static (owner, value) => owner.CanMaximize = value, static owner => owner.CanMaximize),
                SettingCheck.Of<TitleBar, bool>(
                    nameof(TitleBar.CanMaximize),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(TitleBar.CanMaximizeProperty, value),
                    static owner => owner.CanMaximize),
                SettingCheck.Of<TitleBar, IconElement?>(
                    nameof(TitleBar.Icon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.Icon = value,
                    static owner => owner.Icon),
                SettingCheck.Of<TitleBar, IconElement?>(
                    nameof(TitleBar.Icon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.SetValue(TitleBar.IconProperty, value),
                    static owner => owner.Icon),
                SettingCheck.Of<TitleBar, ObservableCollection<FrameworkElement>>(
                    nameof(TitleBar.Content),
                    Gen.Const(static () => new ObservableCollection<FrameworkElement>()),
                    static (owner, value) => owner.Content = value,
                    static owner => owner.Content),
                SettingCheck.Of<TitleBar, ObservableCollection<FrameworkElement>>(
                    nameof(TitleBar.Content),
                    Gen.Const(static () => new ObservableCollection<FrameworkElement>()),
                    static (owner, value) => owner.SetValue(TitleBar.ContentProperty, value),
                    static owner => owner.Content),
                SettingCheck.Of<TitleBar, bool>(
                    nameof(TitleBar.CloseWindowByDoubleClickOnIcon),
                    Gen.Bool,
                    static (owner, value) => owner.CloseWindowByDoubleClickOnIcon = value,
                    static owner => owner.CloseWindowByDoubleClickOnIcon),
                SettingCheck.Of<TitleBar, bool>(
                    nameof(TitleBar.CloseWindowByDoubleClickOnIcon),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(TitleBar.CloseWindowByDoubleClickOnIconProperty, value),
                    static owner => owner.CloseWindowByDoubleClickOnIcon)) > 0)).IsTrue();
}
