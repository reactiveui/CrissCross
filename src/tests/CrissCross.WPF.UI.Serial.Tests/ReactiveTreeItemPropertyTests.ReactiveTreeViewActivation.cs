// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Threading;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>ReactiveTreeItem</c>.</summary>
public sealed partial class ReactiveTreeItemPropertyTests
{
    /// <summary>Verifies a shown view lists the root items of whichever view model it holds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Activated_ShowsTheRootItemsOfItsViewModel()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            var first = new NamedTreeItem("first");
            var second = new NamedTreeItem("second");
            var view = new ReactiveTreeView();
            var window = new System.Windows.Window { Content = view };
            window.Show();
            try
            {
                await Settle();
                view.ViewModel!.Children.Add(first);
                await Settle();
                var listed = Lists(view, first);
                var other = new ReactiveTreeViewModel();
                other.Children.Add(second);
                view.ViewModel = other;
                await Settle();
                var replaced = Lists(view, second);
                view.ViewModel = null;
                await Settle();
                return listed && replaced && Lists(view, second);
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>Lets queued work on the dispatcher finish.</summary>
    /// <returns>A task that ends once the dispatcher is idle.</returns>
    private static async Task Settle() =>
        await Dispatcher.CurrentDispatcher.InvokeAsync(static () => { }, DispatcherPriority.ApplicationIdle);

    /// <summary>Determines whether the view lists exactly one item.</summary>
    /// <param name="view">The view.</param>
    /// <param name="item">The item.</param>
    /// <returns>True when it does.</returns>
    private static bool Lists(ReactiveTreeView view, ReactiveTreeItem item)
    {
        if (view.ItemsSource is not IEnumerable<ReactiveTreeItem> items)
        {
            return false;
        }

        List<ReactiveTreeItem> listed = [.. items];
        return listed.Count == 1 && ReferenceEquals(listed[0], item);
    }
}
