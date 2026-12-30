// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using Microsoft.UI.Xaml.Controls;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Animations;
#else
using CrissCross.WinUI.UI.Animations;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Displays app content with a header and a menu for switching pages.</summary>
public partial interface INavigationView
{
    /// <summary>Occurs when the NavigationView pane is opened.</summary>
    event EventHandler<RoutedEventArgs>? PaneOpened;

    /// <summary>Occurs when the NavigationView pane is closed.</summary>
    event EventHandler<RoutedEventArgs>? PaneClosed;

    /// <summary>Occurs when the currently selected item changes.</summary>
    event EventHandler<RoutedEventArgs>? SelectionChanged;

    /// <summary>Occurs when an item in the menu receives an interaction such as a click or tap.</summary>
    event EventHandler<RoutedEventArgs>? ItemInvoked;

    /// <summary>Occurs when the back button receives an interaction such as a click or tap.</summary>
    event EventHandler<RoutedEventArgs>? BackRequested;

    /// <summary>Occurs before the view accepts a navigation request. Handlers can cancel it.</summary>
    event EventHandler<NavigatingCancelEventArgs>? Navigating;

    /// <summary>Occurs when a navigation request is accepted.</summary>
    event EventHandler<NavigatedEventArgs>? Navigated;
}
