// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if !REACTIVE_SHIM
using ReactiveUI;
#endif

namespace CrissCross.Tests;

/// <summary>A view model that implements <see cref="IRxObject"/> by forwarding to <see cref="RxObjectOperations"/>.</summary>
internal sealed class ForwardingViewModel : ReactiveObject, IRxObject
{
    /// <summary>The display name and the owned resources.</summary>
    private RxObjectState _state = RxObjectOperations.CreateState();

    /// <inheritdoc/>
    public string? Name => RxObjectOperations.GetName(this);

    /// <inheritdoc/>
    public string? DisplayName
    {
        get => _state.DisplayName;
        set => RxObjectOperations.SetDisplayName(this, ref _state, value);
    }

    /// <summary>Gets a value indicating whether the resources have been released.</summary>
    public bool IsDisposed => RxObjectOperations.IsDisposed(in _state);

    /// <summary>Gets the resources released with this object.</summary>
    public CompositeDisposable Disposables => _state.Disposables;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Dispose() => RxObjectOperations.Dispose(in _state, true);

    /// <inheritdoc/>
    public void WhenNavigatedFrom(IViewModelNavigationEventArgs e)
    {
    }

    /// <inheritdoc/>
    public void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables)
    {
    }

    /// <inheritdoc/>
    public void WhenNavigating(IViewModelNavigatingEventArgs e)
    {
    }
}
