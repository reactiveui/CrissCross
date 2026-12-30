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

/// <summary>Switches between regular list styling and grid styling based on the current WPF view.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public class ListView : System.Windows.Controls.ListView, IColumnViewListHost
{
    /// <summary>Dependency property backing <see cref="ViewState"/>.</summary>
    public static readonly DependencyProperty ViewStateProperty = DependencyProperty.Register(
        nameof(ViewState),
        typeof(ListViewViewState),
        typeof(ListView),
        new FrameworkPropertyMetadata(ListViewViewState.Default, OnViewStateChanged));

    /// <summary>Set to 1 once disposed.</summary>
    private int _disposed;

    /// <summary>Initializes static members of the <see cref="ListView"/> class.</summary>
    static ListView() =>
        DefaultStyleKeyProperty.OverrideMetadata(typeof(ListView), new FrameworkPropertyMetadata(typeof(ListView)));

    /// <summary>Initializes a new instance of the <see cref="ListView"/> class.</summary>
    public ListView() => Loaded += ColumnViewLists.StartOnce;

    /// <inheritdoc />
    SerialDisposable IColumnViewListHost.Unloading { get; } = new();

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

    /// <summary>Passes a view state change to the list.</summary>
    /// <param name="d">The list.</param>
    /// <param name="e">The change.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static void OnViewStateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((ListView)d).OnViewStateChanged(e);
}
