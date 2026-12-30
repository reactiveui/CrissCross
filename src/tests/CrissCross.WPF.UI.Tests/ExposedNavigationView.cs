// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
using Button = System.Windows.Controls.Button;
using ItemsControl = System.Windows.Controls.ItemsControl;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>A navigation view that lets the tests reach its protected members.</summary>
[DebuggerDisplay("ExposedNavigationView: {PaneDisplayMode}")]
public sealed class ExposedNavigationView : NavigationView
{
    /// <summary>Gets the content presenter taken from the template.</summary>
    internal NavigationViewContentPresenter ExposedPresenter => NavigationViewContentPresenter;

    /// <summary>Gets the menu items host taken from the template.</summary>
    internal ItemsControl ExposedMenuHost => MenuItemsItemsControl;

    /// <summary>Gets the footer items host taken from the template.</summary>
    internal ItemsControl ExposedFooterHost => FooterMenuItemsItemsControl;

    /// <summary>Gets the back button taken from the template.</summary>
    internal Button? ExposedBackButton => BackButton;

    /// <summary>Gets the pane toggle button taken from the template.</summary>
    internal Button? ExposedToggleButton => ToggleButton;

    /// <summary>Gets the search button taken from the template.</summary>
    internal Button? ExposedSearchButton => AutoSuggestBoxSymbolButton;

    /// <summary>Updates the visual state of a view.</summary>
    /// <param name="view">The view.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ExposedUpdateVisualState(NavigationView view) => UpdateVisualState(view);

    /// <summary>Raises the initialization.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedOnInitialized() => OnInitialized(EventArgs.Empty);

    /// <summary>Handles unloading.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedOnUnloaded() => OnUnloaded(this, new(UnloadedEvent));

    /// <summary>Handles a mouse button.</summary>
    /// <param name="args">The button event.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedOnMouseDown(MouseButtonEventArgs args) => OnMouseDown(args);

    /// <summary>Handles a size change.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedOnSizeChanged() => OnSizeChanged(this, null!);

    /// <summary>Clicks the back button handler.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedOnBackButtonClick() => OnBackButtonClick(this, new());

    /// <summary>Clicks the toggle button handler.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedOnToggleButtonClick() => OnToggleButtonClick(this, new());

    /// <summary>Clicks the search button handler.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedSearchButtonClick() => AutoSuggestBoxSymbolButtonOnClick(this, new());

    /// <summary>Handles a display mode change.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedOnPaneDisplayModeChanged() => OnPaneDisplayModeChanged();

    /// <summary>Handles an item template change.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedOnItemTemplateChanged() => OnItemTemplateChanged();

    /// <summary>Handles a breadcrumb click.</summary>
    /// <param name="args">The click.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedBreadcrumbClicked(BreadcrumbBarItemClickedEventArgs args) => BreadcrumbBarOnItemClicked(this, args);

    /// <summary>Adds the destinations of a list.</summary>
    /// <param name="list">The items.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedAddItemsToDictionaries(IEnumerable list) => AddItemsToDictionaries(list);

    /// <summary>Adds the destinations of both menus.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedAddItemsToDictionaries() => AddItemsToDictionaries();

    /// <summary>Adds the suggestions of a list.</summary>
    /// <param name="list">The items.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedAddSuggestions(IEnumerable list) => AddItemsToAutoSuggestBoxItems(list);

    /// <summary>Adds the suggestions of both menus.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedAddSuggestions() => AddItemsToAutoSuggestBoxItems();

    /// <summary>Navigates to the item with a title.</summary>
    /// <param name="list">The items to search.</param>
    /// <param name="title">The title.</param>
    /// <returns>True when an item was found.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal bool ExposedNavigateToSuggestion(IEnumerable list, string title) => NavigateToMenuItemFromAutoSuggestBox(list, title);

    /// <summary>Applies the item template to a list.</summary>
    /// <param name="list">The items.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedUpdateTemplates(IList list) => UpdateMenuItemsTemplate(list);

    /// <summary>Applies the item template to both menus.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedUpdateTemplates() => UpdateMenuItemsTemplate();

    /// <summary>Closes the item menus.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedCloseMenus() => CloseNavigationViewItemMenus();

    /// <summary>Deactivates the items of a list.</summary>
    /// <param name="list">The items.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedDeactivate(IEnumerable list) => DeactivateMenuItems(list);

    /// <summary>Raises every notification the view offers.</summary>
    /// <param name="page">The page of the navigation notifications.</param>
    /// <returns>True when a handler cancelled the navigation.</returns>
    internal bool ExposedRaiseNotifications(object page)
    {
        OnPaneOpened();
        OnPaneClosed();
        OnSelectionChanged();
        OnItemInvoked();
        OnBackRequested();
        var cancelled = OnNavigating(page);
        OnNavigated(page);
        return cancelled;
    }

    /// <summary>Disposes without releasing managed objects, or with them.</summary>
    /// <param name="disposing">True to release managed objects.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedDispose(bool disposing) => Dispose(disposing);

    /// <summary>Gets a template part by name.</summary>
    /// <typeparam name="T">The part type.</typeparam>
    /// <param name="name">The part name.</param>
    /// <returns>The part.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal T ExposedTemplateChild<T>(string name)
        where T : DependencyObject => GetTemplateChild(name, default(T));
}
