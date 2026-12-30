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
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Animations;
using CrissCross.Reactive.WinUI.UI.Controls;
using AutoSuggestBox = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestBox;
using BreadcrumbBar = CrissCross.Reactive.WinUI.UI.Controls.BreadcrumbBar;
using ControlResourceLimits = CrissCross.Reactive.WinUI.UI.ControlResourceLimits;
using NavigationView = CrissCross.Reactive.WinUI.UI.Controls.NavigationView;
using NavigationViewBackButtonVisible = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewBackButtonVisible;
using NavigationViewPaneDisplayMode = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewPaneDisplayMode;
using TitleBar = CrissCross.Reactive.WinUI.UI.Controls.TitleBar;
using Transition = CrissCross.Reactive.WinUI.UI.Animations.Transition;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Animations;
using CrissCross.WinUI.UI.Controls;
using AutoSuggestBox = CrissCross.WinUI.UI.Controls.AutoSuggestBox;
using BreadcrumbBar = CrissCross.WinUI.UI.Controls.BreadcrumbBar;
using ControlResourceLimits = CrissCross.WinUI.UI.ControlResourceLimits;
using NavigationView = CrissCross.WinUI.UI.Controls.NavigationView;
using NavigationViewBackButtonVisible = CrissCross.WinUI.UI.Controls.NavigationViewBackButtonVisible;
using NavigationViewPaneDisplayMode = CrissCross.WinUI.UI.Controls.NavigationViewPaneDisplayMode;
using TitleBar = CrissCross.WinUI.UI.Controls.TitleBar;
using Transition = CrissCross.WinUI.UI.Animations.Transition;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="NavigationView"/>.</summary>
public sealed partial class NavigationViewPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new NavigationView(),
                SettingCheck.Of<NavigationView, bool>(
                    nameof(NavigationView.EnableDebugMessages),
                    Gen.Bool,
                    static (owner, value) => owner.EnableDebugMessages = value,
                    static owner => owner.EnableDebugMessages),
                SettingCheck.Of<NavigationView, bool>(
                    nameof(NavigationView.EnableDebugMessages),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(NavigationView.EnableDebugMessagesProperty, value),
                    static owner => owner.EnableDebugMessages),
                SettingCheck.Of<NavigationView, object?>(
                    nameof(NavigationView.Header),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.Header = value,
                    static owner => owner.Header),
                SettingCheck.Of<NavigationView, object?>(
                    nameof(NavigationView.Header),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.SetValue(NavigationView.HeaderProperty, value),
                    static owner => owner.Header),
                SettingCheck.Of<NavigationView, Visibility>(
                    nameof(NavigationView.HeaderVisibility),
                    Gen.Enum<Visibility>(),
                    static (owner, value) => owner.HeaderVisibility = value,
                    static owner => owner.HeaderVisibility),
                SettingCheck.Of<NavigationView, Visibility>(
                    nameof(NavigationView.HeaderVisibility),
                    Gen.Enum<Visibility>(),
                    static (owner, value) => owner.SetValue(NavigationView.HeaderVisibilityProperty, value),
                    static owner => owner.HeaderVisibility),
                SettingCheck.Of<NavigationView, bool>(
                    nameof(NavigationView.AlwaysShowHeader),
                    Gen.Bool,
                    static (owner, value) => owner.AlwaysShowHeader = value,
                    static owner => owner.AlwaysShowHeader),
                SettingCheck.Of<NavigationView, bool>(
                    nameof(NavigationView.AlwaysShowHeader),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(NavigationView.AlwaysShowHeaderProperty, value),
                    static owner => owner.AlwaysShowHeader)) > 0)).IsTrue();

    /// <summary>Checks the settings from MenuItemsSource on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromMenuItemsSource_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new NavigationView(),
                SettingCheck.Of<NavigationView, object?>(
                    nameof(NavigationView.MenuItemsSource),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.MenuItemsSource = value,
                    static owner => owner.MenuItemsSource),
                SettingCheck.Of<NavigationView, object?>(
                    nameof(NavigationView.MenuItemsSource),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.SetValue(NavigationView.MenuItemsSourceProperty, value),
                    static owner => owner.MenuItemsSource),
                SettingCheck.Of<NavigationView, object?>(
                    nameof(NavigationView.FooterMenuItemsSource),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.FooterMenuItemsSource = value,
                    static owner => owner.FooterMenuItemsSource),
                SettingCheck.Of<NavigationView, object?>(
                    nameof(NavigationView.FooterMenuItemsSource),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.SetValue(NavigationView.FooterMenuItemsSourceProperty, value),
                    static owner => owner.FooterMenuItemsSource),
                SettingCheck.Of<NavigationView, object?>(
                    nameof(NavigationView.ContentOverlay),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.ContentOverlay = value,
                    static owner => owner.ContentOverlay),
                SettingCheck.Of<NavigationView, object?>(
                    nameof(NavigationView.ContentOverlay),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.SetValue(NavigationView.ContentOverlayProperty, value),
                    static owner => owner.ContentOverlay),
                SettingCheck.Of<NavigationView, NavigationViewBackButtonVisible>(
                    nameof(NavigationView.IsBackButtonVisible),
                    Gen.Enum<NavigationViewBackButtonVisible>(),
                    static (owner, value) => owner.IsBackButtonVisible = value,
                    static owner => owner.IsBackButtonVisible),
                SettingCheck.Of<NavigationView, NavigationViewBackButtonVisible>(
                    nameof(NavigationView.IsBackButtonVisible),
                    Gen.Enum<NavigationViewBackButtonVisible>(),
                    static (owner, value) => owner.SetValue(NavigationView.IsBackButtonVisibleProperty, value),
                    static owner => owner.IsBackButtonVisible)) > 0)).IsTrue();

    /// <summary>Checks the settings from IsPaneToggleVisible on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromIsPaneToggleVisible_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new NavigationView(),
                SettingCheck.Of<NavigationView, bool>(
                    nameof(NavigationView.IsPaneToggleVisible),
                    Gen.Bool,
                    static (owner, value) => owner.IsPaneToggleVisible = value,
                    static owner => owner.IsPaneToggleVisible),
                SettingCheck.Of<NavigationView, bool>(
                    nameof(NavigationView.IsPaneToggleVisible),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(NavigationView.IsPaneToggleVisibleProperty, value),
                    static owner => owner.IsPaneToggleVisible),
                SettingCheck.Of<NavigationView, bool>(
                    nameof(NavigationView.IsPaneOpen),
                    Gen.Bool,
                    static (owner, value) => owner.IsPaneOpen = value,
                    static owner => owner.IsPaneOpen),
                SettingCheck.Of<NavigationView, bool>(
                    nameof(NavigationView.IsPaneOpen),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(NavigationView.IsPaneOpenProperty, value),
                    static owner => owner.IsPaneOpen),
                SettingCheck.Of<NavigationView, bool>(
                    nameof(NavigationView.IsPaneVisible),
                    Gen.Bool,
                    static (owner, value) => owner.IsPaneVisible = value,
                    static owner => owner.IsPaneVisible),
                SettingCheck.Of<NavigationView, bool>(
                    nameof(NavigationView.IsPaneVisible),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(NavigationView.IsPaneVisibleProperty, value),
                    static owner => owner.IsPaneVisible),
                SettingCheck.Of<NavigationView, double>(
                    nameof(NavigationView.OpenPaneLength),
                    ValidValues.Length,
                    static (owner, value) => owner.OpenPaneLength = value,
                    static owner => owner.OpenPaneLength),
                SettingCheck.Of<NavigationView, double>(
                    nameof(NavigationView.OpenPaneLength),
                    ValidValues.Length,
                    static (owner, value) => owner.SetValue(NavigationView.OpenPaneLengthProperty, value),
                    static owner => owner.OpenPaneLength)) > 0)).IsTrue();

    /// <summary>Checks the settings from CompactPaneLength on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromCompactPaneLength_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new NavigationView(),
                SettingCheck.Of<NavigationView, double>(
                    nameof(NavigationView.CompactPaneLength),
                    ValidValues.Length,
                    static (owner, value) => owner.CompactPaneLength = value,
                    static owner => owner.CompactPaneLength),
                SettingCheck.Of<NavigationView, double>(
                    nameof(NavigationView.CompactPaneLength),
                    ValidValues.Length,
                    static (owner, value) => owner.SetValue(NavigationView.CompactPaneLengthProperty, value),
                    static owner => owner.CompactPaneLength),
                SettingCheck.Of<NavigationView, object?>(
                    nameof(NavigationView.PaneHeader),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.PaneHeader = value,
                    static owner => owner.PaneHeader),
                SettingCheck.Of<NavigationView, object?>(
                    nameof(NavigationView.PaneHeader),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.SetValue(NavigationView.PaneHeaderProperty, value),
                    static owner => owner.PaneHeader),
                SettingCheck.Of<NavigationView, ControlResourceLimits?>(
                    nameof(NavigationView.ResourceLimits),
                    Gen.Const(static () => new ControlResourceLimits()).Null(),
                    static (owner, value) => owner.ResourceLimits = value,
                    static owner => owner.ResourceLimits),
                SettingCheck.Of<NavigationView, ControlResourceLimits?>(
                    nameof(NavigationView.ResourceLimits),
                    Gen.Const(static () => new ControlResourceLimits()).Null(),
                    static (owner, value) => owner.SetValue(NavigationView.ResourceLimitsProperty, value),
                    static owner => owner.ResourceLimits),
                SettingCheck.Of<NavigationView, string?>(
                    nameof(NavigationView.PaneTitle),
                    Gen.String.Null(),
                    static (owner, value) => owner.PaneTitle = value,
                    static owner => owner.PaneTitle),
                SettingCheck.Of<NavigationView, string?>(
                    nameof(NavigationView.PaneTitle),
                    Gen.String.Null(),
                    static (owner, value) => owner.SetValue(NavigationView.PaneTitleProperty, value),
                    static owner => owner.PaneTitle)) > 0)).IsTrue();

    /// <summary>Checks the settings from PaneFooter on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromPaneFooter_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new NavigationView(),
                SettingCheck.Of<NavigationView, object?>(
                    nameof(NavigationView.PaneFooter),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.PaneFooter = value,
                    static owner => owner.PaneFooter),
                SettingCheck.Of<NavigationView, object?>(
                    nameof(NavigationView.PaneFooter),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.SetValue(NavigationView.PaneFooterProperty, value),
                    static owner => owner.PaneFooter),
                SettingCheck.Of<NavigationView, NavigationViewPaneDisplayMode>(
                    nameof(NavigationView.PaneDisplayMode),
                    Gen.Enum<NavigationViewPaneDisplayMode>(),
                    static (owner, value) => owner.PaneDisplayMode = value,
                    static owner => owner.PaneDisplayMode),
                SettingCheck.Of<NavigationView, NavigationViewPaneDisplayMode>(
                    nameof(NavigationView.PaneDisplayMode),
                    Gen.Enum<NavigationViewPaneDisplayMode>(),
                    static (owner, value) => owner.SetValue(NavigationView.PaneDisplayModeProperty, value),
                    static owner => owner.PaneDisplayMode),
                SettingCheck.Of<NavigationView, AutoSuggestBox?>(
                    nameof(NavigationView.AutoSuggestBox),
                    Gen.Const(static () => new AutoSuggestBox()).Null(),
                    static (owner, value) => owner.AutoSuggestBox = value,
                    static owner => owner.AutoSuggestBox),
                SettingCheck.Of<NavigationView, AutoSuggestBox?>(
                    nameof(NavigationView.AutoSuggestBox),
                    Gen.Const(static () => new AutoSuggestBox()).Null(),
                    static (owner, value) => owner.SetValue(NavigationView.AutoSuggestBoxProperty, value),
                    static owner => owner.AutoSuggestBox),
                SettingCheck.Of<NavigationView, TitleBar?>(
                    nameof(NavigationView.TitleBar),
                    Gen.Const(static () => new TitleBar()).Null(),
                    static (owner, value) => owner.TitleBar = value,
                    static owner => owner.TitleBar),
                SettingCheck.Of<NavigationView, TitleBar?>(
                    nameof(NavigationView.TitleBar),
                    Gen.Const(static () => new TitleBar()).Null(),
                    static (owner, value) => owner.SetValue(NavigationView.TitleBarProperty, value),
                    static owner => owner.TitleBar)) > 0)).IsTrue();

    /// <summary>Checks the settings from BreadcrumbBar on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromBreadcrumbBar_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new NavigationView(),
                SettingCheck.Of<NavigationView, BreadcrumbBar?>(
                    nameof(NavigationView.BreadcrumbBar),
                    Gen.Const(static () => new BreadcrumbBar()).Null(),
                    static (owner, value) => owner.BreadcrumbBar = value,
                    static owner => owner.BreadcrumbBar),
                SettingCheck.Of<NavigationView, BreadcrumbBar?>(
                    nameof(NavigationView.BreadcrumbBar),
                    Gen.Const(static () => new BreadcrumbBar()).Null(),
                    static (owner, value) => owner.SetValue(NavigationView.BreadcrumbBarProperty, value),
                    static owner => owner.BreadcrumbBar),
                SettingCheck.Of<NavigationView, ControlTemplate?>(
                    nameof(NavigationView.ItemTemplate),
                    Gen.Const(static () => new ControlTemplate()).Null(),
                    static (owner, value) => owner.ItemTemplate = value,
                    static owner => owner.ItemTemplate),
                SettingCheck.Of<NavigationView, ControlTemplate?>(
                    nameof(NavigationView.ItemTemplate),
                    Gen.Const(static () => new ControlTemplate()).Null(),
                    static (owner, value) => owner.SetValue(NavigationView.ItemTemplateProperty, value),
                    static owner => owner.ItemTemplate),
                SettingCheck.Of<NavigationView, int>(
                    nameof(NavigationView.TransitionDuration),
                    ValidValues.Count,
                    static (owner, value) => owner.TransitionDuration = value,
                    static owner => owner.TransitionDuration),
                SettingCheck.Of<NavigationView, int>(
                    nameof(NavigationView.TransitionDuration),
                    ValidValues.Count,
                    static (owner, value) => owner.SetValue(NavigationView.TransitionDurationProperty, value),
                    static owner => owner.TransitionDuration),
                SettingCheck.Of<NavigationView, Transition>(
                    nameof(NavigationView.Transition),
                    Gen.Enum<Transition>(),
                    static (owner, value) => owner.Transition = value,
                    static owner => owner.Transition),
                SettingCheck.Of<NavigationView, Transition>(
                    nameof(NavigationView.Transition),
                    Gen.Enum<Transition>(),
                    static (owner, value) => owner.SetValue(NavigationView.TransitionProperty, value),
                    static owner => owner.Transition)) > 0)).IsTrue();

    /// <summary>Checks the settings from FrameMargin on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromFrameMargin_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new NavigationView(),
                SettingCheck.Of<NavigationView, Thickness>(
                    nameof(NavigationView.FrameMargin),
                    ValidValues.Length.Select(static side => new Thickness(side)),
                    static (owner, value) => owner.FrameMargin = value,
                    static owner => owner.FrameMargin),
                SettingCheck.Of<NavigationView, Thickness>(
                    nameof(NavigationView.FrameMargin),
                    ValidValues.Length.Select(static side => new Thickness(side)),
                    static (owner, value) => owner.SetValue(NavigationView.FrameMarginProperty, value),
                    static owner => owner.FrameMargin)) > 0)).IsTrue();
}
