// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using BenchmarkDotNet.Attributes;

namespace CrissCross.WPF.Benchmarks;

/// <summary>Measures creating and renaming the WPF hosts other than the routed view host.</summary>
/// <remarks>Each invocation repeats the work, so that the cost of reaching the window thread is shared out.</remarks>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("NavigationHostLifetimeBenchmark")]
public class NavigationHostLifetimeBenchmark : IDisposable
{
    /// <summary>The number of times each invocation repeats its work.</summary>
    private const int Repeats = 100;

    /// <summary>The thread the controls live on.</summary>
    private UiStaThread _thread = null!;

    /// <summary>The window whose host name changes.</summary>
    private NavigationWindow _window = null!;

    /// <summary>Starts the thread and creates the window.</summary>
    /// <returns>A task that completes when the window is ready.</returns>
    [GlobalSetup]
    public async Task Setup()
    {
        _thread = await UiStaThread.StartAsync();
        _window = _thread.Run(static () => new NavigationWindow());
    }

    /// <summary>Closes the window and stops the thread.</summary>
    [GlobalCleanup]
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Renames the navigation host of a window.</summary>
    /// <returns>The name.</returns>
    [Benchmark(OperationsPerInvoke = Repeats)]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public string? RenameHost() =>
        _thread.Run(() =>
        {
            for (var index = 0; index < Repeats; index++)
            {
                _window.HostName = (index & 1) == 0 ? "benchmark-first" : "benchmark-second";
            }

            return _window.HostName;
        });

    /// <summary>Creates a navigation window and closes it.</summary>
    /// <returns>The number created.</returns>
    [Benchmark(OperationsPerInvoke = Repeats)]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public int Window() =>
        _thread.Run(static () =>
        {
            for (var index = 0; index < Repeats; index++)
            {
                new NavigationWindow().Close();
            }

            return Repeats;
        });

    /// <summary>Creates a host for another window and closes it.</summary>
    /// <returns>The number created.</returns>
    [Benchmark(OperationsPerInvoke = Repeats)]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public int HostedWindow() =>
        _thread.Run(static () =>
        {
            for (var index = 0; index < Repeats; index++)
            {
                using var host = new WindowHost<Window>("BenchmarkWindow", new Window());
                host.Close();

                // WPF gives the native window class back in a queued callback. Without a turn of the queue, Windows runs out of them.
                Dispatcher.CurrentDispatcher.Invoke(static () => { }, DispatcherPriority.Background);
            }

            return Repeats;
        });

    /// <summary>Creates a navigation web view and releases it.</summary>
    /// <returns>The number created.</returns>
    [Benchmark(OperationsPerInvoke = Repeats)]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public int NavigationWebView() =>
        _thread.Run(static () =>
        {
            for (var index = 0; index < Repeats; index++)
            {
                using var view = new NavigationWebView();
            }

            return Repeats;
        });

    /// <summary>Creates a web view control and releases it.</summary>
    /// <returns>The number created.</returns>
    [Benchmark(OperationsPerInvoke = Repeats)]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public int WebView() =>
        _thread.Run(static () =>
        {
            for (var index = 0; index < Repeats; index++)
            {
                using var view = new WebView2Wpf();
            }

            return Repeats;
        });

    /// <summary>Closes the window and stops the thread.</summary>
    /// <param name="disposing">Whether to release managed resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing)
        {
            return;
        }

        _ = _thread.Run(() =>
        {
            _window.Close();
            return true;
        });
        _thread.Dispose();
    }
}
