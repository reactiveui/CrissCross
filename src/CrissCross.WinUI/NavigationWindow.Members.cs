// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media.Animation;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI;
#else
namespace CrissCross.WinUI;
#endif

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public partial class NavigationWindow
{
    /// <summary>Publishes when the window becomes active.</summary>
    private readonly Signal<Unit> _activated = new();

    /// <summary>Publishes when the window loses activation.</summary>
    private readonly Signal<Unit> _deactivated = new();

    /// <summary>The activation and close state of the window.</summary>
    private NavigationWindowState _state;

    /// <summary>Gets the window's routed content host.</summary>
    public ViewModelRoutedViewHost NavigationFrame { get; }

    /// <summary>Gets or sets the stable route name used by this window.</summary>
    /// <remarks>A unique name is generated on first activation if no name was supplied.</remarks>
    public string HostName
    {
        get => NavigationFrame.HostName;
        set => NavigationWindowLifetime.Rename(this, NavigationFrame, _state, value);
    }

    /// <summary>Gets or sets whether the window permits backwards navigation.</summary>
    public bool? NavigateBackIsEnabled
    {
        get => NavigationFrame.NavigateBackIsEnabled;
        set => NavigationFrame.NavigateBackIsEnabled = value;
    }

    /// <summary>Gets the window's back-navigation availability stream.</summary>
    public IObservable<bool?> CanNavigateBack => NavigationFrame.CanNavigateBackObservable;

    /// <summary>Gets the transitions applied to routed content.</summary>
    public TransitionCollection? NavigationTransitions => NavigationFrame.NavigationTransitions;

    /// <summary>Releases the window's managed resources after it closes.</summary>
    /// <param name="disposing">Whether managed resources should be released.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!NavigationWindowLifetime.TryDispose(ref _state, disposing, out var isClosing))
        {
            return;
        }

        if (!isClosing)
        {
            Activated -= OnWindowActivated;
            Closed -= OnWindowClosed;
        }

        NavigationWindowLifetime.Release(NavigationFrame, _state.IsActive, _activated, _deactivated, isClosing ? null : this);
    }

    /// <summary>Forwards changes in the native activation state.</summary>
    /// <param name="sender">The window raising the event.</param>
    /// <param name="args">The native activation state.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnWindowActivated(object sender, WindowActivatedEventArgs args) =>
        ApplyActivation(this, args.WindowActivationState != WindowActivationState.Deactivated);

    /// <summary>Releases the navigation host and activation subscriptions when the window closes.</summary>
    /// <param name="sender">The window raising the event.</param>
    /// <param name="args">The native close event.</param>
    private void OnWindowClosed(object sender, WindowEventArgs args)
    {
        _state = _state with { CloseRequest = args };

        // Handlers attached after this one can still cancel the close, so decide once they have all run.
        _ = DispatcherQueue.TryEnqueue(() => CompleteClose(this, args.Handled));
    }
}
