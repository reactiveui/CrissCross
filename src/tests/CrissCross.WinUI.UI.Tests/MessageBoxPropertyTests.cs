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
using MessageBox = CrissCross.Reactive.WinUI.UI.Controls.MessageBox;
using Window = CrissCross.Reactive.WinUI.UI.Controls.Window;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using ControlAppearance = CrissCross.WinUI.UI.Controls.ControlAppearance;
using FontIcon = CrissCross.WinUI.UI.Controls.FontIcon;
using MessageBox = CrissCross.WinUI.UI.Controls.MessageBox;
using Window = CrissCross.WinUI.UI.Controls.Window;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="MessageBox"/>.</summary>
public sealed partial class MessageBoxPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues()
    {
        // WinUI keeps about 70 handles for each closed window that draws into its title bar, so the inputs share one.
        var box = OpenedWindows.Track(new MessageBox());
        Microsoft.UI.Xaml.Window ownerWindow = OpenedWindows.Track(new Window());
        var holds = SettingCheck.Holds(
            () => box,
            SettingCheck.Of<MessageBox, object?>(
                nameof(MessageBox.Message),
                Gen.String.Select(static text => (object)text).Null(),
                static (owner, value) => owner.Message = value,
                static owner => owner.Message),
            SettingCheck.Of<MessageBox, DataTemplate?>(
                nameof(MessageBox.ContentTemplate),
                Gen.Const(static () => new DataTemplate()).Null(),
                static (owner, value) => owner.ContentTemplate = value,
                static owner => owner.ContentTemplate),
            SettingCheck.Of<MessageBox, Microsoft.UI.Xaml.Window?>(
                nameof(MessageBox.Owner),
                Gen.Const(ownerWindow).Null(),
                static (owner, value) => owner.Owner = value,
                static owner => owner.Owner),
            SettingCheck.Of<MessageBox, double>(
                nameof(MessageBox.MaxWidth),
                ValidValues.Length,
                static (owner, value) => owner.MaxWidth = value,
                static owner => owner.MaxWidth),
            SettingCheck.Of<MessageBox, double>(
                nameof(MessageBox.MaxHeight),
                ValidValues.Length,
                static (owner, value) => owner.MaxHeight = value,
                static owner => owner.MaxHeight),
            SettingCheck.Of<MessageBox, bool>(nameof(MessageBox.ShowTitle), Gen.Bool, static (owner, value) => owner.ShowTitle = value, static owner => owner.ShowTitle),
            SettingCheck.Of<MessageBox, string>(
                nameof(MessageBox.PrimaryButtonText),
                Gen.String,
                static (owner, value) => owner.PrimaryButtonText = value,
                static owner => owner.PrimaryButtonText),
            SettingCheck.Of<MessageBox, string>(
                nameof(MessageBox.SecondaryButtonText),
                Gen.String,
                static (owner, value) => owner.SecondaryButtonText = value,
                static owner => owner.SecondaryButtonText),
            SettingCheck.Of<MessageBox, string>(
                nameof(MessageBox.CloseButtonText),
                Gen.String,
                static (owner, value) => owner.CloseButtonText = value,
                static owner => owner.CloseButtonText)) > 0;
        ownerWindow.Close();
        SubjectWindows.Close(box);
        await Assert.That(holds).IsTrue();
    }

    /// <summary>Checks the settings from PrimaryButtonIcon on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromPrimaryButtonIcon_KeepTheirValues()
    {
        var box = OpenedWindows.Track(new MessageBox());
        var holds = SettingCheck.Holds(
            () => box,
            SettingCheck.Of<MessageBox, IconElement?>(
                nameof(MessageBox.PrimaryButtonIcon),
                Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                static (owner, value) => owner.PrimaryButtonIcon = value,
                static owner => owner.PrimaryButtonIcon),
            SettingCheck.Of<MessageBox, IconElement?>(
                nameof(MessageBox.SecondaryButtonIcon),
                Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                static (owner, value) => owner.SecondaryButtonIcon = value,
                static owner => owner.SecondaryButtonIcon),
            SettingCheck.Of<MessageBox, IconElement?>(
                nameof(MessageBox.CloseButtonIcon),
                Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                static (owner, value) => owner.CloseButtonIcon = value,
                static owner => owner.CloseButtonIcon),
            SettingCheck.Of<MessageBox, ControlAppearance>(
                nameof(MessageBox.PrimaryButtonAppearance),
                Gen.Enum<ControlAppearance>(),
                static (owner, value) => owner.PrimaryButtonAppearance = value,
                static owner => owner.PrimaryButtonAppearance),
            SettingCheck.Of<MessageBox, ControlAppearance>(
                nameof(MessageBox.SecondaryButtonAppearance),
                Gen.Enum<ControlAppearance>(),
                static (owner, value) => owner.SecondaryButtonAppearance = value,
                static owner => owner.SecondaryButtonAppearance),
            SettingCheck.Of<MessageBox, ControlAppearance>(
                nameof(MessageBox.CloseButtonAppearance),
                Gen.Enum<ControlAppearance>(),
                static (owner, value) => owner.CloseButtonAppearance = value,
                static owner => owner.CloseButtonAppearance),
            SettingCheck.Of<MessageBox, bool>(
                nameof(MessageBox.IsSecondaryButtonEnabled),
                Gen.Bool,
                static (owner, value) => owner.IsSecondaryButtonEnabled = value,
                static owner => owner.IsSecondaryButtonEnabled),
            SettingCheck.Of<MessageBox, bool>(
                nameof(MessageBox.IsPrimaryButtonEnabled),
                Gen.Bool,
                static (owner, value) => owner.IsPrimaryButtonEnabled = value,
                static owner => owner.IsPrimaryButtonEnabled)) > 0;
        SubjectWindows.Close(box);
        await Assert.That(holds).IsTrue();
    }
}
