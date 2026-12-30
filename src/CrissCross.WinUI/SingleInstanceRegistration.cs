// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Threading;
using Microsoft.UI.Xaml;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI;
#else
namespace CrissCross.WinUI;
#endif

/// <summary>Holds the claim on the primary instance, and the window that later launches activate.</summary>
internal sealed class SingleInstanceRegistration : IDisposable
{
    /// <summary>Serializes registration and cleanup.</summary>
    private readonly Lock _gate = new();

    /// <summary>The claim, or null when none is held. It only changes under the lock.</summary>
    private SingleInstanceState? _state;

    /// <summary>Releases the claim and detaches the window. The registration can be used again.</summary>
    public void Dispose()
    {
        lock (_gate)
        {
            if (_state is { Window: { } window } state)
            {
                window.Closed -= state.ClosedHandler;
            }

            Release();
        }
    }

    /// <summary>Claims the event name once, and attaches the first window supplied.</summary>
    /// <param name="eventName">The event name. It is ignored once a claim is held.</param>
    /// <param name="window">The window to activate on later launches.</param>
    /// <exception cref="InvalidOperationException">Another application instance is running.</exception>
    internal void Register(string eventName, Window? window)
    {
        lock (_gate)
        {
            var state = _state ??= new(Make.ClaimInstance(eventName), null, null, null);
            if (window is null || state.Window is not null)
            {
                return;
            }

            // Handlers attached after this one can still cancel the close, so decide once they have all run.
            Windows.Foundation.TypedEventHandler<object, WindowEventArgs> closedHandler =
                (_, args) => _ = window.DispatcherQueue.TryEnqueue(() => CompleteClose(window, args.Handled));
            var wait = ThreadPool.RegisterWaitForSingleObject(state.ActivationEvent, Make.ActivateWindow, window, Timeout.Infinite, false);
            window.Closed += closedHandler;
            _state = state with { ActivationWait = wait, ClosedHandler = closedHandler, Window = window };
        }
    }

    /// <summary>Releases the claim after the attached window has closed.</summary>
    /// <param name="window">The window that reported the close.</param>
    /// <param name="isCanceled">Whether a handler canceled the close.</param>
    internal void CompleteClose(Window window, bool isCanceled)
    {
        lock (_gate)
        {
            if (isCanceled || !ReferenceEquals(_state?.Window, window))
            {
                return;
            }

            Release();
        }
    }

    /// <summary>Drops the wait and the event. The caller holds the lock.</summary>
    private void Release()
    {
        _ = _state?.ActivationWait?.Unregister(null);
        _state?.ActivationEvent.Dispose();
        _state = null;
    }
}
