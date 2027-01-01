// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;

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

/// <summary>Groups plot updates by count. A batch takes memory only for the updates it holds, so any size can be asked for.</summary>
/// <param name="source">The updates to group.</param>
/// <param name="size">The number of updates that completes a batch.</param>
[DebuggerDisplay("CountedPlotUpdateBatches: {_size}")]
internal sealed class CountedPlotUpdateBatches(IObservable<ReactivePlotUpdate> source, int size) : IObservable<IList<ReactivePlotUpdate>>
{
    /// <summary>The updates to group.</summary>
    private readonly IObservable<ReactivePlotUpdate> _source = source;

    /// <summary>The number of updates that completes a batch.</summary>
    private readonly int _size = size;

    /// <inheritdoc/>
    public IDisposable Subscribe(IObserver<IList<ReactivePlotUpdate>> observer)
    {
        ArgumentExceptionHelper.ThrowIfNull(observer);
        return _source.Subscribe(new Collector(observer, _size));
    }

    /// <summary>Collects the updates of one subscription.</summary>
    /// <param name="observer">The observer that receives the batches.</param>
    /// <param name="size">The number of updates that completes a batch.</param>
    [DebuggerDisplay("Collector: {_pending.Count} waiting")]
    private sealed class Collector(IObserver<IList<ReactivePlotUpdate>> observer, int size) : IObserver<ReactivePlotUpdate>
    {
        /// <summary>The updates of the batch that is not yet full.</summary>
        private List<ReactivePlotUpdate> _pending = [];

        /// <inheritdoc/>
        public void OnNext(ReactivePlotUpdate value)
        {
            _pending.Add(value);
            if (_pending.Count < size)
            {
                return;
            }

            Deliver();
        }

        /// <inheritdoc/>
        public void OnError(Exception error)
        {
            // Updates that arrived before the error are still the source's data.
            Deliver();
            observer.OnError(error);
        }

        /// <inheritdoc/>
        public void OnCompleted()
        {
            Deliver();
            observer.OnCompleted();
        }

        /// <summary>Delivers the collected updates, if there are any.</summary>
        private void Deliver()
        {
            if (_pending.Count == 0)
            {
                return;
            }

            var batch = _pending;

            // The next batch is usually as long as this one.
            _pending = [with(capacity: batch.Count)];
            observer.OnNext(batch);
        }
    }
}
