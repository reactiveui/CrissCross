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
using ContentDialog = CrissCross.Reactive.WinUI.UI.Controls.ContentDialog;
using ControlAppearance = CrissCross.Reactive.WinUI.UI.Controls.ControlAppearance;
using FontIcon = CrissCross.Reactive.WinUI.UI.Controls.FontIcon;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using ContentDialog = CrissCross.WinUI.UI.Controls.ContentDialog;
using ControlAppearance = CrissCross.WinUI.UI.Controls.ControlAppearance;
using FontIcon = CrissCross.WinUI.UI.Controls.FontIcon;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="ContentDialog"/>.</summary>
public sealed partial class ContentDialogPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ContentDialog(),
                SettingCheck.Of<ContentDialog, object>(
                    nameof(ContentDialog.Title),
                    Gen.String.Select(static text => (object)text),
                    static (owner, value) => owner.Title = value,
                    static owner => owner.Title),
                SettingCheck.Of<ContentDialog, object>(
                    nameof(ContentDialog.Title),
                    Gen.String.Select(static text => (object)text),
                    static (owner, value) => owner.SetValue(ContentDialog.TitleProperty, value),
                    static owner => owner.Title),
                SettingCheck.Of<ContentDialog, DataTemplate>(
                    nameof(ContentDialog.TitleTemplate),
                    Gen.Const(static () => new DataTemplate()),
                    static (owner, value) => owner.TitleTemplate = value,
                    static owner => owner.TitleTemplate),
                SettingCheck.Of<ContentDialog, DataTemplate>(
                    nameof(ContentDialog.TitleTemplate),
                    Gen.Const(static () => new DataTemplate()),
                    static (owner, value) => owner.SetValue(ContentDialog.TitleTemplateProperty, value),
                    static owner => owner.TitleTemplate),
                SettingCheck.Of<ContentDialog, double>(
                    nameof(ContentDialog.DialogMaxWidth),
                    ValidValues.Length,
                    static (owner, value) => owner.DialogMaxWidth = value,
                    static owner => owner.DialogMaxWidth),
                SettingCheck.Of<ContentDialog, double>(
                    nameof(ContentDialog.DialogMaxWidth),
                    ValidValues.Length,
                    static (owner, value) => owner.SetValue(ContentDialog.DialogMaxWidthProperty, value),
                    static owner => owner.DialogMaxWidth),
                SettingCheck.Of<ContentDialog, double>(
                    nameof(ContentDialog.DialogMaxHeight),
                    ValidValues.Length,
                    static (owner, value) => owner.DialogMaxHeight = value,
                    static owner => owner.DialogMaxHeight),
                SettingCheck.Of<ContentDialog, double>(
                    nameof(ContentDialog.DialogMaxHeight),
                    ValidValues.Length,
                    static (owner, value) => owner.SetValue(ContentDialog.DialogMaxHeightProperty, value),
                    static owner => owner.DialogMaxHeight)) > 0)).IsTrue();

    /// <summary>Checks the settings from DialogMargin on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromDialogMargin_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ContentDialog(),
                SettingCheck.Of<ContentDialog, Thickness>(
                    nameof(ContentDialog.DialogMargin),
                    ValidValues.Length.Select(static side => new Thickness(side)),
                    static (owner, value) => owner.DialogMargin = value,
                    static owner => owner.DialogMargin),
                SettingCheck.Of<ContentDialog, Thickness>(
                    nameof(ContentDialog.DialogMargin),
                    ValidValues.Length.Select(static side => new Thickness(side)),
                    static (owner, value) => owner.SetValue(ContentDialog.DialogMarginProperty, value),
                    static owner => owner.DialogMargin),
                SettingCheck.Of<ContentDialog, string>(
                    nameof(ContentDialog.PrimaryButtonText),
                    Gen.String,
                    static (owner, value) => owner.PrimaryButtonText = value,
                    static owner => owner.PrimaryButtonText),
                SettingCheck.Of<ContentDialog, string>(
                    nameof(ContentDialog.PrimaryButtonText),
                    Gen.String,
                    static (owner, value) => owner.SetValue(ContentDialog.PrimaryButtonTextProperty, value),
                    static owner => owner.PrimaryButtonText),
                SettingCheck.Of<ContentDialog, string>(
                    nameof(ContentDialog.SecondaryButtonText),
                    Gen.String,
                    static (owner, value) => owner.SecondaryButtonText = value,
                    static owner => owner.SecondaryButtonText),
                SettingCheck.Of<ContentDialog, string>(
                    nameof(ContentDialog.SecondaryButtonText),
                    Gen.String,
                    static (owner, value) => owner.SetValue(ContentDialog.SecondaryButtonTextProperty, value),
                    static owner => owner.SecondaryButtonText),
                SettingCheck.Of<ContentDialog, string>(
                    nameof(ContentDialog.CloseButtonText),
                    Gen.String,
                    static (owner, value) => owner.CloseButtonText = value,
                    static owner => owner.CloseButtonText),
                SettingCheck.Of<ContentDialog, string>(
                    nameof(ContentDialog.CloseButtonText),
                    Gen.String,
                    static (owner, value) => owner.SetValue(ContentDialog.CloseButtonTextProperty, value),
                    static owner => owner.CloseButtonText)) > 0)).IsTrue();

    /// <summary>Checks the settings from PrimaryButtonIcon on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromPrimaryButtonIcon_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ContentDialog(),
                SettingCheck.Of<ContentDialog, IconElement?>(
                    nameof(ContentDialog.PrimaryButtonIcon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.PrimaryButtonIcon = value,
                    static owner => owner.PrimaryButtonIcon),
                SettingCheck.Of<ContentDialog, IconElement?>(
                    nameof(ContentDialog.PrimaryButtonIcon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.SetValue(ContentDialog.PrimaryButtonIconProperty, value),
                    static owner => owner.PrimaryButtonIcon),
                SettingCheck.Of<ContentDialog, IconElement?>(
                    nameof(ContentDialog.SecondaryButtonIcon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.SecondaryButtonIcon = value,
                    static owner => owner.SecondaryButtonIcon),
                SettingCheck.Of<ContentDialog, IconElement?>(
                    nameof(ContentDialog.SecondaryButtonIcon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.SetValue(ContentDialog.SecondaryButtonIconProperty, value),
                    static owner => owner.SecondaryButtonIcon),
                SettingCheck.Of<ContentDialog, IconElement?>(
                    nameof(ContentDialog.CloseButtonIcon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.CloseButtonIcon = value,
                    static owner => owner.CloseButtonIcon),
                SettingCheck.Of<ContentDialog, IconElement?>(
                    nameof(ContentDialog.CloseButtonIcon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.SetValue(ContentDialog.CloseButtonIconProperty, value),
                    static owner => owner.CloseButtonIcon),
                SettingCheck.Of<ContentDialog, bool>(
                    nameof(ContentDialog.IsPrimaryButtonEnabled),
                    Gen.Bool,
                    static (owner, value) => owner.IsPrimaryButtonEnabled = value,
                    static owner => owner.IsPrimaryButtonEnabled),
                SettingCheck.Of<ContentDialog, bool>(
                    nameof(ContentDialog.IsPrimaryButtonEnabled),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(ContentDialog.IsPrimaryButtonEnabledProperty, value),
                    static owner => owner.IsPrimaryButtonEnabled)) > 0)).IsTrue();

    /// <summary>Checks the settings from IsSecondaryButtonEnabled on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromIsSecondaryButtonEnabled_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ContentDialog(),
                SettingCheck.Of<ContentDialog, bool>(
                    nameof(ContentDialog.IsSecondaryButtonEnabled),
                    Gen.Bool,
                    static (owner, value) => owner.IsSecondaryButtonEnabled = value,
                    static owner => owner.IsSecondaryButtonEnabled),
                SettingCheck.Of<ContentDialog, bool>(
                    nameof(ContentDialog.IsSecondaryButtonEnabled),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(ContentDialog.IsSecondaryButtonEnabledProperty, value),
                    static owner => owner.IsSecondaryButtonEnabled),
                SettingCheck.Of<ContentDialog, ControlAppearance>(
                    nameof(ContentDialog.PrimaryButtonAppearance),
                    Gen.Enum<ControlAppearance>(),
                    static (owner, value) => owner.PrimaryButtonAppearance = value,
                    static owner => owner.PrimaryButtonAppearance),
                SettingCheck.Of<ContentDialog, ControlAppearance>(
                    nameof(ContentDialog.PrimaryButtonAppearance),
                    Gen.Enum<ControlAppearance>(),
                    static (owner, value) => owner.SetValue(ContentDialog.PrimaryButtonAppearanceProperty, value),
                    static owner => owner.PrimaryButtonAppearance),
                SettingCheck.Of<ContentDialog, ControlAppearance>(
                    nameof(ContentDialog.SecondaryButtonAppearance),
                    Gen.Enum<ControlAppearance>(),
                    static (owner, value) => owner.SecondaryButtonAppearance = value,
                    static owner => owner.SecondaryButtonAppearance),
                SettingCheck.Of<ContentDialog, ControlAppearance>(
                    nameof(ContentDialog.SecondaryButtonAppearance),
                    Gen.Enum<ControlAppearance>(),
                    static (owner, value) => owner.SetValue(ContentDialog.SecondaryButtonAppearanceProperty, value),
                    static owner => owner.SecondaryButtonAppearance),
                SettingCheck.Of<ContentDialog, ControlAppearance>(
                    nameof(ContentDialog.CloseButtonAppearance),
                    Gen.Enum<ControlAppearance>(),
                    static (owner, value) => owner.CloseButtonAppearance = value,
                    static owner => owner.CloseButtonAppearance),
                SettingCheck.Of<ContentDialog, ControlAppearance>(
                    nameof(ContentDialog.CloseButtonAppearance),
                    Gen.Enum<ControlAppearance>(),
                    static (owner, value) => owner.SetValue(ContentDialog.CloseButtonAppearanceProperty, value),
                    static owner => owner.CloseButtonAppearance)) > 0)).IsTrue();

    /// <summary>Checks the settings from DefaultButton on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromDefaultButton_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ContentDialog(),
                SettingCheck.Of<ContentDialog, ContentDialogButton>(
                    nameof(ContentDialog.DefaultButton),
                    Gen.Enum<ContentDialogButton>(),
                    static (owner, value) => owner.DefaultButton = value,
                    static owner => owner.DefaultButton),
                SettingCheck.Of<ContentDialog, ContentDialogButton>(
                    nameof(ContentDialog.DefaultButton),
                    Gen.Enum<ContentDialogButton>(),
                    static (owner, value) => owner.SetValue(ContentDialog.DefaultButtonProperty, value),
                    static owner => owner.DefaultButton),
                SettingCheck.Of<ContentDialog, bool>(
                    nameof(ContentDialog.IsFooterVisible),
                    Gen.Bool,
                    static (owner, value) => owner.IsFooterVisible = value,
                    static owner => owner.IsFooterVisible),
                SettingCheck.Of<ContentDialog, bool>(
                    nameof(ContentDialog.IsFooterVisible),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(ContentDialog.IsFooterVisibleProperty, value),
                    static owner => owner.IsFooterVisible)) > 0)).IsTrue();
}
