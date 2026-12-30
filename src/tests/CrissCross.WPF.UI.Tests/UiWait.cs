// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using System.Windows;
using System.Windows.Threading;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Waits on the dispatcher for something a control reports, with a time limit.</summary>
internal static class UiWait
{
    /// <summary>The longest wait for a report.</summary>
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(10);

    /// <summary>Waits for a signal.</summary>
    /// <param name="signal">The task that completes when the report arrives.</param>
    /// <returns>True when it arrived in time.</returns>
    internal static async Task<bool> Within(Task signal)
    {
        try
        {
            await signal.WaitAsync(Limit);
            return true;
        }
        catch (TimeoutException)
        {
            // The limit is wall clock time, which also runs out while other tests hold the UI thread. A report that is
            // already queued behind them runs before the thread is idle, so it is given that chance.
            await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
            return signal.IsCompletedSuccessfully;
        }
    }

    /// <summary>Waits until a condition on dependency properties holds, checking each time one of them changes.</summary>
    /// <param name="owner">The object that owns the properties.</param>
    /// <param name="condition">The condition.</param>
    /// <param name="properties">The properties the condition reads.</param>
    /// <returns>True when the condition held in time.</returns>
    internal static async Task<bool> Until(DependencyObject owner, Func<bool> condition, params DependencyProperty[] properties)
    {
        TaskCompletionSource<bool> held = new(TaskCreationOptions.RunContinuationsAsynchronously);
        EventHandler changed = (_, _) =>
        {
            if (!condition())
            {
                return;
            }

            _ = held.TrySetResult(true);
        };

        foreach (var property in properties)
        {
            DependencyPropertyDescriptor.FromProperty(property, owner.GetType()).AddValueChanged(owner, changed);
        }

        try
        {
            changed(owner, EventArgs.Empty);
            return await Within(held.Task);
        }
        finally
        {
            foreach (var property in properties)
            {
                DependencyPropertyDescriptor.FromProperty(property, owner.GetType()).RemoveValueChanged(owner, changed);
            }
        }
    }
}
