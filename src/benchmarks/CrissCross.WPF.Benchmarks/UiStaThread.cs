// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace CrissCross.WPF.Benchmarks;

/// <summary>A single threaded apartment with a dispatcher, which WPF controls have to be made and used on.</summary>
[System.Diagnostics.DebuggerDisplay("UiStaThread: {_dispatcher}")]
internal sealed class UiStaThread : IDisposable
{
    /// <summary>The longest wait for the thread to start.</summary>
    private static readonly TimeSpan StartLimit = TimeSpan.FromMinutes(1);

    /// <summary>The dispatcher of the thread.</summary>
    private readonly Dispatcher _dispatcher;

    /// <summary>Initializes a new instance of the <see cref="UiStaThread"/> class.</summary>
    /// <param name="dispatcher">The dispatcher of the thread.</param>
    private UiStaThread(Dispatcher dispatcher) => _dispatcher = dispatcher;

    /// <summary>Stops the dispatcher.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void Dispose() => _dispatcher.InvokeShutdown();

    /// <summary>Starts a thread and waits for its dispatcher.</summary>
    /// <returns>The thread.</returns>
    internal static async Task<UiStaThread> StartAsync()
    {
        TaskCompletionSource<Dispatcher> started = new(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            started.SetResult(Dispatcher.CurrentDispatcher);
            Dispatcher.Run();
        })
        { IsBackground = true };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        return new(await started.Task.WaitAsync(StartLimit));
    }

    /// <summary>Runs work on the thread.</summary>
    /// <typeparam name="T">The type of the result.</typeparam>
    /// <param name="work">The work.</param>
    /// <returns>The result.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal T Run<T>(Func<T> work) => _dispatcher.Invoke(work);

    /// <summary>Runs work that gives nothing back on the thread.</summary>
    /// <param name="work">The work.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal void Run(Action work) => _dispatcher.Invoke(work);
}
