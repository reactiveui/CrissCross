// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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

/// <summary>Keeps at most one redraw of a control queued on its UI thread, however often one is asked for.</summary>
internal sealed class PendingRedraw
{
    /// <summary>Redraws the control. Runs on the UI thread.</summary>
    private readonly Action _redraw;

    /// <summary>Queues work on the UI thread, and reports whether the UI thread took it.</summary>
    private readonly Func<Action, bool> _post;

    /// <summary>The queued work, held so that asking for a redraw does not allocate a delegate.</summary>
    private readonly Action _run;

    /// <summary>One while a redraw is queued and has not started.</summary>
    private int _queued;

    /// <summary>Initializes a new instance of the <see cref="PendingRedraw"/> class.</summary>
    /// <param name="redraw">Redraws the control. Runs on the UI thread.</param>
    /// <param name="post">Queues work on the UI thread, and returns false if the UI thread will not run it.</param>
    internal PendingRedraw(Action redraw, Func<Action, bool> post)
    {
        _redraw = redraw;
        _post = post;
        _run = Run;
        Aborted = (_, _) => Abandon();
    }

    /// <summary>Gets a value indicating whether a redraw is queued and has not started.</summary>
    internal bool IsQueued => Volatile.Read(ref _queued) != 0;

    /// <summary>Gets the handler for a dispatcher that drops a queued redraw, held so that queuing one does not allocate it.</summary>
    internal EventHandler Aborted { get; }

    /// <summary>Queues a redraw unless one is already waiting to start. Safe to call from any thread.</summary>
    internal void Request()
    {
        if (Interlocked.Exchange(ref _queued, 1) != 0)
        {
            return;
        }

        var accepted = false;
        try
        {
            accepted = _post(_run);
        }
        finally
        {
            if (!accepted)
            {
                Abandon();
            }
        }
    }

    /// <summary>Forgets a queued redraw that will never run, so that the next request queues one.</summary>
    internal void Abandon() => _ = Interlocked.Exchange(ref _queued, 0);

    /// <summary>Runs the queued redraw.</summary>
    private void Run()
    {
        // Cleared first, so a change made while the control redraws queues a redraw of its own.
        Abandon();
        _redraw();
    }
}
