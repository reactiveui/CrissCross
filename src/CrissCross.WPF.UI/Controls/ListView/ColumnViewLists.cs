// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Threading;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Keeps a list's view state in step with its view, from when it loads until it unloads.</summary>
internal static class ColumnViewLists
{
    /// <summary>Follows a change of view. One delegate, so that the same one is added and removed.</summary>
    private static readonly EventHandler ViewChanged = OnViewPropertyChanged;

    /// <summary>Starts watching when the list first loads.</summary>
    /// <param name="sender">The list.</param>
    /// <param name="e">The event data.</param>
    internal static void StartOnce(object sender, RoutedEventArgs e)
    {
        var list = (System.Windows.Controls.ListView)sender;
        list.Loaded -= StartOnce;
        Start(list, (IColumnViewListHost)sender);
    }

    /// <summary>Releases what watching holds.</summary>
    /// <typeparam name="T">The list type.</typeparam>
    /// <param name="list">The list.</param>
    internal static void Release<T>(T list)
        where T : System.Windows.Controls.ListView, IColumnViewListHost
    {
        list.Unloading.Dispose();
        list.WatchState.Descriptor?.RemoveValueChanged(list, ViewChanged);
        list.WatchState = list.WatchState with { Descriptor = null };
    }

    /// <summary>Watches the view property until the list unloads.</summary>
    /// <param name="list">The list.</param>
    /// <param name="host">The same list.</param>
    private static void Start(System.Windows.Controls.ListView list, IColumnViewListHost host)
    {
        var descriptor = DependencyPropertyDescriptor.FromProperty(
            System.Windows.Controls.ListView.ViewProperty,
            typeof(System.Windows.Controls.ListView));
        host.WatchState = host.WatchState with { Descriptor = descriptor };
        descriptor.AddValueChanged(list, ViewChanged);
        host.Unloading.Disposable = Observable
            .FromEventPattern<RoutedEventHandler, RoutedEventArgs>(h => list.Unloaded += h, h => list.Unloaded -= h)
            .Take(1)
            .Subscribe(_ => Stop(list, host));
        Update(list);
    }

    /// <summary>Stops watching when the list unloads.</summary>
    /// <param name="list">The list.</param>
    /// <param name="host">The same list.</param>
    private static void Stop(System.Windows.Controls.ListView list, IColumnViewListHost host)
    {
        // Loading set the descriptor, and disposing also drops the subscription that leads here.
        host.WatchState.Descriptor!.RemoveValueChanged(list, ViewChanged);
        host.WatchState = host.WatchState with { Descriptor = null };
        host.Unloading.Disposable = null;
    }

    /// <summary>Follows a change of view.</summary>
    /// <param name="sender">The list.</param>
    /// <param name="e">The event data.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static void OnViewPropertyChanged(object? sender, EventArgs e) => Update((System.Windows.Controls.ListView)sender!);

    /// <summary>Records which view the list shows.</summary>
    /// <param name="list">The list.</param>
    private static void Update(System.Windows.Controls.ListView list)
    {
        var viewState = list.View is System.Windows.Controls.GridView ? ListViewViewState.GridView : ListViewViewState.Default;
        ((IColumnViewList)list).ViewState = viewState;
    }
}
