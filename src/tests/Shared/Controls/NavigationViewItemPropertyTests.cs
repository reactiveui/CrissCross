// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using InfoBadge = CrissCross.Reactive.WinUI.UI.Controls.InfoBadge;
using NavigationViewItem = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewItem;
using SymbolIcon = CrissCross.Reactive.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using InfoBadge = CrissCross.WinUI.UI.Controls.InfoBadge;
using NavigationViewItem = CrissCross.WinUI.UI.Controls.NavigationViewItem;
using SymbolIcon = CrissCross.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>NavigationViewItem</c>.</summary>
public sealed partial class NavigationViewItemPropertyTests
{
    /// <summary>Verifies MenuItems reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MenuItems_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new NavigationViewItem(),
            NavigationViewItem.MenuItemsProperty,
            static owner => owner.MenuItems)).IsTrue();

    /// <summary>Verifies MenuItemsSource keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MenuItemsSource_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationViewItem(),
            NavigationViewItem.MenuItemsSourceProperty,
            UiValues.Content,
            static (owner, value) => owner.MenuItemsSource = value,
            static owner => owner.MenuItemsSource!)).IsTrue();

    /// <summary>Verifies HasMenuItems reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HasMenuItems_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new NavigationViewItem(),
            NavigationViewItem.HasMenuItemsProperty,
            static owner => owner.HasMenuItems)).IsTrue();

    /// <summary>Verifies IsActive keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsActive_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationViewItem(),
            NavigationViewItem.IsActiveProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsActive = value,
            static owner => owner.IsActive)).IsTrue();

    /// <summary>Verifies IsExpanded keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsExpanded_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationViewItem(),
            NavigationViewItem.IsExpandedProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsExpanded = value,
            static owner => owner.IsExpanded)).IsTrue();

    /// <summary>Verifies IsPaneOpen keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsPaneOpen_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationViewItem(),
            NavigationViewItem.IsPaneOpenProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsPaneOpen = value,
            static owner => owner.IsPaneOpen)).IsTrue();

    /// <summary>Verifies Icon reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Icon_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new NavigationViewItem(),
            NavigationViewItem.IconProperty,
            static owner => owner.Icon)).IsTrue();

    /// <summary>Verifies TargetPageTag keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TargetPageTag_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationViewItem(),
            NavigationViewItem.TargetPageTagProperty,
            UiValues.Text,
            static (owner, value) => owner.TargetPageTag = value,
            static owner => owner.TargetPageTag)).IsTrue();

    /// <summary>Verifies TargetPageType reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TargetPageType_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new NavigationViewItem(),
            NavigationViewItem.TargetPageTypeProperty,
            static owner => owner.TargetPageType)).IsTrue();

    /// <summary>Verifies TargetViewModelType reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TargetViewModelType_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new NavigationViewItem(),
            NavigationViewItem.TargetViewModelTypeProperty,
            static owner => owner.TargetViewModelType)).IsTrue();

    /// <summary>Verifies TargetHostName keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TargetHostName_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationViewItem(),
            NavigationViewItem.TargetHostNameProperty,
            UiValues.Text,
            static (owner, value) => owner.TargetHostName = value,
            static owner => owner.TargetHostName!)).IsTrue();

    /// <summary>Verifies IsMenuElement keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsMenuElement_KeepsTheValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new NavigationViewItem(),
            UiValues.Flag,
            static (owner, value) => owner.IsMenuElement = value,
            static owner => owner.IsMenuElement)).IsTrue();

    /// <summary>Verifies InfoBadge keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InfoBadge_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationViewItem(),
            NavigationViewItem.InfoBadgeProperty,
            ObjectValues.Badges,
            static (owner, value) => owner.InfoBadge = value,
            static owner => owner.InfoBadge)).IsTrue();

    /// <summary>Verifies NavigationCacheMode keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigationCacheMode_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationViewItem(),
            NavigationViewItem.NavigationCacheModeProperty,
            Gen.Enum<NavigationCacheMode>(),
            static (owner, value) => owner.NavigationCacheMode = value,
            static owner => owner.NavigationCacheMode)).IsTrue();

    /// <summary>The icon of an item is read back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Icon_ReadsBackWhatWasSet()
    {
        using var item = new NavigationViewItem { Icon = new SymbolIcon() };
        await Assert.That(item.Icon is not null).IsTrue();
    }
}
