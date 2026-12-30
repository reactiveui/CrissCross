// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>The values that change while the instance is in use.</summary>
/// <param name="SelectedItem">The selected menu item.</param>
/// <param name="ServiceProvider">The first service consulted to resolve a destination page.</param>
/// <param name="PageService">The page loader used when there is no service provider.</param>
/// <param name="ViewModelNavigationSubscriptions">Tracks whether the view model selection handler has been installed.</param>
/// <param name="NavigationViewContentPresenter">Control responsible for rendering the content.</param>
/// <param name="MenuItemsItemsControl">Menu item control located in the pane.</param>
/// <param name="FooterMenuItemsItemsControl">Footer menu item control located in the pane.</param>
/// <param name="BackButton">Control located at the top of the pane with left arrow icon.</param>
/// <param name="ToggleButton">Control located at the top of the pane with hamburger icon.</param>
/// <param name="AutoSuggestBoxSymbolButton">Control that is visitable if PaneDisplayMode="Left" and in compact state.</param>
/// <param name="CurrentIndexInJournal">The zero-based position of the current journal entry, or -1 if the journal is empty.</param>
internal readonly record struct NavigationViewState(
    INavigationViewItem? SelectedItem,
    IServiceProvider? ServiceProvider,
    IPageService? PageService,
    CompositeDisposable? ViewModelNavigationSubscriptions,
    NavigationViewContentPresenter NavigationViewContentPresenter,
    ItemsControl MenuItemsItemsControl,
    ItemsControl FooterMenuItemsItemsControl,
    System.Windows.Controls.Button? BackButton,
    System.Windows.Controls.Button? ToggleButton,
    System.Windows.Controls.Button? AutoSuggestBoxSymbolButton,
    int CurrentIndexInJournal);
