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
using FontIcon = CrissCross.Reactive.WinUI.UI.Controls.FontIcon;
using INavigationViewItem = CrissCross.Reactive.WinUI.UI.Controls.INavigationViewItem;
using InfoBadge = CrissCross.Reactive.WinUI.UI.Controls.InfoBadge;
using NavigationCacheMode = CrissCross.Reactive.WinUI.UI.Controls.NavigationCacheMode;
using NavigationViewItem = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewItem;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using FontIcon = CrissCross.WinUI.UI.Controls.FontIcon;
using INavigationViewItem = CrissCross.WinUI.UI.Controls.INavigationViewItem;
using InfoBadge = CrissCross.WinUI.UI.Controls.InfoBadge;
using NavigationCacheMode = CrissCross.WinUI.UI.Controls.NavigationCacheMode;
using NavigationViewItem = CrissCross.WinUI.UI.Controls.NavigationViewItem;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="NavigationViewItem"/>.</summary>
public sealed partial class NavigationViewItemPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new NavigationViewItem(),
                SettingCheck.Of<NavigationViewItem, object?>(
                    nameof(NavigationViewItem.MenuItemsSource),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.MenuItemsSource = value,
                    static owner => owner.MenuItemsSource),
                SettingCheck.Of<NavigationViewItem, object?>(
                    nameof(NavigationViewItem.MenuItemsSource),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.SetValue(NavigationViewItem.MenuItemsSourceProperty, value),
                    static owner => owner.MenuItemsSource),
                SettingCheck.Of<NavigationViewItem, bool>(
                    nameof(NavigationViewItem.IsActive),
                    Gen.Bool,
                    static (owner, value) => owner.IsActive = value,
                    static owner => owner.IsActive),
                SettingCheck.Of<NavigationViewItem, bool>(
                    nameof(NavigationViewItem.IsActive),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(NavigationViewItem.IsActiveProperty, value),
                    static owner => owner.IsActive),
                SettingCheck.Of<NavigationViewItem, bool>(
                    nameof(NavigationViewItem.IsExpanded),
                    Gen.Bool,
                    static (owner, value) => owner.IsExpanded = value,
                    static owner => owner.IsExpanded),
                SettingCheck.Of<NavigationViewItem, bool>(
                    nameof(NavigationViewItem.IsExpanded),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(NavigationViewItem.IsExpandedProperty, value),
                    static owner => owner.IsExpanded),
                SettingCheck.Of<NavigationViewItem, bool>(
                    nameof(NavigationViewItem.IsPaneOpen),
                    Gen.Bool,
                    static (owner, value) => owner.IsPaneOpen = value,
                    static owner => owner.IsPaneOpen),
                SettingCheck.Of<NavigationViewItem, bool>(
                    nameof(NavigationViewItem.IsPaneOpen),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(NavigationViewItem.IsPaneOpenProperty, value),
                    static owner => owner.IsPaneOpen)) > 0)).IsTrue();

    /// <summary>Checks the settings from Icon on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromIcon_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new NavigationViewItem(),
                SettingCheck.Of<NavigationViewItem, IconElement?>(
                    nameof(NavigationViewItem.Icon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.Icon = value,
                    static owner => owner.Icon),
                SettingCheck.Of<NavigationViewItem, IconElement?>(
                    nameof(NavigationViewItem.Icon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.SetValue(NavigationViewItem.IconProperty, value),
                    static owner => owner.Icon),
                SettingCheck.Of<NavigationViewItem, string>(
                    nameof(NavigationViewItem.TargetPageTag),
                    Gen.String,
                    static (owner, value) => owner.TargetPageTag = value,
                    static owner => owner.TargetPageTag),
                SettingCheck.Of<NavigationViewItem, string>(
                    nameof(NavigationViewItem.TargetPageTag),
                    Gen.String,
                    static (owner, value) => owner.SetValue(NavigationViewItem.TargetPageTagProperty, value),
                    static owner => owner.TargetPageTag),
                SettingCheck.Of<NavigationViewItem, Type?>(
                    nameof(NavigationViewItem.TargetPageType),
                    Gen.OneOf(typeof(int), typeof(string)).Null(),
                    static (owner, value) => owner.TargetPageType = value,
                    static owner => owner.TargetPageType),
                SettingCheck.Of<NavigationViewItem, Type?>(
                    nameof(NavigationViewItem.TargetPageType),
                    Gen.OneOf(typeof(int), typeof(string)).Null(),
                    static (owner, value) => owner.SetValue(NavigationViewItem.TargetPageTypeProperty, value),
                    static owner => owner.TargetPageType),
                SettingCheck.Of<NavigationViewItem, Type?>(
                    nameof(NavigationViewItem.TargetViewModelType),
                    Gen.OneOf(typeof(int), typeof(string)).Null(),
                    static (owner, value) => owner.TargetViewModelType = value,
                    static owner => owner.TargetViewModelType),
                SettingCheck.Of<NavigationViewItem, Type?>(
                    nameof(NavigationViewItem.TargetViewModelType),
                    Gen.OneOf(typeof(int), typeof(string)).Null(),
                    static (owner, value) => owner.SetValue(NavigationViewItem.TargetViewModelTypeProperty, value),
                    static owner => owner.TargetViewModelType)) > 0)).IsTrue();

    /// <summary>Checks the settings from TargetHostName on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromTargetHostName_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new NavigationViewItem(),
                SettingCheck.Of<NavigationViewItem, string?>(
                    nameof(NavigationViewItem.TargetHostName),
                    Gen.String.Null(),
                    static (owner, value) => owner.TargetHostName = value,
                    static owner => owner.TargetHostName),
                SettingCheck.Of<NavigationViewItem, string?>(
                    nameof(NavigationViewItem.TargetHostName),
                    Gen.String.Null(),
                    static (owner, value) => owner.SetValue(NavigationViewItem.TargetHostNameProperty, value),
                    static owner => owner.TargetHostName),
                SettingCheck.Of<NavigationViewItem, INavigationViewItem?>(
                    nameof(NavigationViewItem.NavigationViewItemParent),
                    Gen.Const(static () => (INavigationViewItem)new NavigationViewItem()).Null(),
                    static (owner, value) => owner.NavigationViewItemParent = value,
                    static owner => owner.NavigationViewItemParent),
                SettingCheck.Of<NavigationViewItem, bool>(
                    nameof(NavigationViewItem.IsMenuElement),
                    Gen.Bool,
                    static (owner, value) => owner.IsMenuElement = value,
                    static owner => owner.IsMenuElement),
                SettingCheck.Of<NavigationViewItem, InfoBadge?>(
                    nameof(NavigationViewItem.InfoBadge),
                    Gen.Const(static () => new InfoBadge()).Null(),
                    static (owner, value) => owner.InfoBadge = value,
                    static owner => owner.InfoBadge),
                SettingCheck.Of<NavigationViewItem, InfoBadge?>(
                    nameof(NavigationViewItem.InfoBadge),
                    Gen.Const(static () => new InfoBadge()).Null(),
                    static (owner, value) => owner.SetValue(NavigationViewItem.InfoBadgeProperty, value),
                    static owner => owner.InfoBadge),
                SettingCheck.Of<NavigationViewItem, NavigationCacheMode>(
                    nameof(NavigationViewItem.NavigationCacheMode),
                    Gen.Enum<NavigationCacheMode>(),
                    static (owner, value) => owner.NavigationCacheMode = value,
                    static owner => owner.NavigationCacheMode),
                SettingCheck.Of<NavigationViewItem, NavigationCacheMode>(
                    nameof(NavigationViewItem.NavigationCacheMode),
                    Gen.Enum<NavigationCacheMode>(),
                    static (owner, value) => owner.SetValue(NavigationViewItem.NavigationCacheModeProperty, value),
                    static owner => owner.NavigationCacheMode)) > 0)).IsTrue();
}
