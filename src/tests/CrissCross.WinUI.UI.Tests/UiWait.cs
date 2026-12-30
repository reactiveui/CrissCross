// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Waits on the application thread for something a control reports, with a time limit.</summary>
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
            return false;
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
        void Changed(DependencyObject sender, DependencyProperty property)
        {
            if (condition())
            {
                _ = held.TrySetResult(true);
            }
        }

        var tokens = new long[properties.Length];
        for (var i = 0; i < properties.Length; i++)
        {
            tokens[i] = owner.RegisterPropertyChangedCallback(properties[i], Changed);
        }

        try
        {
            if (condition())
            {
                return true;
            }

            return await Within(held.Task);
        }
        finally
        {
            for (var i = 0; i < properties.Length; i++)
            {
                owner.UnregisterPropertyChangedCallback(properties[i], tokens[i]);
            }
        }
    }
}
