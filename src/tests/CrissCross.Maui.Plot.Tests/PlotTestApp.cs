// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Concurrent;
using Microsoft.Maui.Dispatching;
#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Runs MAUI plot controls in tests with a manually drained dispatch queue.</summary>
internal static class PlotTestApp
{
    /// <summary>Limits how long the test waits for collection notifications to update the control.</summary>
    private static readonly TimeSpan NotificationTimeout = TimeSpan.FromSeconds(5);

    /// <summary>Gets the number of callbacks that wait for the test dispatcher.</summary>
    internal static int PendingCount => TestDispatcherProvider.Current.Count;

    /// <summary>Sets how the current test dispatcher treats callers.</summary>
    /// <param name="isRequired">Whether the dispatcher says that callers must post their work.</param>
    /// <param name="accepts">Whether the dispatcher takes posted work.</param>
    internal static void SetDispatch(bool isRequired, bool accepts)
    {
        var dispatcher = TestDispatcherProvider.Current;
        dispatcher.IsRequired = isRequired;
        dispatcher.Accepts = accepts;
    }

    /// <summary>Runs queued dispatch callbacks until the test dispatcher queue is empty.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static void Drain() => TestDispatcherProvider.Current.Drain();

    /// <summary>Waits for asynchronous collection notifications while draining native dispatch work.</summary>
    /// <param name="ready">A check that returns true when the control reflects the expected update.</param>
    /// <exception cref="TimeoutException">The collection notifications did not complete before the timeout.</exception>
    internal static void WaitUntil(Func<bool> ready)
    {
        var completed = SpinWait.SpinUntil(
            () =>
            {
                Drain();
                return ready();
            },
            NotificationTimeout);
        if (completed)
        {
            return;
        }

        throw new TimeoutException("Native collection notifications did not complete.");
    }

    /// <summary>Marshals collection notifications to the test's native dispatcher.</summary>
    /// <param name="dispatcher">The test dispatcher that queues posted callbacks.</param>
    internal sealed class NativeSynchronizationContext(IDispatcher dispatcher) : SynchronizationContext
    {
        /// <inheritdoc />
        public override void Post(SendOrPostCallback d, object? state) => _ = dispatcher.Dispatch(() => d(state));
    }

    /// <summary>Gives every thread a dispatcher of its own, which is the thread's for as long as it lives.</summary>
    internal sealed class TestDispatcherProvider : IDispatcherProvider
    {
        /// <summary>The dispatcher of the current thread, once it has asked for one.</summary>
        [ThreadStatic]
        private static QueuedDispatcher? _dispatcher;

        /// <summary>Gets the dispatcher of the current thread.</summary>
        internal static QueuedDispatcher Current => _dispatcher ??= new();

        /// <inheritdoc />
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public IDispatcher GetForCurrentThread() => Current;

        /// <summary>
        /// Gives the current thread a new dispatcher. A test that waits lets its thread start another test, which must
        /// not empty or reconfigure the queue the waiting test still drains.
        /// </summary>
        /// <returns>The new dispatcher.</returns>
        internal static QueuedDispatcher Renew() => _dispatcher = new();
    }

    /// <summary>Queues immediate control work for the test to drain and does not support timers.</summary>
    internal sealed class QueuedDispatcher : IDispatcher
    {
        /// <summary>Stores callbacks in the order the dispatcher accepted them.</summary>
        private readonly ConcurrentQueue<Action> _pending = new();

        /// <summary>Records the creating thread so other threads know to dispatch work.</summary>
        private readonly int _ownerThread = Environment.CurrentManagedThreadId;

        /// <inheritdoc />
        public bool IsDispatchRequired => IsRequired || Environment.CurrentManagedThreadId != _ownerThread;

        /// <summary>Gets or sets a value indicating whether the owning thread must post its work too.</summary>
        internal bool IsRequired { get; set; }

        /// <summary>Gets or sets a value indicating whether posted work is taken.</summary>
        internal bool Accepts { get; set; } = true;

        /// <summary>Gets the number of callbacks in the queue.</summary>
        internal int Count => _pending.Count;

        /// <inheritdoc />
        public bool Dispatch(Action action)
        {
            if (!Accepts)
            {
                return false;
            }

            _pending.Enqueue(action);
            return true;
        }

        /// <inheritdoc />
        public bool DispatchDelayed(TimeSpan delay, Action action) => throw new NotSupportedException("Use the manual scheduler for delayed scheduling tests.");

        /// <inheritdoc />
        public IDispatcherTimer CreateTimer() => throw new NotSupportedException("These native-control tests do not start dispatcher timers.");

        /// <summary>Runs queued callbacks in order until the queue is empty.</summary>
        internal void Drain()
        {
            while (_pending.TryDequeue(out var action))
            {
                action();
            }
        }
    }
}
