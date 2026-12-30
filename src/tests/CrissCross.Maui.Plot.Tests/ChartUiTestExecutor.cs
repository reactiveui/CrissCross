// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.TestExecutors;
using Microsoft.Maui.Dispatching;
using TUnit.Core.Interfaces;
#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif

namespace CrissCross.Maui.Plot.Tests;

/// <summary>
/// Installs a MAUI dispatcher provider that queues work until the test drains it, a synchronization context that posts
/// to that queue, and reactive schedulers that run work at once. Each test starts with a queue of its own.
/// Tests that run at the same time share the provider and schedulers, and the last to finish puts the previous ones
/// back.
/// </summary>
public sealed class ChartUiTestExecutor : ITestExecutor
{
    /// <summary>How often the queue is drained for a test that has to wait.</summary>
    private static readonly TimeSpan DrainInterval = TimeSpan.FromMilliseconds(5);

    /// <summary>The longest a test may wait for queued work.</summary>
    private static readonly TimeSpan TestLimit = TimeSpan.FromMinutes(5);

    /// <summary>The dispatcher provider the running tests share.</summary>
    private static readonly SharedInstallation _provider = new(static () =>
    {
        var previous = DispatcherProvider.Current;
        _ = DispatcherProvider.SetCurrent(new PlotTestApp.TestDispatcherProvider());
        return () => DispatcherProvider.SetCurrent(previous);
    });

    /// <summary>The schedulers the running tests share.</summary>
    private static readonly SharedInstallation _schedulers = new(static () =>
    {
        var previousMain = RxSchedulers.MainThreadScheduler;
        var previousTaskpool = RxSchedulers.TaskpoolScheduler;
        RxSchedulers.MainThreadScheduler = ImmediateScheduler.Instance;
        RxSchedulers.TaskpoolScheduler = ImmediateScheduler.Instance;
        return () =>
        {
            RxSchedulers.MainThreadScheduler = previousMain;
            RxSchedulers.TaskpoolScheduler = previousTaskpool;
        };
    });

    /// <inheritdoc/>
    public ValueTask ExecuteTest(TestContext context, Func<ValueTask> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        return _provider.Run(() => _schedulers.Run(() => RunQueued(action)));
    }

    /// <summary>Runs a test whose thread has an empty dispatch queue, and drains the queue while it waits.</summary>
    /// <param name="action">The test.</param>
    /// <returns>A task representing the test.</returns>
    private static async ValueTask RunQueued(Func<ValueTask> action)
    {
        var dispatcher = PlotTestApp.TestDispatcherProvider.Renew();
        var previous = SynchronizationContext.Current;
        Task running;
        try
        {
            SynchronizationContext.SetSynchronizationContext(new PlotTestApp.NativeSynchronizationContext(dispatcher));
            running = action().AsTask();
        }
        finally
        {
            SynchronizationContext.SetSynchronizationContext(previous);
        }

        using var limit = new CancellationTokenSource(TestLimit);
        using var timer = new PeriodicTimer(DrainInterval);
        while (!running.IsCompleted)
        {
            dispatcher.Drain();
            _ = await timer.WaitForNextTickAsync(limit.Token).ConfigureAwait(false);
        }

        await running;
    }
}
