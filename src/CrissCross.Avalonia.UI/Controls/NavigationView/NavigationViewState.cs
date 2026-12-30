// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>What changes in a <see cref="NavigationView"/>.</summary>
/// <param name="JournalIndex">The position in the navigation history, or -1 before the first navigation.</param>
/// <param name="ServiceProvider">Creates pages, when set.</param>
/// <param name="PageService">Creates pages when there is no service provider.</param>
/// <param name="CurrentItem">The item whose page is shown.</param>
/// <param name="BackButton">The back button of the applied template.</param>
/// <param name="ToggleButton">The pane button of the applied template.</param>
internal readonly record struct NavigationViewState(
    int JournalIndex,
    IServiceProvider? ServiceProvider = null,
    IPageService? PageService = null,
    INavigationViewItem? CurrentItem = null,
    global::Avalonia.Controls.Button? BackButton = null,
    global::Avalonia.Controls.Button? ToggleButton = null);
