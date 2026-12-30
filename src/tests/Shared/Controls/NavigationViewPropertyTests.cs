// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Animations;
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using AutoSuggestBox = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestBox;
using BreadcrumbBar = CrissCross.Reactive.WinUI.UI.Controls.BreadcrumbBar;
using Button = CrissCross.Reactive.WinUI.UI.Controls.Button;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using NavigationView = CrissCross.Reactive.WinUI.UI.Controls.NavigationView;
using NavigationViewBackButtonVisible = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewBackButtonVisible;
using NavigationViewPaneDisplayMode = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewPaneDisplayMode;
using TitleBar = CrissCross.Reactive.WinUI.UI.Controls.TitleBar;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Animations;
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using AutoSuggestBox = CrissCross.WinUI.UI.Controls.AutoSuggestBox;
using BreadcrumbBar = CrissCross.WinUI.UI.Controls.BreadcrumbBar;
using Button = CrissCross.WinUI.UI.Controls.Button;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using NavigationView = CrissCross.WinUI.UI.Controls.NavigationView;
using NavigationViewBackButtonVisible = CrissCross.WinUI.UI.Controls.NavigationViewBackButtonVisible;
using NavigationViewPaneDisplayMode = CrissCross.WinUI.UI.Controls.NavigationViewPaneDisplayMode;
using TitleBar = CrissCross.WinUI.UI.Controls.TitleBar;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Controls;
using CrissCross.Reactive.WPF.UI.Animations;
using CrissCross.Reactive.WPF.UI.Controls;
using Grid = System.Windows.Controls.Grid;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Controls;
using CrissCross.WPF.UI.Animations;
using CrissCross.WPF.UI.Controls;
using Grid = System.Windows.Controls.Grid;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>NavigationView</c>.</summary>
public sealed partial class NavigationViewPropertyTests
{
    /// <summary>Verifies EnableDebugMessages keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EnableDebugMessages_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationView(),
            NavigationView.EnableDebugMessagesProperty,
            UiValues.Flag,
            static (owner, value) => owner.EnableDebugMessages = value,
            static owner => owner.EnableDebugMessages)).IsTrue();

    /// <summary>Verifies Header keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Header_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationView(),
            NavigationView.HeaderProperty,
            UiValues.Content,
            static (owner, value) => owner.Header = value,
            static owner => owner.Header!)).IsTrue();

    /// <summary>Verifies HeaderVisibility keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HeaderVisibility_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationView(),
            NavigationView.HeaderVisibilityProperty,
            Gen.Enum<Visibility>(),
            static (owner, value) => owner.HeaderVisibility = value,
            static owner => owner.HeaderVisibility)).IsTrue();

    /// <summary>Verifies AlwaysShowHeader keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AlwaysShowHeader_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationView(),
            NavigationView.AlwaysShowHeaderProperty,
            UiValues.Flag,
            static (owner, value) => owner.AlwaysShowHeader = value,
            static owner => owner.AlwaysShowHeader)).IsTrue();

    /// <summary>Verifies MenuItems reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MenuItems_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new NavigationView(),
            NavigationView.MenuItemsProperty,
            static owner => owner.MenuItems)).IsTrue();

    /// <summary>Verifies MenuItemsSource keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MenuItemsSource_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationView(),
            NavigationView.MenuItemsSourceProperty,
            UiValues.Content,
            static (owner, value) => owner.MenuItemsSource = value,
            static owner => owner.MenuItemsSource!)).IsTrue();

    /// <summary>Verifies FooterMenuItems reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FooterMenuItems_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new NavigationView(),
            NavigationView.FooterMenuItemsProperty,
            static owner => owner.FooterMenuItems)).IsTrue();

    /// <summary>Verifies FooterMenuItemsSource keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FooterMenuItemsSource_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationView(),
            NavigationView.FooterMenuItemsSourceProperty,
            UiValues.Content,
            static (owner, value) => owner.FooterMenuItemsSource = value,
            static owner => owner.FooterMenuItemsSource!)).IsTrue();

    /// <summary>Verifies ContentOverlay keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ContentOverlay_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationView(),
            NavigationView.ContentOverlayProperty,
            UiValues.Content,
            static (owner, value) => owner.ContentOverlay = value,
            static owner => owner.ContentOverlay!)).IsTrue();

    /// <summary>Verifies IsBackEnabled reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsBackEnabled_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new NavigationView(),
            NavigationView.IsBackEnabledProperty,
            static owner => owner.IsBackEnabled)).IsTrue();

    /// <summary>Verifies IsBackButtonVisible keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsBackButtonVisible_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationView(),
            NavigationView.IsBackButtonVisibleProperty,
            Gen.Enum<NavigationViewBackButtonVisible>(),
            static (owner, value) => owner.IsBackButtonVisible = value,
            static owner => owner.IsBackButtonVisible)).IsTrue();

    /// <summary>Verifies IsPaneToggleVisible keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsPaneToggleVisible_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationView(),
            NavigationView.IsPaneToggleVisibleProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsPaneToggleVisible = value,
            static owner => owner.IsPaneToggleVisible)).IsTrue();

    /// <summary>Verifies IsPaneOpen keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsPaneOpen_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationView(),
            NavigationView.IsPaneOpenProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsPaneOpen = value,
            static owner => owner.IsPaneOpen)).IsTrue();

    /// <summary>Verifies IsPaneVisible keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsPaneVisible_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationView(),
            NavigationView.IsPaneVisibleProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsPaneVisible = value,
            static owner => owner.IsPaneVisible)).IsTrue();

    /// <summary>Verifies OpenPaneLength keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OpenPaneLength_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationView(),
            NavigationView.OpenPaneLengthProperty,
            UiValues.Number,
            static (owner, value) => owner.OpenPaneLength = value,
            static owner => owner.OpenPaneLength)).IsTrue();

    /// <summary>Verifies CompactPaneLength keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CompactPaneLength_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationView(),
            NavigationView.CompactPaneLengthProperty,
            UiValues.Number,
            static (owner, value) => owner.CompactPaneLength = value,
            static owner => owner.CompactPaneLength)).IsTrue();

    /// <summary>Verifies PaneHeader keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PaneHeader_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationView(),
            NavigationView.PaneHeaderProperty,
            UiValues.Content,
            static (owner, value) => owner.PaneHeader = value,
            static owner => owner.PaneHeader!)).IsTrue();

    /// <summary>Verifies PaneTitle keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PaneTitle_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationView(),
            NavigationView.PaneTitleProperty,
            UiValues.Text,
            static (owner, value) => owner.PaneTitle = value,
            static owner => owner.PaneTitle!)).IsTrue();

    /// <summary>Verifies PaneFooter keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PaneFooter_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationView(),
            NavigationView.PaneFooterProperty,
            UiValues.Content,
            static (owner, value) => owner.PaneFooter = value,
            static owner => owner.PaneFooter!)).IsTrue();

    /// <summary>Verifies PaneDisplayMode keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PaneDisplayMode_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationView(),
            NavigationView.PaneDisplayModeProperty,
            Gen.Enum<NavigationViewPaneDisplayMode>(),
            static (owner, value) => owner.PaneDisplayMode = value,
            static owner => owner.PaneDisplayMode)).IsTrue();

    /// <summary>Verifies AutoSuggestBox reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AutoSuggestBox_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new NavigationView(),
            NavigationView.AutoSuggestBoxProperty,
            static owner => owner.AutoSuggestBox)).IsTrue();

    /// <summary>Verifies TitleBar reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TitleBar_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new NavigationView(),
            NavigationView.TitleBarProperty,
            static owner => owner.TitleBar)).IsTrue();

    /// <summary>Verifies BreadcrumbBar reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BreadcrumbBar_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new NavigationView(),
            NavigationView.BreadcrumbBarProperty,
            static owner => owner.BreadcrumbBar)).IsTrue();

    /// <summary>Verifies ItemTemplate reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ItemTemplate_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new NavigationView(),
            NavigationView.ItemTemplateProperty,
            static owner => owner.ItemTemplate)).IsTrue();

    /// <summary>Verifies TransitionDuration keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TransitionDuration_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationView(),
            NavigationView.TransitionDurationProperty,
            UiValues.Count,
            static (owner, value) => owner.TransitionDuration = value,
            static owner => owner.TransitionDuration)).IsTrue();

    /// <summary>Verifies Transition keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Transition_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationView(),
            NavigationView.TransitionProperty,
            Gen.Enum<Transition>(),
            static (owner, value) => owner.Transition = value,
            static owner => owner.Transition)).IsTrue();

    /// <summary>Verifies FrameMargin keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FrameMargin_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationView(),
            NavigationView.FrameMarginProperty,
            UiValues.Margin,
            static (owner, value) => owner.FrameMargin = value,
            static owner => owner.FrameMargin)).IsTrue();
}
