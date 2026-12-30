// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Threading;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Highlights matching menu items after navigation through a CrissCross host.</summary>
public partial class NavigationView : IUseHostedNavigation, IDisposable
{
    /// <summary>Gets the children of a menu item.</summary>
    /// <param name="items">The list the item reports, which another implementation may leave unset.</param>
    /// <returns>The children.</returns>
    internal static IEnumerable ChildrenOf(IList? items) => items ?? Array.Empty<object>();

    /// <summary>Gets the view model a page shows.</summary>
    /// <param name="page">The page navigated to.</param>
    /// <returns>Its data context, or <see langword="null"/>.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static object? ViewModelOf(object? page) => (page as FrameworkElement)?.DataContext;

    /// <summary>Marks the view disposed and releases managed navigation resources when requested.</summary>
    /// <param name="disposing">True to release managed resources; otherwise, false.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }

        if (!disposing)
        {
            return;
        }

        _state.ViewModelNavigationSubscriptions?.Dispose();
        _state = _state with { ViewModelNavigationSubscriptions = null };
    }

    /// <summary>Installs a navigation handler that schedules menu selection from the page's view model type.</summary>
    private void EnsureViewModelFirstWiring()
    {
        if (_state.ViewModelNavigationSubscriptions is not null)
        {
            return;
        }

        _state = _state with { ViewModelNavigationSubscriptions = [] };

        // The content frame navigates later, so the new page comes from the event and not from the presenter.
        // Its data context is read later too, because it is assigned after the event.
        Navigated += (_, args) =>
        {
            var page = args.Page;
            _ = Dispatcher.BeginInvoke(
                () =>
                {
                    if (ViewModelOf(page) is { } viewModel)
                    {
                        ActivateItemForViewModel(viewModel.GetType());
                    }
                },
                DispatcherPriority.Background);
        };
    }

    /// <summary>Activates the first item targeting the exact type and clears other active items.</summary>
    /// <param name="viewModelType">The runtime view model type to match.</param>
    private void ActivateItemForViewModel(Type viewModelType)
    {
        List<INavigationViewItem> allItems = [];
        INavigationViewItem? match = null;
        foreach (var item in EnumerateAllItems())
        {
            allItems.Add(item);
            if (match is null && item is NavigationViewItem { TargetViewModelType: { } targetViewModelType } && targetViewModelType == viewModelType)
            {
                match = item;
            }
        }

        if (match is null)
        {
            return;
        }

        // Deactivate others
        foreach (var item in allItems)
        {
            if (item == match)
            {
                continue;
            }

            if (item.IsActive)
            {
                item.Deactivate(this);
            }
        }

        // Activate and set selection
        match.Activate(this);
        if (SelectedItem == match)
        {
            return;
        }

        SelectedItem = match;
        OnSelectionChanged();
    }

    /// <summary>Walks both menu trees.</summary>
    /// <returns>All main and footer navigation items, including descendants, with the main menu first.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<INavigationViewItem> EnumerateAllItems() =>
        MenuTree.Walk<INavigationViewItem>(MenuItems, FooterMenuItems, static item => ChildrenOf(item.MenuItems));
}
