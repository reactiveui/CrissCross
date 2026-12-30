// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif
#if REACTIVELIST_REACTIVE
using ReactiveList.Reactive.Collections;
#else
using ReactiveList.Collections;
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

/// <summary>Supplies the root items of a <c>ReactiveTreeView</c>.</summary>
[System.Diagnostics.DebuggerDisplay("{GetType().Name,nq}, {Children.Count,nq} root items")]
#if CRISSCROSS_WINUI
[WinRT.GeneratedBindableCustomProperty]
#endif
public partial class ReactiveTreeViewModel : ReactiveObject, IRxObject
{
    /// <summary>The disposables and display name.</summary>
    private RxObjectState _rxState = RxObjectOperations.CreateState();

    /// <summary>Gets the live list of root items.</summary>
    public ReactiveList<ReactiveTreeItem> Children { get; } = [];

    /// <inheritdoc/>
    public string? Name => RxObjectOperations.GetName(this);

    /// <inheritdoc/>
    public string? DisplayName
    {
        get => _rxState.DisplayName;
        set => RxObjectOperations.SetDisplayName(this, ref _rxState, value);
    }

    /// <summary>Gets a value indicating whether the instance is disposed.</summary>
    public bool IsDisposed => RxObjectOperations.IsDisposed(in _rxState);

    /// <summary>Gets the subscriptions that are released with this instance.</summary>
    protected CompositeDisposable Disposables => _rxState.Disposables;

    /// <inheritdoc/>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <inheritdoc/>
    public virtual void WhenNavigatedFrom(IViewModelNavigationEventArgs e)
    {
    }

    /// <inheritdoc/>
    public virtual void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables)
    {
    }

    /// <inheritdoc/>
    public virtual void WhenNavigating(IViewModelNavigatingEventArgs e)
    {
    }

    /// <summary>Releases the list of root items together with the view model.</summary>
    /// <param name="disposing"><c>true</c> to release managed resources; otherwise, <c>false</c>.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            Children.Dispose();
        }

        RxObjectOperations.Dispose(in _rxState, disposing);
    }
}
