// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Animations;
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using AutoSuggestBox = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestBox;
using BreadcrumbBar = CrissCross.Reactive.WinUI.UI.Controls.BreadcrumbBar;
using INavigationView = CrissCross.Reactive.WinUI.UI.Controls.INavigationView;
using INavigationViewItem = CrissCross.Reactive.WinUI.UI.Controls.INavigationViewItem;
using InfoBadge = CrissCross.Reactive.WinUI.UI.Controls.InfoBadge;
using NavigationView = CrissCross.Reactive.WinUI.UI.Controls.NavigationView;
using NavigationViewBackButtonVisible = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewBackButtonVisible;
using NavigationViewItem = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewItem;
using NavigationViewPaneDisplayMode = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewPaneDisplayMode;
using TitleBar = CrissCross.Reactive.WinUI.UI.Controls.TitleBar;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Animations;
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using AutoSuggestBox = CrissCross.WinUI.UI.Controls.AutoSuggestBox;
using BreadcrumbBar = CrissCross.WinUI.UI.Controls.BreadcrumbBar;
using INavigationView = CrissCross.WinUI.UI.Controls.INavigationView;
using INavigationViewItem = CrissCross.WinUI.UI.Controls.INavigationViewItem;
using InfoBadge = CrissCross.WinUI.UI.Controls.InfoBadge;
using NavigationView = CrissCross.WinUI.UI.Controls.NavigationView;
using NavigationViewBackButtonVisible = CrissCross.WinUI.UI.Controls.NavigationViewBackButtonVisible;
using NavigationViewItem = CrissCross.WinUI.UI.Controls.NavigationViewItem;
using NavigationViewPaneDisplayMode = CrissCross.WinUI.UI.Controls.NavigationViewPaneDisplayMode;
using TitleBar = CrissCross.WinUI.UI.Controls.TitleBar;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Controls;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Animations;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Controls;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Animations;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the settings of <c>INavigationView</c> and <c>INavigationViewItem</c> keep their values.</summary>
public sealed partial class INavigationViewPropertyTests
{
    /// <summary>The space a title bar takes above the content, which giving the view one puts in the margin.</summary>
    private const double TitleHeight = 50D;

    /// <summary>The runs of activation tried.</summary>
    private const int Runs = 20;

    /// <summary>The longest run of activation tried.</summary>
    private const int LongestRun = 6;

    /// <summary>Text or nothing, for settings that hold any object.</summary>
    private static readonly Gen<object?> Contents = Gen.String.Select(static text => (object?)text);

    /// <summary>A page type or nothing.</summary>
    private static readonly Gen<Type?> Types =
        Gen.OneOf(Gen.Const((Type?)typeof(int)), Gen.Const((Type?)typeof(string)), Gen.Const((Type?)null));

