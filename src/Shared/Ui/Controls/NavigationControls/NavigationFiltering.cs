// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI
using Microsoft.UI.Xaml;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Hides the navigation items whose names do not hold the filter.</summary>
internal static class NavigationFiltering
{
    /// <summary>The metadata of an items source, which is filtered as it is assigned.</summary>
    /// <returns>New metadata.</returns>
    internal static PropertyMetadata ItemsSourceMetadata() => new(null, OnItemsSourceChanged);

    /// <summary>The metadata of the filter.</summary>
    /// <returns>New metadata.</returns>
    internal static PropertyMetadata FilterMetadata() => new(string.Empty, OnFilterChanged);

    /// <summary>Reports whether an item stays visible. Items without a name always do.</summary>
    /// <param name="name">The name of the item.</param>
    /// <param name="filter">The filter.</param>
    /// <returns><see langword="true"/> to keep the item visible.</returns>
    internal static bool IsMatch(string? name, string filter) =>
        string.IsNullOrEmpty(name) || name!.Contains(filter);

    /// <summary>Shows the items that match and hides the rest.</summary>
    /// <param name="items">The items.</param>
    /// <param name="filter">The filter.</param>
    private static void Apply(IEnumerable<NavigationModel> items, string filter)
    {
        foreach (var item in items)
        {
            item.Visibility = IsMatch(item.Name, filter) ? Visibility.Visible : Visibility.Collapsed;
        }
    }

    /// <summary>Applies a new filter.</summary>
    /// <param name="d">The control.</param>
    /// <param name="e">The change. Values other than strings leave the items unchanged.</param>
    private static void OnFilterChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not INavigationList { ItemsSource: { } items } || e.NewValue is not string filter)
        {
            return;
        }

        Apply(items, filter);
    }

    /// <summary>Applies the filter to a new items source.</summary>
    /// <param name="d">The control.</param>
    /// <param name="e">The change.</param>
    private static void OnItemsSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not INavigationList { Filter: { Length: > 0 } filter } || e.NewValue is not IEnumerable<NavigationModel> items)
        {
            return;
        }

        Apply(items, filter);
    }
}
