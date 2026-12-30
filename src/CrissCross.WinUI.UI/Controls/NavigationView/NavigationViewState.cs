// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="NavigationView"/> that change.</summary>
internal readonly record struct NavigationViewState
{
    /// <summary>Gets the search box whose events this view handles.</summary>
    internal AutoSuggestBox? ConnectedSearchBox { get; init; }

    /// <summary>Gets the pane whose width follows the open state.</summary>
    internal FrameworkElement? PaneGrid { get; init; }

    /// <summary>Gets the page shown before the template was applied or moved from the last template.</summary>
    internal object? PendingContent { get; init; }

    /// <summary>Gets the breadcrumb bar whose clicks this view handles.</summary>
    internal BreadcrumbBar? ConnectedBreadcrumbBar { get; init; }

    /// <summary>Gets the first service consulted to resolve a destination page.</summary>
    internal IServiceProvider? ServiceProvider { get; init; }

    /// <summary>Gets the page loader used when there is no service provider.</summary>
    internal IPageService? PageService { get; init; }

    /// <summary>Gets the zero-based position of the current journal entry, or -1 if the journal is empty.</summary>
    internal int CurrentIndexInJournal { get; init; }

    /// <summary>Gets a value indicating whether no template has shown the pending page yet.</summary>
    internal bool IsPendingContentNew { get; init; }
}
