// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Windows;
using System.Windows.Threading;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Closes the modal windows that a test opens, within a time limit.</summary>
internal static class ModalWindows
{
    /// <summary>How often to look for an open window.</summary>
    private static readonly TimeSpan Poll = TimeSpan.FromMilliseconds(20);

    /// <summary>How long a window may stay open.</summary>
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(10);

    /// <summary>Shows a modal window and closes it as soon as it is open.</summary>
    /// <param name="showModal">Shows the window and returns when it closes.</param>
    /// <returns>What the window looked like.</returns>
    /// <exception cref="InvalidOperationException">No window was seen, or it did not close within the time limit.</exception>
    internal static ShownWindow CloseWhenShown(Action showModal)
    {
        ShownWindow? seen = null;
        var timedOut = false;
        var started = Stopwatch.GetTimestamp();
        DispatcherTimer timer = new(DispatcherPriority.Normal) { Interval = Poll };
        timer.Tick += (_, _) =>
        {
            List<Window> open = [];
            foreach (PresentationSource source in PresentationSource.CurrentSources)
            {
                if (source.RootVisual is Window window)
                {
                    open.Add(window);
                }
            }

            foreach (var window in open)
            {
                seen ??= new(window.Title, window.Width, window.Height);
                window.Close();
            }

            if (Stopwatch.GetElapsedTime(started) <= Limit)
            {
                return;
            }

            // Ending the dispatcher ends the modal loop even if the window refuses to close.
            timedOut = true;
            timer.Stop();
            Dispatcher.CurrentDispatcher.InvokeShutdown();
        };
        timer.Start();
        try
        {
            showModal();
        }
        finally
        {
            timer.Stop();
        }

        return !timedOut && seen is { } shown
            ? shown
            : throw new InvalidOperationException("The modal window did not open and close in time.");
    }
}
