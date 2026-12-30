// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.Web.WebView2.Core;
#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>Waits, with a limit, for native WinUI conditions.</summary>
internal static class NativeWait
{
    /// <summary>The longest wait for a native event.</summary>
    internal static readonly TimeSpan Timeout = TimeSpan.FromMinutes(2);

    /// <summary>The delay between condition checks.</summary>
    private static readonly TimeSpan Interval = TimeSpan.FromMilliseconds(20);

    /// <summary>Puts an element in a hidden window and waits for it to load.</summary>
    /// <param name="element">The element.</param>
    /// <returns>The window that holds the element.</returns>
    internal static async Task<Window> Load(FrameworkElement element)
    {
        var loaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        element.Loaded += (sender, args) => loaded.TrySetResult();
        var window = new Window { Content = element };
        window.Activate();
        window.AppWindow.Hide();
        await loaded.Task.WaitAsync(Timeout);
        return window;
    }

    /// <summary>Takes an element out of its window and waits for it to unload.</summary>
    /// <param name="window">The window holding the element.</param>
    /// <param name="element">The element.</param>
    /// <returns>The asynchronous wait.</returns>
    internal static async Task Unload(Window window, FrameworkElement element)
    {
        var unloaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        element.Unloaded += (sender, args) => unloaded.TrySetResult();
        window.Content = null;
        await unloaded.Task.WaitAsync(Timeout);
    }

    /// <summary>Waits until a condition holds.</summary>
    /// <param name="condition">The condition.</param>
    /// <returns>The asynchronous wait.</returns>
    internal static async Task Until(Func<bool> condition)
    {
        using var limit = new CancellationTokenSource(Timeout);
        using var timer = new PeriodicTimer(Interval);
        while (!condition())
        {
            _ = await timer.WaitForNextTickAsync(limit.Token);
        }
    }

    /// <summary>Waits until the work already queued on the application thread has run.</summary>
    /// <returns>The asynchronous wait.</returns>
    internal static async Task QueuedWork()
    {
        var reached = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _ = DispatcherQueue.GetForCurrentThread().TryEnqueue(DispatcherQueuePriority.Low, () => reached.TrySetResult());
        await reached.Task.WaitAsync(Timeout);
    }

    /// <summary>
    /// Creates a supplied browser environment with its own user data folder. A browser refuses to start, without
    /// raising an error to the caller, when the folder it shares with a running browser was opened with other options,
    /// and the environment a WinUI control creates for itself differs from this one.
    /// </summary>
    /// <returns>The environment.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static Task<CoreWebView2Environment> CreateEnvironment() =>
        CoreWebView2Environment
            .CreateWithOptionsAsync(string.Empty, System.IO.Path.Combine(AppContext.BaseDirectory, "SuppliedEnvironment"), new())
            .AsTask()
            .WaitAsync(Timeout);
}
