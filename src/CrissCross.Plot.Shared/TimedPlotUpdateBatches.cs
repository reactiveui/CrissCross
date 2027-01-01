// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;

#if PLOT_MAUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#elif PLOT_MAUI
namespace CrissCross.Maui.Plot;
#elif PLOT_AVALONIA && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#elif PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot;
#elif PLOT_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#elif PLOT_WINUI
namespace CrissCross.WinUI.Plot;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>Groups plot updates by time and size. A batch is sent when it is full, or when its window ends.
/// Every update is delivered once and in order, even when the source ends as a window closes.</summary>
/// <param name="source">The updates to group.</param>
/// <param name="window">How long to collect updates after the first one in a batch.</param>
/// <param name="maxBatchSize">The number of updates that fills a batch. One or less sets no limit.</param>
/// <param name="scheduler">The scheduler that times each window.</param>
[DebuggerDisplay("TimedPlotUpdateBatches: {_window}")]
internal sealed class TimedPlotUpdateBatches(IObservable<ReactivePlotUpdate> source, TimeSpan window, int maxBatchSize, IScheduler scheduler) : IObservable<IList<ReactivePlotUpdate>>
{
    /// <summary>The updates to group.</summary>
    private readonly IObservable<ReactivePlotUpdate> _source = source;

    /// <summary>How long to collect updates after the first one in a batch.</summary>
    private readonly TimeSpan _window = window;

    /// <summary>The number of updates that fills a batch.</summary>
    private readonly int _fullSize = maxBatchSize > 1 ? maxBatchSize : int.MaxValue;

    /// <summary>The scheduler that times each window.</summary>
    private readonly IScheduler _scheduler = scheduler;

    /// <inheritdoc/>
    public IDisposable Subscribe(IObserver<IList<ReactivePlotUpdate>> observer)
    {
        ArgumentExceptionHelper.ThrowIfNull(observer);
        var collector = new Collector(observer, _window, _fullSize, _scheduler);
        collector.Attach(_source.Subscribe(collector));
        return collector;
    }

    /// <summary>Collects the updates of one subscription.</summary>
    /// <param name="observer">The observer that receives the batches.</param>
    /// <param name="window">How long to collect updates after the first one in a batch.</param>
    /// <param name="fullSize">The number of updates that fills a batch.</param>
    /// <param name="scheduler">The scheduler that times each window.</param>
    [DebuggerDisplay("Collector: {_pending.Count} waiting")]
    private sealed class Collector(IObserver<IList<ReactivePlotUpdate>> observer, TimeSpan window, int fullSize, IScheduler scheduler) : IObserver<ReactivePlotUpdate>, IDisposable
    {
        /// <summary>Guards the state. It is held during delivery, so that a later batch or the end cannot overtake a batch.</summary>
        private readonly Lock _gate = new();

        /// <summary>The timer of the open window.</summary>
        private readonly SerialDisposable _timer = new();

        /// <summary>The subscription to the source.</summary>
        private readonly SerialDisposable _subscription = new();

        /// <summary>Closed batches that have not been delivered yet, oldest first.</summary>
        private readonly Queue<List<ReactivePlotUpdate>> _closed = new();

        /// <summary>The values that change while the object is in use.</summary>
        private CollectorState _state = new() { Pending = [] };

        /// <summary>One while a delivery is in progress. The observer can send another update while it receives a batch.</summary>
        private int _delivering;

        /// <summary>Keeps the subscription to the source, so that it can be disposed.</summary>
        /// <param name="subscription">The subscription.</param>
        public void Attach(IDisposable subscription) => _subscription.Disposable = subscription;

        /// <inheritdoc/>
        public void OnNext(ReactivePlotUpdate value)
        {
            lock (_gate)
            {
                if (_state.Stopped)
                {
                    return;
                }

                _state.Pending.Add(value);
                if (_state.Pending.Count >= fullSize)
                {
                    CloseBatch();
                    Deliver();
                }
                else if (_state.Pending.Count == 1)
                {
                    _timer.Disposable = scheduler.Schedule(window, new BatchWindow(this, _state.Batch).Close);
                }
            }
        }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void OnError(Exception error) => End(() => observer.OnError(error));

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void OnCompleted() => End(observer.OnCompleted);

        /// <inheritdoc/>
        public void Dispose()
        {
            lock (_gate)
            {
                _state = _state with { Stopped = true, End = null };
                _closed.Clear();
            }

            _timer.Dispose();
            _subscription.Dispose();
        }

        /// <summary>Delivers what is collected and then tells the observer that the source has ended.</summary>
        /// <param name="end">Tells the observer.</param>
        private void End(Action end)
        {
            lock (_gate)
            {
                if (_state.Stopped)
                {
                    return;
                }

                // Updates that arrived before the end are still the source's data.
                CloseBatch();
                _state = _state with { Stopped = true, End = end };
                Deliver();
            }

            _timer.Dispose();
        }

        /// <summary>Delivers a batch when its window ends.</summary>
        /// <param name="opened">The batch that the window was opened for.</param>
        private void CloseWindow(long opened)
        {
            lock (_gate)
            {
                if (_state.Stopped || opened != _state.Batch)
                {
                    return;
                }

                CloseBatch();
                Deliver();
            }
        }

        /// <summary>Closes the open batch, if it has updates. The caller holds the lock.</summary>
        private void CloseBatch()
        {
            if (_state.Pending.Count == 0)
            {
                return;
            }

            _closed.Enqueue(_state.Pending);
            _state = _state with { Pending = [], Batch = _state.Batch + 1 };
        }

        /// <summary>Delivers the closed batches in order, and then the end. The caller holds the lock.
        /// A call made while the observer is receiving a batch leaves the work to the delivery already running.</summary>
        private void Deliver()
        {
            if (Interlocked.Exchange(ref _delivering, 1) == 1)
            {
                return;
            }

            try
            {
                while (_closed.Count > 0)
                {
                    observer.OnNext(_closed.Dequeue());
                }

                var end = _state.End;
                _state = _state with { End = null };
                end?.Invoke();
            }
            finally
            {
                _ = Interlocked.Exchange(ref _delivering, 0);
            }
        }

        /// <summary>The values that change while the object is in use.</summary>
        private readonly record struct CollectorState
        {
            /// <summary>Gets the updates of the open batch.</summary>
            public List<ReactivePlotUpdate> Pending { get; init; }

            /// <summary>Gets the number of batches closed so far. A window only ends the batch that it was opened for.</summary>
            public long Batch { get; init; }

            /// <summary>Gets the action that tells the observer how the source ended, until it has been told.</summary>
            public Action? End { get; init; }

            /// <summary>Gets a value indicating whether the source has ended or the subscription was disposed.</summary>
            public bool Stopped { get; init; }
        }

        /// <summary>The window of one batch.</summary>
        /// <param name="collector">The collector that opened the window.</param>
        /// <param name="batch">The batch that the window was opened for.</param>
        private sealed class BatchWindow(Collector collector, long batch)
        {
            /// <summary>Ends the window.</summary>
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public void Close() => collector.CloseWindow(batch);
        }
    }
}
