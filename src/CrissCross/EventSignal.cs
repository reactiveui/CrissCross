// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.CompilerServices;
using System.Threading;

#if REACTIVE_SHIM
using SignalFactory = ReactiveUI.Primitives.Reactive.Signals.Signal;
#else
using SignalFactory = ReactiveUI.Primitives.Signals.Signal;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Creates observable event streams backed by ReactiveUI.Primitives.</summary>
public static class EventSignal
{
    /// <summary>Creates a projected observable event sequence.</summary>
    /// <typeparam name="TEventHandler">The event handler delegate type.</typeparam>
    /// <typeparam name="TEventArgs">The event arguments type.</typeparam>
    /// <param name="handlerFactory">Creates the concrete event delegate from a standard event handler.</param>
    /// <param name="addHandler">The handler subscription callback.</param>
    /// <param name="removeHandler">The handler unsubscription callback.</param>
    /// <returns>An observable sequence of event arguments.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IObservable<TEventArgs> From<TEventHandler, TEventArgs>(
        Func<EventHandler<TEventArgs>, TEventHandler> handlerFactory,
        Action<TEventHandler> addHandler,
        Action<TEventHandler> removeHandler)
        where TEventHandler : Delegate
        where TEventArgs : EventArgs
    {
        ArgumentExceptionHelper.ThrowIfNull(handlerFactory);
        ArgumentExceptionHelper.ThrowIfNull(addHandler);
        ArgumentExceptionHelper.ThrowIfNull(removeHandler);

        return SignalFactory.CreateSafe<TEventArgs>(observer =>
        {
            // The subscription receives the event itself, so a subscriber needs no object to carry its observer.
            var subscription = new EventSubscription<TEventHandler, TEventArgs>(observer, removeHandler);
            var handler = handlerFactory(subscription.OnEvent);
            subscription.Handler = handler;

            addHandler(handler);

            return subscription;
        });
    }

    /// <summary>Creates an observable sequence for a standard generic event handler.</summary>
    /// <typeparam name="TEventArgs">The event arguments type.</typeparam>
    /// <param name="addHandler">The handler subscription callback.</param>
    /// <param name="removeHandler">The handler unsubscription callback.</param>
    /// <returns>An observable sequence of event arguments.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IObservable<TEventArgs> From<TEventArgs>(
        Action<EventHandler<TEventArgs>> addHandler,
        Action<EventHandler<TEventArgs>> removeHandler)
        where TEventArgs : EventArgs =>
        From<EventHandler<TEventArgs>, TEventArgs>(static handler => handler, addHandler, removeHandler);

    /// <summary>Passes an event to its observer, and removes the handler when the subscription is disposed.</summary>
    /// <typeparam name="TEventHandler">The event handler delegate type.</typeparam>
    /// <typeparam name="TEventArgs">The event arguments type.</typeparam>
    /// <param name="observer">The observer the event arguments go to.</param>
    /// <param name="removeHandler">The event unsubscription callback.</param>
    internal sealed class EventSubscription<TEventHandler, TEventArgs>(IObserver<TEventArgs> observer, Action<TEventHandler> removeHandler) : IDisposable
        where TEventHandler : Delegate
    {
        /// <summary>The unsubscription callback, or null once it has run.</summary>
        private Action<TEventHandler>? _removeHandler = removeHandler;

        /// <summary>Gets or sets the delegate that was added to the event, which is the one removed.</summary>
        internal TEventHandler? Handler { get; set; }

        /// <summary>Removes the subscribed event handler once.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Dispose() => Interlocked.Exchange(ref _removeHandler, null)?.Invoke(Handler!);

        /// <summary>Sends the arguments of a raised event to the observer.</summary>
        /// <param name="sender">The object that raised the event, which is not used.</param>
        /// <param name="eventArgs">The event arguments.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void OnEvent(object? sender, TEventArgs eventArgs) => observer.OnNext(eventArgs);
    }
}
