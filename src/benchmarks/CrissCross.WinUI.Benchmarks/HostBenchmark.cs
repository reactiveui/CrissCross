// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using BenchmarkDotNet.Attributes;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;

namespace CrissCross.WinUI.Benchmarks;

/// <summary>Measures the WinUI navigation hosts on the application thread.</summary>
/// <remarks>Each invocation repeats the work, so that the cost of reaching the application thread is shared out.</remarks>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("HostBenchmark")]
public class HostBenchmark : IDisposable
{
    /// <summary>The number of times each invocation repeats its work.</summary>
    private const int Repeats = 100;

    /// <summary>The longest wait for the application thread.</summary>
    private static readonly TimeSpan _limit = TimeSpan.FromMinutes(1);

    /// <summary>
    /// The dispatcher of the one application. Every benchmark here runs in this process, and a process can start
    /// only one WinUI application.
    /// </summary>
    private static readonly Lazy<Task<DispatcherQueue>> _application = new(Start);

    /// <summary>The application dispatcher.</summary>
    private DispatcherQueue _queue = null!;

    /// <summary>The host that navigates.</summary>
    private ViewModelRoutedViewHost _host = null!;

    /// <summary>The first page.</summary>
    private NavigationResolution _first = null!;

    /// <summary>The second page.</summary>
    private NavigationResolution _second = null!;

    /// <summary>Starts the application and builds the host.</summary>
    /// <returns>A task that completes when the host is ready.</returns>
    [GlobalSetup]
    public async Task Setup()
    {
        _queue = await _application.Value;
        await Run(() =>
        {
            _first = Page();
            _second = Page();
            _host = new() { HostName = "benchmark" };
            _host.Setup();
        });
    }

    /// <summary>Releases the host on the application thread.</summary>
    /// <returns>A task that completes when the host is released.</returns>
    [GlobalCleanup]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Task Cleanup() => Run(Dispose);

    /// <summary>Releases the host. It runs on the application thread.</summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Goes between two pages, starting the history again each time.</summary>
    /// <returns>A task that completes when the pages have been shown.</returns>
    [Benchmark(OperationsPerInvoke = Repeats)]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Task Navigate() =>
        Run(() =>
        {
            for (var index = 0; index < Repeats; index++)
            {
                _host.NavigateAndReset((index & 1) == 0 ? _first : _second);
            }
        });

    /// <summary>Creates a navigation window and releases it.</summary>
    /// <returns>A task that completes when the windows are gone.</returns>
    [Benchmark(OperationsPerInvoke = Repeats)]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Task NavigationWindowLifetime() =>
        Run(static () =>
        {
            for (var index = 0; index < Repeats; index++)
            {
                // Disposing closes the window, and a window must not be closed twice.
                using var window = new NavigationWindow();
            }
        });

    /// <summary>Creates a navigation shell and releases it.</summary>
    /// <returns>A task that completes when the shells are gone.</returns>
    [Benchmark(OperationsPerInvoke = Repeats)]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Task Shell() =>
        Run(static () =>
        {
            for (var index = 0; index < Repeats; index++)
            {
                using var shell = new NavigationShell();
            }
        });

    /// <summary>Creates a navigation web view and releases it.</summary>
    /// <returns>A task that completes when the views are gone.</returns>
    [Benchmark(OperationsPerInvoke = Repeats)]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Task WebView() =>
        Run(static () =>
        {
            for (var index = 0; index < Repeats; index++)
            {
                using var view = new NavigationWebView();
            }
        });

    /// <summary>Releases the host.</summary>
    /// <param name="disposing">Whether to release managed resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing)
        {
            return;
        }

        // The application stays for the next benchmark.
        _host.Dispose();
    }

    /// <summary>Starts the application on its own thread.</summary>
    /// <returns>The dispatcher of the application thread.</returns>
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
        })
        { IsBackground = true };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        return ready.Task.WaitAsync(_limit);
    }

    /// <summary>Creates a resolved page.</summary>
    /// <returns>The resolution.</returns>
    private static NavigationResolution Page()
    {
        var viewModel = new BenchmarkViewModel();
        return new(viewModel, new BenchmarkPage { ViewModel = viewModel }, null, null, NavigationType.New);
    }

    /// <summary>Runs work on the application thread.</summary>
    /// <param name="work">The work.</param>
    /// <returns>A task that completes when the work has run.</returns>
    /// <exception cref="InvalidOperationException">The dispatcher rejected the work.</exception>
    private Task Run(Action work)
    {
        var completed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        return _queue.TryEnqueue(() =>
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
        })
            ? completed.Task.WaitAsync(_limit)
            : throw new InvalidOperationException("The WinUI dispatcher rejected the work.");
    }
}
