// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;

namespace CrissCross.WinUI.UI.Benchmarks;

/// <summary>Runs work on the one WinUI thread of the process.</summary>
internal static class UiThread
{
    /// <summary>The longest that one piece of work may take.</summary>
    private static readonly TimeSpan Limit = TimeSpan.FromMinutes(1);

    /// <summary>The queue of the UI thread, which starts on first use.</summary>
    private static readonly Lazy<Task<DispatcherQueue>> Queue = new(Start);

    /// <summary>Runs work on the UI thread.</summary>
    /// <param name="work">The work.</param>
    /// <returns>A task that completes after the work.</returns>
    /// <exception cref="InvalidOperationException">The dispatcher rejected the work.</exception>
    internal static async Task Run(Action work)
    {
        var queue = await Queue.Value;
        var completed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        if (!queue.TryEnqueue(() =>
        {
            // An error that leaves a dispatcher callback ends the process, so it goes to the caller instead.
            try
            {
                work();
                completed.SetResult();
            }
            catch (Exception error)
            {
                completed.SetException(error);
            }
        }))
        {
            throw new InvalidOperationException("The WinUI dispatcher rejected the work.");
        }

        await completed.Task.WaitAsync(Limit);
    }

    /// <summary>Starts the application on its own thread.</summary>
    /// <returns>A task that supplies the queue of the thread.</returns>
    private static Task<DispatcherQueue> Start()
    {
        var ready = new TaskCompletionSource<DispatcherQueue>(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            WinRT.ComWrappersSupport.InitializeComWrappers();
            Application.Start(arguments =>
            {
                // An error that leaves this callback ends the process without a message.
                try
                {
                    var queue = DispatcherQueue.GetForCurrentThread();
                    SynchronizationContext.SetSynchronizationContext(new DispatcherQueueSynchronizationContext(queue));
                    _ = new BenchmarkApplication(error =>
                    {
                        if (error is not null)
                        {
                            _ = ready.TrySetException(error);
                            return;
                        }

                        _ = ready.TrySetResult(queue);
                    })
                    {
                        // The application stays open with no window, so it also runs where windows cannot be shown.
                        DispatcherShutdownMode = DispatcherShutdownMode.OnExplicitShutdown,
                    };
                }
                catch (Exception error)
                {
                    _ = ready.TrySetException(error);
                }
            });
        }) { IsBackground = true };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        return ready.Task.WaitAsync(Limit);
    }
}
