// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Windows.Input;
using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;
using Windows.UI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI;
using ModernWindowChrome = CrissCross.Reactive.WinUI.UI.ModernWindowChrome;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using ModernWindowChrome = CrissCross.WinUI.UI.ModernWindowChrome;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="ModernWindowChrome"/>.</summary>
public sealed partial class ModernWindowChromePropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ModernWindowChrome(),
                SettingCheck.Of<ModernWindowChrome, ICommand?>(
                    nameof(ModernWindowChrome.BrowseBack),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.BrowseBack = value,
                    static owner => owner.BrowseBack),
                SettingCheck.Of<ModernWindowChrome, ICommand?>(
                    nameof(ModernWindowChrome.BrowseBack),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.SetValue(ModernWindowChrome.BrowseBackProperty, value),
                    static owner => owner.BrowseBack),
                SettingCheck.Of<ModernWindowChrome, bool>(
                    nameof(ModernWindowChrome.AppBarEnabled),
                    Gen.Bool,
                    static (owner, value) => owner.AppBarEnabled = value,
                    static owner => owner.AppBarEnabled),
                SettingCheck.Of<ModernWindowChrome, bool>(
                    nameof(ModernWindowChrome.AppBarEnabled),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(ModernWindowChrome.AppBarEnabledProperty, value),
                    static owner => owner.AppBarEnabled),
                SettingCheck.Of<ModernWindowChrome, ObservableCollection<FrameworkElement>>(
                    nameof(ModernWindowChrome.AppBarLeft),
                    Gen.Const(static () => new ObservableCollection<FrameworkElement>()),
                    static (owner, value) => owner.AppBarLeft = value,
                    static owner => owner.AppBarLeft),
                SettingCheck.Of<ModernWindowChrome, ObservableCollection<FrameworkElement>>(
                    nameof(ModernWindowChrome.AppBarLeft),
                    Gen.Const(static () => new ObservableCollection<FrameworkElement>()),
                    static (owner, value) => owner.SetValue(ModernWindowChrome.AppBarLeftProperty, value),
                    static owner => owner.AppBarLeft),
                SettingCheck.Of<ModernWindowChrome, ObservableCollection<FrameworkElement>>(
                    nameof(ModernWindowChrome.AppBarRight),
                    Gen.Const(static () => new ObservableCollection<FrameworkElement>()),
                    static (owner, value) => owner.AppBarRight = value,
                    static owner => owner.AppBarRight),
                SettingCheck.Of<ModernWindowChrome, ObservableCollection<FrameworkElement>>(
                    nameof(ModernWindowChrome.AppBarRight),
                    Gen.Const(static () => new ObservableCollection<FrameworkElement>()),
                    static (owner, value) => owner.SetValue(ModernWindowChrome.AppBarRightProperty, value),
                    static owner => owner.AppBarRight)) > 0)).IsTrue();

    /// <summary>Checks the settings from BackgroundContent on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromBackgroundContent_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ModernWindowChrome(),
                SettingCheck.Of<ModernWindowChrome, object?>(
                    nameof(ModernWindowChrome.BackgroundContent),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.BackgroundContent = value,
                    static owner => owner.BackgroundContent),
                SettingCheck.Of<ModernWindowChrome, object?>(
                    nameof(ModernWindowChrome.BackgroundContent),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.SetValue(ModernWindowChrome.BackgroundContentProperty, value),
                    static owner => owner.BackgroundContent),
                SettingCheck.Of<ModernWindowChrome, ObservableCollection<FrameworkElement>>(
                    nameof(ModernWindowChrome.ForegroundContent),
                    Gen.Const(static () => new ObservableCollection<FrameworkElement>()),
                    static (owner, value) => owner.ForegroundContent = value,
                    static owner => owner.ForegroundContent),
                SettingCheck.Of<ModernWindowChrome, ObservableCollection<FrameworkElement>>(
                    nameof(ModernWindowChrome.ForegroundContent),
                    Gen.Const(static () => new ObservableCollection<FrameworkElement>()),
                    static (owner, value) => owner.SetValue(ModernWindowChrome.ForegroundContentProperty, value),
                    static owner => owner.ForegroundContent),
                SettingCheck.Of<ModernWindowChrome, bool>(
                    nameof(ModernWindowChrome.IsTitleVisible),
                    Gen.Bool,
                    static (owner, value) => owner.IsTitleVisible = value,
                    static owner => owner.IsTitleVisible),
                SettingCheck.Of<ModernWindowChrome, bool>(
                    nameof(ModernWindowChrome.IsTitleVisible),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(ModernWindowChrome.IsTitleVisibleProperty, value),
                    static owner => owner.IsTitleVisible),
                SettingCheck.Of<ModernWindowChrome, ImageSource?>(
                    nameof(ModernWindowChrome.Logo),
                    Gen.Const(static () => (ImageSource)new BitmapImage()).Null(),
                    static (owner, value) => owner.Logo = value,
                    static owner => owner.Logo),
                SettingCheck.Of<ModernWindowChrome, ImageSource?>(
                    nameof(ModernWindowChrome.Logo),
                    Gen.Const(static () => (ImageSource)new BitmapImage()).Null(),
                    static (owner, value) => owner.SetValue(ModernWindowChrome.LogoProperty, value),
                    static owner => owner.Logo)) > 0)).IsTrue();

    /// <summary>Checks the settings from LogoData on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromLogoData_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ModernWindowChrome(),
                SettingCheck.Of<ModernWindowChrome, Geometry?>(
                    nameof(ModernWindowChrome.LogoData),
                    Gen.Const(static () => (Geometry)new RectangleGeometry()).Null(),
                    static (owner, value) => owner.LogoData = value,
                    static owner => owner.LogoData),
                SettingCheck.Of<ModernWindowChrome, Geometry?>(
                    nameof(ModernWindowChrome.LogoData),
                    Gen.Const(static () => (Geometry)new RectangleGeometry()).Null(),
                    static (owner, value) => owner.SetValue(ModernWindowChrome.LogoDataProperty, value),
                    static owner => owner.LogoData),
                SettingCheck.Of<ModernWindowChrome, Visibility>(
                    nameof(ModernWindowChrome.MainMenuVisible),
                    Gen.Enum<Visibility>(),
                    static (owner, value) => owner.MainMenuVisible = value,
                    static owner => owner.MainMenuVisible),
                SettingCheck.Of<ModernWindowChrome, Visibility>(
                    nameof(ModernWindowChrome.MainMenuVisible),
                    Gen.Enum<Visibility>(),
                    static (owner, value) => owner.SetValue(ModernWindowChrome.MainMenuVisibleProperty, value),
                    static owner => owner.MainMenuVisible),
                SettingCheck.Of<ModernWindowChrome, string>(
                    nameof(ModernWindowChrome.MainTitle),
                    Gen.String,
                    static (owner, value) => owner.MainTitle = value,
                    static owner => owner.MainTitle),
                SettingCheck.Of<ModernWindowChrome, string>(
                    nameof(ModernWindowChrome.MainTitle),
                    Gen.String,
                    static (owner, value) => owner.SetValue(ModernWindowChrome.MainTitleProperty, value),
                    static owner => owner.MainTitle),
                SettingCheck.Of<ModernWindowChrome, FontFamily>(
                    nameof(ModernWindowChrome.MainTitleFont),
                    Gen.OneOf("Arial", "Calibri").Select(static font => new FontFamily(font)),
                    static (owner, value) => owner.MainTitleFont = value,
                    static owner => owner.MainTitleFont),
                SettingCheck.Of<ModernWindowChrome, FontFamily>(
                    nameof(ModernWindowChrome.MainTitleFont),
                    Gen.OneOf("Arial", "Calibri").Select(static font => new FontFamily(font)),
                    static (owner, value) => owner.SetValue(ModernWindowChrome.MainTitleFontProperty, value),
                    static owner => owner.MainTitleFont)) > 0)).IsTrue();

    /// <summary>Checks the settings from MainMenu on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromMainMenu_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ModernWindowChrome(),
                SettingCheck.Of<ModernWindowChrome, ObservableCollection<FrameworkElement>>(
                    nameof(ModernWindowChrome.MainMenu),
                    Gen.Const(static () => new ObservableCollection<FrameworkElement>()),
                    static (owner, value) => owner.MainMenu = value,
                    static owner => owner.MainMenu),
                SettingCheck.Of<ModernWindowChrome, ObservableCollection<FrameworkElement>>(
                    nameof(ModernWindowChrome.MainMenu),
                    Gen.Const(static () => new ObservableCollection<FrameworkElement>()),
                    static (owner, value) => owner.SetValue(ModernWindowChrome.MainMenuProperty, value),
                    static owner => owner.MainMenu),
                SettingCheck.Of<ModernWindowChrome, ObservableCollection<FrameworkElement>>(
                    nameof(ModernWindowChrome.NavBar),
                    Gen.Const(static () => new ObservableCollection<FrameworkElement>()),
                    static (owner, value) => owner.NavBar = value,
                    static owner => owner.NavBar),
                SettingCheck.Of<ModernWindowChrome, ObservableCollection<FrameworkElement>>(
                    nameof(ModernWindowChrome.NavBar),
                    Gen.Const(static () => new ObservableCollection<FrameworkElement>()),
                    static (owner, value) => owner.SetValue(ModernWindowChrome.NavBarProperty, value),
                    static owner => owner.NavBar),
                SettingCheck.Of<ModernWindowChrome, Visibility>(
                    nameof(ModernWindowChrome.NavBarBackButtonVisible),
                    Gen.Enum<Visibility>(),
                    static (owner, value) => owner.NavBarBackButtonVisible = value,
                    static owner => owner.NavBarBackButtonVisible),
                SettingCheck.Of<ModernWindowChrome, Visibility>(
                    nameof(ModernWindowChrome.NavBarBackButtonVisible),
                    Gen.Enum<Visibility>(),
                    static (owner, value) => owner.SetValue(ModernWindowChrome.NavBarBackButtonVisibleProperty, value),
                    static owner => owner.NavBarBackButtonVisible),
                SettingCheck.Of<ModernWindowChrome, ObservableCollection<FrameworkElement>>(
                    nameof(ModernWindowChrome.NavBarLeft),
                    Gen.Const(static () => new ObservableCollection<FrameworkElement>()),
                    static (owner, value) => owner.NavBarLeft = value,
                    static owner => owner.NavBarLeft),
                SettingCheck.Of<ModernWindowChrome, ObservableCollection<FrameworkElement>>(
                    nameof(ModernWindowChrome.NavBarLeft),
                    Gen.Const(static () => new ObservableCollection<FrameworkElement>()),
                    static (owner, value) => owner.SetValue(ModernWindowChrome.NavBarLeftProperty, value),
                    static owner => owner.NavBarLeft)) > 0)).IsTrue();

    /// <summary>Checks the settings from NavBarLogoVisible on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromNavBarLogoVisible_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ModernWindowChrome(),
                SettingCheck.Of<ModernWindowChrome, Visibility>(
                    nameof(ModernWindowChrome.NavBarLogoVisible),
                    Gen.Enum<Visibility>(),
                    static (owner, value) => owner.NavBarLogoVisible = value,
                    static owner => owner.NavBarLogoVisible),
                SettingCheck.Of<ModernWindowChrome, Visibility>(
                    nameof(ModernWindowChrome.NavBarLogoVisible),
                    Gen.Enum<Visibility>(),
                    static (owner, value) => owner.SetValue(ModernWindowChrome.NavBarLogoVisibleProperty, value),
                    static owner => owner.NavBarLogoVisible),
                SettingCheck.Of<ModernWindowChrome, Visibility>(
                    nameof(ModernWindowChrome.NavBarVisible),
                    Gen.Enum<Visibility>(),
                    static (owner, value) => owner.NavBarVisible = value,
                    static owner => owner.NavBarVisible),
                SettingCheck.Of<ModernWindowChrome, Visibility>(
                    nameof(ModernWindowChrome.NavBarVisible),
                    Gen.Enum<Visibility>(),
                    static (owner, value) => owner.SetValue(ModernWindowChrome.NavBarVisibleProperty, value),
                    static owner => owner.NavBarVisible),
                SettingCheck.Of<ModernWindowChrome, ObservableCollection<FrameworkElement>>(
                    nameof(ModernWindowChrome.StatusBar),
                    Gen.Const(static () => new ObservableCollection<FrameworkElement>()),
                    static (owner, value) => owner.StatusBar = value,
                    static owner => owner.StatusBar),
                SettingCheck.Of<ModernWindowChrome, ObservableCollection<FrameworkElement>>(
                    nameof(ModernWindowChrome.StatusBar),
                    Gen.Const(static () => new ObservableCollection<FrameworkElement>()),
                    static (owner, value) => owner.SetValue(ModernWindowChrome.StatusBarProperty, value),
                    static owner => owner.StatusBar),
                SettingCheck.Of<ModernWindowChrome, ImageSource?>(
                    nameof(ModernWindowChrome.TitleLogo),
                    Gen.Const(static () => (ImageSource)new BitmapImage()).Null(),
                    static (owner, value) => owner.TitleLogo = value,
                    static owner => owner.TitleLogo),
                SettingCheck.Of<ModernWindowChrome, ImageSource?>(
                    nameof(ModernWindowChrome.TitleLogo),
                    Gen.Const(static () => (ImageSource)new BitmapImage()).Null(),
                    static (owner, value) => owner.SetValue(ModernWindowChrome.TitleLogoProperty, value),
                    static owner => owner.TitleLogo)) > 0)).IsTrue();

    /// <summary>Checks the settings from TitleLogoData on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromTitleLogoData_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ModernWindowChrome(),
                SettingCheck.Of<ModernWindowChrome, Geometry?>(
                    nameof(ModernWindowChrome.TitleLogoData),
                    Gen.Const(static () => (Geometry)new RectangleGeometry()).Null(),
                    static (owner, value) => owner.TitleLogoData = value,
                    static owner => owner.TitleLogoData),
                SettingCheck.Of<ModernWindowChrome, Geometry?>(
                    nameof(ModernWindowChrome.TitleLogoData),
                    Gen.Const(static () => (Geometry)new RectangleGeometry()).Null(),
                    static (owner, value) => owner.SetValue(ModernWindowChrome.TitleLogoDataProperty, value),
                    static owner => owner.TitleLogoData),
                SettingCheck.Of<ModernWindowChrome, Thickness>(
                    nameof(ModernWindowChrome.TitleMargin),
                    ValidValues.Length.Select(static side => new Thickness(side)),
                    static (owner, value) => owner.TitleMargin = value,
                    static owner => owner.TitleMargin),
                SettingCheck.Of<ModernWindowChrome, Thickness>(
                    nameof(ModernWindowChrome.TitleMargin),
                    ValidValues.Length.Select(static side => new Thickness(side)),
                    static (owner, value) => owner.SetValue(ModernWindowChrome.TitleMarginProperty, value),
                    static owner => owner.TitleMargin)) > 0)).IsTrue();
}
