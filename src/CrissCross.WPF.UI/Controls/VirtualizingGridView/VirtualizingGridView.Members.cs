// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
using System.Windows.Data;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public partial class VirtualizingGridView
{
    /// <inheritdoc />
    ListViewState IColumnViewListHost.WatchState { get; set; }

    /// <summary>Gets or sets which view the list is showing.</summary>
    public ListViewViewState ViewState
    {
        get => (ListViewViewState)GetValue(ViewStateProperty);
        set => SetCurrentValue(ViewStateProperty, value);
    }

    /// <summary>Releases the resources of the list.</summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Runs when the view state changes.</summary>
    /// <param name="e">The change.</param>
    protected virtual void OnViewStateChanged(DependencyPropertyChangedEventArgs e)
    {
    }

    /// <summary>Releases the resources of the list.</summary>
    /// <param name="disposing">Whether managed resources are released.</param>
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

        ColumnViewLists.Release(this);
    }
}
