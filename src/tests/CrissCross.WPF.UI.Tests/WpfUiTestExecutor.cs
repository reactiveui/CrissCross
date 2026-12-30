// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Threading;
using TUnit.Core.Interfaces;
#if REACTIVELIST_REACTIVE
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>
/// Runs a test on the one WPF UI thread of the process, one test at a time, with the application instance and the page
/// registrations in place. The main thread scheduler and the registrations are put back as they were afterwards.
/// </summary>
/// <remarks>WPF allows one <see cref="Application"/> per process, so its thread and the application outlive each test.</remarks>
public sealed partial class WpfUiTestExecutor : ITestExecutor
{
    /// <summary>The longest the UI thread may take to end after its dispatcher shut down.</summary>
    private static readonly TimeSpan ThreadExitLimit = TimeSpan.FromSeconds(30);

    /// <summary>How often the UI thread is checked for having ended.</summary>
    private static readonly TimeSpan ThreadExitPoll = TimeSpan.FromMilliseconds(10);

    /// <summary>Completes with the dispatcher once its thread runs.</summary>
    private static readonly TaskCompletionSource<Dispatcher> Started = new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>Completes when the dispatcher thread leaves its message loop.</summary>
    private static readonly TaskCompletionSource<bool> Stopped = new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>The UI thread, started on first use.</summary>
    private static readonly Lazy<Task<Dispatcher>> Startup = new(StartThread);

    /// <summary>Gives one test at a time the UI thread, so a test never runs inside another one's message pump.</summary>
    private static readonly SemaphoreSlim Turn = new(1, 1);

    /// <inheritdoc/>
    public async ValueTask ExecuteTest(TestContext context, Func<ValueTask> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        var dispatcher = await Startup.Value;
        await Turn.WaitAsync();
        try
        {
            var running = await UntilStopped(dispatcher.InvokeAsync(() => RunWithStateAsync(action)).Task);
            _ = await UntilStopped(AsResult(running));
        }
        finally
        {
            _ = Turn.Release();
        }
    }

    /// <summary>Shuts the application and its thread down, if they were ever started.</summary>
    /// <returns>A task that completes once the thread has ended.</returns>
    internal static async Task ShutdownAsync()
    {
        if (!Startup.IsValueCreated)
        {
            return;
        }

        var dispatcher = await Startup.Value;
        await dispatcher.InvokeAsync(static () => Application.Current?.Shutdown()).Task;
        dispatcher.BeginInvokeShutdown(DispatcherPriority.ApplicationIdle);
        _ = await Stopped.Task;

        // The signal comes from the thread while it still runs. A process that ends then can have Windows call into WPF on a
        // thread the runtime has already taken apart, so wait for the thread itself to end.
        using var limit = new CancellationTokenSource(ThreadExitLimit);
        using var poll = new PeriodicTimer(ThreadExitPoll);
        while (dispatcher.Thread.IsAlive)
        {
            _ = await poll.WaitForNextTickAsync(limit.Token);
        }
    }

    /// <summary>Runs a test on the UI thread with the ambient state installed, and restores it.</summary>
    /// <param name="action">The test.</param>
    /// <returns>A task that completes with the test.</returns>
    private static async Task RunWithStateAsync(Func<ValueTask> action)
    {
        if (Application.Current is null)
        {
            _ = CreateApplication();
        }

        var previousScheduler = RxSchedulers.MainThreadScheduler;
        var registrations = TestPageRegistrations.Register();
        try
        {
            await action();
        }
        finally
        {
            TestPageRegistrations.Unregister(registrations);
            RxSchedulers.MainThreadScheduler = previousScheduler;
        }
    }

    /// <summary>Gives a completed task a result, so it can be awaited beside the thread ending.</summary>
    /// <param name="task">The task.</param>
    /// <returns>True once the task has succeeded.</returns>
    private static async Task<bool> AsResult(Task task)
    {
        await task;
        return true;
    }

    /// <summary>Awaits work on the UI thread, failing instead of waiting for ever when the thread ends first.</summary>
    /// <typeparam name="TResult">The result.</typeparam>
    /// <param name="work">The work.</param>
    /// <returns>The result of the work.</returns>
    /// <exception cref="InvalidOperationException">The UI thread ended first.</exception>
    private static async Task<TResult> UntilStopped<TResult>(Task<TResult> work)
    {
        var completed = await Task.WhenAny(work, Stopped.Task);
        if (ReferenceEquals(completed, Stopped.Task))
        {
            _ = await Stopped.Task;
            throw new InvalidOperationException("The WPF dispatcher stopped before the test action completed.");
        }

        return await work;
    }

    /// <summary>Starts the UI thread.</summary>
    /// <returns>A task that completes with its dispatcher.</returns>
    private static Task<Dispatcher> StartThread()
    {
        var thread = new Thread(RunMessageLoop) { IsBackground = true, Name = "CrissCross WPF test UI thread" };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        return Started.Task;
    }

    /// <summary>Runs the message loop of the UI thread.</summary>
    private static void RunMessageLoop()
    {
        try
        {
            Started.SetResult(Dispatcher.CurrentDispatcher);
            Dispatcher.Run();
        }
        catch (Exception exception)
        {
            _ = Started.TrySetException(exception);
            _ = Stopped.TrySetException(exception);
        }
        finally
        {
            _ = Stopped.TrySetResult(true);
        }
    }
}
