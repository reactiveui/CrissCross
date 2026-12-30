// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Concurrent;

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

/// <summary>
/// Makes changes to the lists that controls bind to on the thread that made the chart, in the order they were asked for.
/// A list raises its events on the thread that changes it, and a control only takes them on the UI thread.
/// </summary>
internal sealed class ChartListChanges
{
    /// <summary>The changes that have not been made yet, oldest first.</summary>
    private readonly ConcurrentQueue<Action> _pending = new();

    /// <summary>Reaches the thread that made the chart, or <see langword="null"/> when that thread has no way to take work.</summary>
    private readonly SynchronizationContext? _context = SynchronizationContext.Current;

    /// <summary>The thread that made the chart.</summary>
    private readonly int _thread = Environment.CurrentManagedThreadId;

    /// <summary>
    /// Makes a change now when called on the chart's thread, and hands it to that thread otherwise. The caller never waits,
    /// so it may hold a plot lock.
    /// </summary>
    /// <param name="change">The change to make.</param>
    internal void Run(Action change)
    {
        _pending.Enqueue(change);
        if (_context is null || Environment.CurrentManagedThreadId == _thread)
        {
            MakePending();
            return;
        }

        _context.Post(static state => ((ChartListChanges)state!).MakePending(), this);
    }

    /// <summary>Makes every change that waits.</summary>
    private void MakePending()
    {
        while (_pending.TryDequeue(out var change))
        {
            change();
        }
    }
}
