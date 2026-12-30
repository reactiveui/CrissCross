// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Threading;
using Splat;
using TUnit.Core.Interfaces;
#if REACTIVELIST_REACTIVE
using ReactiveUI.Reactive;
using ReactiveUI.Reactive.Builder;
#else
using ReactiveUI;
using ReactiveUI.Builder;
#endif

namespace CrissCross.WPF.Plot.Tests;

/// <summary>
/// Runs a test on a single threaded apartment of its own, with a dispatcher and its synchronization context, a locator of
/// its own that holds the WPF services, and every reactive scheduler running its work at once. One chart test runs at a
/// time, because the schedulers belong to the process. The dispatcher shuts down and the schedulers come back afterwards.
/// </summary>
public sealed class ChartUiTestExecutor : ITestExecutor
{
    /// <summary>The longest one test may take, so a window that never closes fails the test instead of the run.</summary>
    private static readonly TimeSpan TestLimit = TimeSpan.FromMinutes(5);

    /// <summary>Gives one test at a time the process wide schedulers.</summary>
    private static readonly SemaphoreSlim Turn = new(1, 1);

    /// <inheritdoc/>
    public async ValueTask ExecuteTest(TestContext context, Func<ValueTask> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        await Turn.WaitAsync();
        try
        {
            await await RunOnNewThread(action).WaitAsync(TestLimit);
        }
        finally
        {
            _ = Turn.Release();
        }
    }

    /// <summary>Runs a test on a new single threaded apartment thread.</summary>
    /// <param name="action">The test.</param>
    /// <returns>A task that completes with the finished test, once the state is restored.</returns>
    private static Task<Task> RunOnNewThread(Func<ValueTask> action)
    {
        TaskCompletionSource<Task> completion = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Thread thread = new(() =>
        {
            // The result is handed over only after the schedulers are restored, so that the next test cannot start while
            // this thread still has to change them.
            try
            {
                completion.SetResult(Run(action));
            }
            catch (Exception exception)
            {
                completion.SetException(exception);
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.IsBackground = true;
        thread.Start();
        return completion.Task;
    }

    /// <summary>Processes the dispatcher's work until a test has finished.</summary>
    /// <param name="test">The test.</param>
    private static void PumpUntilDone(Task test)
    {
        if (test.IsCompleted)
        {
            return;
        }

        var frame = new DispatcherFrame();
        _ = test.ContinueWith(static (_, state) => ((DispatcherFrame)state!).Continue = false, frame, TaskScheduler.Default);
        Dispatcher.PushFrame(frame);
    }

    /// <summary>Installs the state, runs the test while pumping the dispatcher, and restores the state.</summary>
    /// <param name="action">The test.</param>
    /// <returns>The finished test.</returns>
    private static Task Run(Func<ValueTask> action)
    {
        var previousMain = RxSchedulers.MainThreadScheduler;
        var previousTaskpool = RxSchedulers.TaskpoolScheduler;
        Task test;
        try
        {
            // An application sets this for its UI thread; a bare test thread has none.
            SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext(Dispatcher.CurrentDispatcher));
            using (var resolver = new ModernDependencyResolver())
            using (resolver.WithResolver())
            {
                _ = resolver.CreateReactiveUIBuilder().WithWpf().WithMainThreadScheduler(ImmediateScheduler.Instance).BuildApp();
                RxSchedulers.MainThreadScheduler = ImmediateScheduler.Instance;
                RxSchedulers.TaskpoolScheduler = ImmediateScheduler.Instance;
                test = action().AsTask();
                PumpUntilDone(test);
            }
        }
        finally
        {
            RxSchedulers.MainThreadScheduler = previousMain;
            RxSchedulers.TaskpoolScheduler = previousTaskpool;
            Dispatcher.CurrentDispatcher.InvokeShutdown();
        }

        return test;
    }
}
