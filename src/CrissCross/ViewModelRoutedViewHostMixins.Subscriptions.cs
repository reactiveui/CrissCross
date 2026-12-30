// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Provides navigation helpers for routed view hosts.</summary>
public static partial class ViewModelRoutedViewHostMixins
{
    /// <summary>Gets the registrations that each view owns. The table lets a view and its handlers be collected together.</summary>
    private static readonly ConditionalWeakTable<INotifiyNavigation, List<IDisposable>> _viewRegistrations = new();

    /// <summary>Subscribes a view to a shared signal without letting the signal keep the view alive.</summary>
    /// <typeparam name="T">The signal value type.</typeparam>
    /// <param name="signal">The shared signal.</param>
    /// <param name="view">The view that owns the handler.</param>
    /// <param name="handler">The handler. Disposing the view's <see cref="INotifiyNavigation.CleanUp"/> releases it.</param>
    private static void SubscribeForView<T>(Signal<T> signal, INotifiyNavigation view, Action<T> handler)
    {
        ViewRegistration<T> registration;
        lock (_gate)
        {
            var owned = _viewRegistrations.GetValue(view, static _ => []);
            registration = new(owned, handler);
            owned.Add(registration);
        }

        registration.Attach(signal);
        _ = registration.DisposeWith(view.CleanUp);
    }

    /// <summary>Holds the handler of one view, which the view keeps alive.</summary>
    /// <typeparam name="T">The signal value type.</typeparam>
    /// <param name="owner">The registrations of the view.</param>
    /// <param name="handler">The handler.</param>
    private sealed class ViewRegistration<T>(List<IDisposable> owner, Action<T> handler) : IDisposable
    {
        /// <summary>The handler. It is collected with this registration, which nothing holds once disposed.</summary>
        private readonly Action<T> _handler = handler;

        /// <summary>The subscription to the shared signal, set by <see cref="Attach"/> before anything can dispose this.</summary>
        private SubscriptionState _state;

        /// <inheritdoc/>
        public void Dispose()
        {
            _state.Subscription!.Dispose();
            lock (_gate)
            {
                _ = owner.Remove(this);
            }
        }

        /// <summary>Subscribes a weak relay to the signal.</summary>
        /// <param name="signal">The shared signal.</param>
        internal void Attach(Signal<T> signal)
        {
            WeakRelay<T> relay = new(this);
            var subscription = signal.Subscribe(relay.Forward);
            _state = new(subscription);
            relay.Attach(subscription);
        }

        /// <summary>Passes a value to the handler.</summary>
        /// <param name="value">The value.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Invoke(T value) => _handler(value);
    }

    /// <summary>The part of a registration that the shared signal holds. It only holds the view's handler weakly.</summary>
    /// <typeparam name="T">The signal value type.</typeparam>
    /// <param name="registration">The registration.</param>
    private sealed class WeakRelay<T>(ViewRegistration<T> registration)
    {
        /// <summary>The registration, while its view is alive.</summary>
        private readonly WeakReference<ViewRegistration<T>> _registration = new(registration);

        /// <summary>The subscription to end once the view has been collected.</summary>
        private SubscriptionState _state;

        /// <summary>Takes the subscription that holds this relay.</summary>
        /// <param name="subscription">The subscription.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Attach(IDisposable subscription) => _state = new(subscription);

        /// <summary>Passes a value on, or ends the subscription of a collected view.</summary>
        /// <param name="value">The value.</param>
        internal void Forward(T value)
        {
            if (_registration.TryGetTarget(out var target))
            {
                target.Invoke(value);
                return;
            }

            _state.Subscription!.Dispose();
        }
    }
}
