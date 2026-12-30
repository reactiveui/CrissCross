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
using Snackbar = CrissCross.Reactive.WinUI.UI.Controls.Snackbar;
using SnackbarPresenter = CrissCross.Reactive.WinUI.UI.Controls.SnackbarPresenter;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using ControlAppearance = CrissCross.WinUI.UI.Controls.ControlAppearance;
using FontIcon = CrissCross.WinUI.UI.Controls.FontIcon;
using Snackbar = CrissCross.WinUI.UI.Controls.Snackbar;
using SnackbarPresenter = CrissCross.WinUI.UI.Controls.SnackbarPresenter;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="Snackbar"/>.</summary>
public sealed partial class SnackbarPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new Snackbar(new SnackbarPresenter()),
                SettingCheck.Of<Snackbar, bool>(
                    nameof(Snackbar.IsCloseButtonEnabled),
                    Gen.Bool,
                    static (owner, value) => owner.IsCloseButtonEnabled = value,
                    static owner => owner.IsCloseButtonEnabled),
                SettingCheck.Of<Snackbar, bool>(
                    nameof(Snackbar.IsCloseButtonEnabled),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(Snackbar.IsCloseButtonEnabledProperty, value),
                    static owner => owner.IsCloseButtonEnabled),
                SettingCheck.Of<Snackbar, TranslateTransform>(
                    nameof(Snackbar.SlideTransform),
                    Gen.Const(static () => new TranslateTransform()),
                    static (owner, value) => owner.SlideTransform = value,
                    static owner => owner.SlideTransform),
                SettingCheck.Of<Snackbar, TranslateTransform>(
                    nameof(Snackbar.SlideTransform),
                    Gen.Const(static () => new TranslateTransform()),
                    static (owner, value) => owner.SetValue(Snackbar.SlideTransformProperty, value),
                    static owner => owner.SlideTransform),
                SettingCheck.Of<Snackbar, bool>(nameof(Snackbar.IsShown), Gen.Bool, static (owner, value) => owner.IsShown = value, static owner => owner.IsShown),
                SettingCheck.Of<Snackbar, bool>(
                    nameof(Snackbar.IsShown),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(Snackbar.IsShownProperty, value),
                    static owner => owner.IsShown),
                SettingCheck.Of<Snackbar, TimeSpan>(
                    nameof(Snackbar.Timeout),
                    ValidValues.Count.Select(static seconds => TimeSpan.FromSeconds(seconds)),
                    static (owner, value) => owner.Timeout = value,
                    static owner => owner.Timeout),
                SettingCheck.Of<Snackbar, TimeSpan>(
                    nameof(Snackbar.Timeout),
                    ValidValues.Count.Select(static seconds => TimeSpan.FromSeconds(seconds)),
                    static (owner, value) => owner.SetValue(Snackbar.TimeoutProperty, value),
                    static owner => owner.Timeout),
                SettingCheck.Of<Snackbar, object>(
                    nameof(Snackbar.Title),
                    Gen.String.Select(static text => (object)text),
                    static (owner, value) => owner.Title = value,
                    static owner => owner.Title)) > 0)).IsTrue();

    /// <summary>Checks the settings from Title on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromTitle_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new Snackbar(new SnackbarPresenter()),
                SettingCheck.Of<Snackbar, object>(
                    nameof(Snackbar.Title),
                    Gen.String.Select(static text => (object)text),
                    static (owner, value) => owner.SetValue(Snackbar.TitleProperty, value),
                    static owner => owner.Title),
                SettingCheck.Of<Snackbar, DataTemplate>(
                    nameof(Snackbar.TitleTemplate),
                    Gen.Const(static () => new DataTemplate()),
                    static (owner, value) => owner.TitleTemplate = value,
                    static owner => owner.TitleTemplate),
                SettingCheck.Of<Snackbar, DataTemplate>(
                    nameof(Snackbar.TitleTemplate),
                    Gen.Const(static () => new DataTemplate()),
                    static (owner, value) => owner.SetValue(Snackbar.TitleTemplateProperty, value),
                    static owner => owner.TitleTemplate),
                SettingCheck.Of<Snackbar, IconElement?>(
                    nameof(Snackbar.Icon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.Icon = value,
                    static owner => owner.Icon),
                SettingCheck.Of<Snackbar, IconElement?>(
                    nameof(Snackbar.Icon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.SetValue(Snackbar.IconProperty, value),
                    static owner => owner.Icon),
                SettingCheck.Of<Snackbar, ControlAppearance>(
                    nameof(Snackbar.Appearance),
                    Gen.Enum<ControlAppearance>(),
                    static (owner, value) => owner.Appearance = value,
                    static owner => owner.Appearance),
                SettingCheck.Of<Snackbar, ControlAppearance>(
                    nameof(Snackbar.Appearance),
                    Gen.Enum<ControlAppearance>(),
                    static (owner, value) => owner.SetValue(Snackbar.AppearanceProperty, value),
                    static owner => owner.Appearance),
                SettingCheck.Of<Snackbar, Brush>(
                    nameof(Snackbar.ContentForeground),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.ContentForeground = value,
                    static owner => owner.ContentForeground)) > 0)).IsTrue();

    /// <summary>Checks the settings from ContentForeground on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromContentForeground_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new Snackbar(new SnackbarPresenter()),
                SettingCheck.Of<Snackbar, Brush>(
                    nameof(Snackbar.ContentForeground),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.SetValue(Snackbar.ContentForegroundProperty, value),
                    static owner => owner.ContentForeground)) > 0)).IsTrue();
}
