// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Headless;
using Avalonia.Threading;
using ReactiveUI.Avalonia;

namespace CrissCross.Avalonia.UI.Benchmarks;

/// <summary>Owns the one thread that runs the headless platform, so that benchmarks in one process share it.</summary>
internal static class HeadlessUi
{
    /// <summary>Completes when the platform is ready.</summary>
    private static readonly Lazy<Task> Started = new(Start);

    /// <summary>Runs work on the platform thread, starting it first.</summary>
    /// <param name="action">The work.</param>
    /// <returns>A task that completes when the work is done.</returns>
    internal static async Task RunAsync(Action action)
    {
        await Started.Value.ConfigureAwait(false);
        await Dispatcher.UIThread.InvokeAsync(action);
    }

    /// <summary>
    /// Starts the platform thread. It draws with Skia and the Inter font, because the headless platform's own font has
    /// almost no glyphs: every character would be looked for in other fonts, which no application does.
    /// </summary>
    /// <returns>A task that completes when the platform is ready.</returns>
    private static Task Start()
    {
        var ready = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            _ = AppBuilder.Configure<BenchmarkApp>()
                .UseHeadless(new() { UseHeadlessDrawing = false })
                .UseSkia()
                .UseReactiveUI(static _ => { })
                .WithInterFont()
                .SetupWithoutStarting();
            ready.SetResult();
            Dispatcher.UIThread.MainLoop(CancellationToken.None);
        })
        { IsBackground = true, Name = "Headless platform" };
        thread.Start();
        return ready.Task;
    }
}