    /// <summary>Verifies each setting of a view keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That(SettingCheck.Holds(
            static () => (INavigationView)new NavigationView(),
            [.. ContentSettings(), .. PaneSettings(), .. PartSettings()]) > 0).IsTrue();

    /// <summary>Verifies each setting of an item keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ItemSettings_KeepTheirValues() =>
        await Assert.That(SettingCheck.Holds(
            static () => NamedItem(),
            ItemSettings()) > 0).IsTrue();

    /// <summary>Verifies an item reports whether the view made it active.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Item_ReportsWhetherItIsActive()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Bool.Array[1, LongestRun].Sample(
                static steps =>
                {
                    using var view = new NavigationView();
                    using var item = new NavigationViewItem();
                    foreach (var activate in steps)
                    {
                        if (activate)
                        {
                            item.Activate(view);
                        }
                        else
                        {
                            item.Deactivate(view);
                        }

                        if (item.IsActive != activate)
                        {
                            throw new InvalidOperationException($"Expected active to be {activate}.");
                        }
                    }
                },
                iter: Runs,
                threads: 1);
            return true;
        }
    }

    /// <summary>Gets the settings of a view that hold its content.</summary>
    /// <returns>The settings.</returns>
    private static Gen<SettingCheck.Setting<INavigationView>>[] ContentSettings() =>
    [
        SettingCheck.Of(
            nameof(INavigationView.Header),
            Contents,
            static (INavigationView view, object? value) => view.Header = value,
            static view => view.Header),
        SettingCheck.Of(
            nameof(INavigationView.HeaderVisibility),
            Gen.Enum<Visibility>(),
            static (INavigationView view, Visibility value) => view.HeaderVisibility = value,
            static view => view.HeaderVisibility),
        SettingCheck.Of(
            nameof(INavigationView.AlwaysShowHeader),
            Gen.Bool,
            static (INavigationView view, bool value) => view.AlwaysShowHeader = value,
            static view => view.AlwaysShowHeader),
        SettingCheck.Of(
            nameof(INavigationView.MenuItemsSource),
            Contents,
            static (INavigationView view, object? value) => view.MenuItemsSource = value,
            static view => view.MenuItemsSource),
        SettingCheck.Of(
            nameof(INavigationView.FooterMenuItemsSource),
            Contents,
            static (INavigationView view, object? value) => view.FooterMenuItemsSource = value,
            static view => view.FooterMenuItemsSource),
        SettingCheck.Of(
            nameof(INavigationView.ContentOverlay),
            Contents,
            static (INavigationView view, object? value) => view.ContentOverlay = value,
            static view => view.ContentOverlay),
        ValidValues.Length.Select(static side => new Thickness(side)).Select(static margin => new SettingCheck.Setting<INavigationView>(
            nameof(INavigationView.FrameMargin),
            $"{margin}",
            view =>
            {
                view.FrameMargin = margin;
                return view;
            },
            view => view.FrameMargin == margin || (view.TitleBar is not null && view.FrameMargin == new Thickness(0, TitleHeight, 0, 0)))),
        SettingCheck.Of(
            nameof(INavigationView.ItemTemplate),
            Gen.Const(static () => (ControlTemplate?)new ControlTemplate()),
            static (INavigationView view, ControlTemplate? value) => view.ItemTemplate = value,
            static view => view.ItemTemplate),
        SettingCheck.Of(
            nameof(INavigationView.TransitionDuration),
            ValidValues.Count,
            static (INavigationView view, int value) => view.TransitionDuration = value,
            static view => view.TransitionDuration),
        SettingCheck.Of(
            nameof(INavigationView.Transition),
            Gen.Enum<Transition>(),
            static (INavigationView view, Transition value) => view.Transition = value,
            static view => view.Transition),
    ];

    /// <summary>Gets the settings of the pane of a view.</summary>
    /// <returns>The settings.</returns>
    private static Gen<SettingCheck.Setting<INavigationView>>[] PaneSettings() =>
    [
        Gen.Enum<NavigationViewBackButtonVisible>().Select(static visible => new SettingCheck.Setting<INavigationView>(
            nameof(INavigationView.IsBackButtonVisible),
            $"{visible}",
            view =>
            {
                view.IsBackButtonVisible = visible;
                return view;
            },
            view => view.IsBackButtonVisible == visible
                || (view.PaneDisplayMode == NavigationViewPaneDisplayMode.LeftFluent && view.IsBackButtonVisible == NavigationViewBackButtonVisible.Collapsed))),
        Gen.Bool.Select(static visible => new SettingCheck.Setting<INavigationView>(
            nameof(INavigationView.IsPaneToggleVisible),
            $"{visible}",
            view =>
            {
                view.IsPaneToggleVisible = visible;
                return view;
            },
            view => view.IsPaneToggleVisible == visible
                || (view.PaneDisplayMode == NavigationViewPaneDisplayMode.LeftFluent && !view.IsPaneToggleVisible))),
        SettingCheck.Of(
            nameof(INavigationView.IsPaneOpen),
            Gen.Bool,
            static (INavigationView view, bool value) => view.IsPaneOpen = value,
            static view => view.IsPaneOpen),
        SettingCheck.Of(
            nameof(INavigationView.IsPaneVisible),
            Gen.Bool,
            static (INavigationView view, bool value) => view.IsPaneVisible = value,
            static view => view.IsPaneVisible),
        SettingCheck.Of(
            nameof(INavigationView.OpenPaneLength),
            ValidValues.Length,
            static (INavigationView view, double value) => view.OpenPaneLength = value,
            static view => view.OpenPaneLength),
        SettingCheck.Of(
            nameof(INavigationView.CompactPaneLength),
            ValidValues.Length,
            static (INavigationView view, double value) => view.CompactPaneLength = value,
            static view => view.CompactPaneLength),
        SettingCheck.Of(
            nameof(INavigationView.PaneDisplayMode),
            Gen.Enum<NavigationViewPaneDisplayMode>(),
            static (INavigationView view, NavigationViewPaneDisplayMode value) => view.PaneDisplayMode = value,
            static view => view.PaneDisplayMode),
    ];

    /// <summary>Gets the settings that give a view its parts.</summary>
    /// <returns>The settings.</returns>
    private static Gen<SettingCheck.Setting<INavigationView>>[] PartSettings() =>
    [
        SettingCheck.Of(
            nameof(INavigationView.PaneHeader),
            Contents,
            static (INavigationView view, object? value) => view.PaneHeader = value,
            static view => view.PaneHeader),
        SettingCheck.Of(
            nameof(INavigationView.PaneTitle),
            Gen.String.Select(static text => (string?)text),
            static (INavigationView view, string? value) => view.PaneTitle = value,
            static view => view.PaneTitle),
        SettingCheck.Of(
            nameof(INavigationView.PaneFooter),
            Contents,
            static (INavigationView view, object? value) => view.PaneFooter = value,
            static view => view.PaneFooter),
        SettingCheck.Of(
            nameof(INavigationView.TitleBar),
            Gen.Const(static () => (TitleBar?)new TitleBar()),
            static (INavigationView view, TitleBar? value) => view.TitleBar = value,
            static view => view.TitleBar),
        SettingCheck.Of(
            nameof(INavigationView.AutoSuggestBox),
            Gen.Const(static () => (AutoSuggestBox?)new AutoSuggestBox()),
            static (INavigationView view, AutoSuggestBox? value) => view.AutoSuggestBox = value,
            static view => view.AutoSuggestBox),
        SettingCheck.Of(
            nameof(INavigationView.BreadcrumbBar),
            Gen.Const(static () => (BreadcrumbBar?)new BreadcrumbBar()),
            static (INavigationView view, BreadcrumbBar? value) => view.BreadcrumbBar = value,
            static view => view.BreadcrumbBar),
    ];

    /// <summary>Creates an item whose first content has already named its blank tag.</summary>
    /// <returns>The item.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static NavigationViewItem NamedItem() => new() { Content = "item" };

    /// <summary>Gets the settings of an item.</summary>
    /// <returns>The settings.</returns>
    private static Gen<SettingCheck.Setting<INavigationViewItem>>[] ItemSettings() =>
    [
        SettingCheck.Of(
            nameof(INavigationViewItem.Content),
            Gen.String.Select(static text => (object)text),
            static (INavigationViewItem item, object value) => item.Content = value,
            static item => item.Content),
        SettingCheck.Of(
            nameof(INavigationViewItem.MenuItemsSource),
            Contents,
            static (INavigationViewItem item, object? value) => item.MenuItemsSource = value,
            static item => item.MenuItemsSource),
        SettingCheck.Of(
            nameof(INavigationViewItem.TargetPageTag),
            Gen.String,
            static (INavigationViewItem item, string value) => item.TargetPageTag = value,
            static item => item.TargetPageTag),
        SettingCheck.Of(
            nameof(INavigationViewItem.TargetPageType),
            Types,
            static (INavigationViewItem item, Type? value) => item.TargetPageType = value,
            static item => item.TargetPageType),
        SettingCheck.Of(
            nameof(INavigationViewItem.TargetViewModelType),
            Types,
            static (INavigationViewItem item, Type? value) => item.TargetViewModelType = value,
            static item => item.TargetViewModelType),
        SettingCheck.Of(
            nameof(INavigationViewItem.TargetHostName),
            Gen.String.Select(static text => (string?)text),
            static (INavigationViewItem item, string? value) => item.TargetHostName = value,
            static item => item.TargetHostName),
        SettingCheck.Of(
            nameof(INavigationViewItem.InfoBadge),
            Gen.Const(static () => (InfoBadge?)new InfoBadge()),
            static (INavigationViewItem item, InfoBadge? value) => item.InfoBadge = value,
            static item => item.InfoBadge),
        SettingCheck.Of(
            nameof(INavigationViewItem.NavigationCacheMode),
            Gen.Enum<NavigationCacheMode>(),
            static (INavigationViewItem item, NavigationCacheMode value) => item.NavigationCacheMode = value,
            static item => item.NavigationCacheMode),
        SettingCheck.Of(
            nameof(INavigationViewItem.Template),
            Gen.Const(static () => (ControlTemplate?)new ControlTemplate()),
            static (INavigationViewItem item, ControlTemplate? value) => item.Template = value,
            static item => item.Template),
    ];
}
