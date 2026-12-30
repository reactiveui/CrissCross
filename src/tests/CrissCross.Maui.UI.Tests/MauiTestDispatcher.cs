// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Dispatching;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Provides deterministic dispatch for handler-free MAUI control tests.</summary>
[System.Diagnostics.DebuggerDisplay("MauiTestDispatcher: {IsDispatchRequired}")]
public sealed class MauiTestDispatcher : IDispatcher, IDispatcherProvider
{
    /// <inheritdoc/>
    public bool IsDispatchRequired => false;

    /// <summary>Gets or sets a value indicating whether dispatched work waits in <see cref="Held"/> instead of running at once.</summary>
    internal bool IsHolding { get; set; }

    /// <summary>Gets the dispatched work that waits for a test to run it.</summary>
    internal Queue<Action> Held { get; } = new();

    /// <inheritdoc/>
    public IDispatcher GetForCurrentThread() => this;

    /// <inheritdoc/>
    public bool Dispatch(Action action)
    {
        ArgumentNullException.ThrowIfNull(action);
        if (IsHolding)
        {
            Held.Enqueue(action);
        }
        else
        {
            action();
        }

        return true;
    }

    /// <inheritdoc/>
    public bool DispatchDelayed(TimeSpan delay, Action action) => throw new NotSupportedException("Delayed work requires a timer-specific test dispatcher.");

    /// <inheritdoc/>
    public IDispatcherTimer CreateTimer() => throw new NotSupportedException("Timers require a timer-specific test dispatcher.");
}
