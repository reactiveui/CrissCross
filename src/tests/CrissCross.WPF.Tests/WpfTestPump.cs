// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Windows.Threading;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>Runs the current test thread's dispatcher, so that window and browser callbacks can arrive.</summary>
internal static class WpfTestPump
{
    /// <summary>The longest wait for a condition. Starting the browser on a new CI machine takes several seconds.</summary>
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(60);

    /// <summary>How often a condition is checked.</summary>
    private static readonly TimeSpan Poll = TimeSpan.FromMilliseconds(10);

    /// <summary>Processes queued layout, load and callback work.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void Drain() =>
        Dispatcher.CurrentDispatcher.Invoke(static () => { }, DispatcherPriority.ApplicationIdle);

    /// <summary>Processes messages until a condition holds.</summary>
    /// <param name="condition">The condition.</param>
    /// <exception cref="TimeoutException">The condition did not hold within the limit.</exception>
    internal static void Until(Func<bool> condition)
    {
        if (condition())
        {
            return;
        }

        var frame = new DispatcherFrame();
        var started = Stopwatch.GetTimestamp();
        var timer = new DispatcherTimer(DispatcherPriority.Background) { Interval = Poll };
        timer.Tick += (_, _) => frame.Continue = !condition() && Stopwatch.GetElapsedTime(started) < Limit;
        timer.Start();
        Dispatcher.PushFrame(frame);
        timer.Stop();

        if (condition())
        {
            return;
        }

        throw new TimeoutException($"The condition did not hold within {Limit}.");
    }

    /// <summary>Starts an operation on the dispatcher and processes messages until it finishes.</summary>
    /// <typeparam name="T">The result type.</typeparam>
    /// <param name="operation">The operation.</param>
    /// <returns>The result of the operation.</returns>
    internal static T Run<T>(Func<Task<T>> operation)
    {
        var finished = false;
        var result = default(T)!;
        ExceptionDispatchInfo? failure = null;
        _ = Dispatcher.CurrentDispatcher.InvokeAsync(async () =>
        {
            try
            {
                result = await operation();
            }
            catch (Exception exception)
            {
                failure = ExceptionDispatchInfo.Capture(exception);
            }

            finished = true;
        });
        Until(() => finished);
        failure?.Throw();
        return result;
    }

    /// <summary>Starts an operation on the dispatcher and processes messages until it finishes.</summary>
    /// <param name="operation">The operation.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void Run(Func<Task> operation) =>
        _ = Run(async () =>
        {
            await operation();
            return true;
        });
}
