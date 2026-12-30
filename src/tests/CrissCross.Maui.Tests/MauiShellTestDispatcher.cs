// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Dispatching;

namespace CrissCross.Maui.Tests;

/// <summary>Runs dispatched MAUI work at once on the calling thread, so shell navigation needs no UI thread.</summary>
[System.Diagnostics.DebuggerDisplay("MauiShellTestDispatcher")]
public sealed class MauiShellTestDispatcher : IDispatcher, IDispatcherProvider
{
    /// <inheritdoc/>
    public bool IsDispatchRequired => false;

    /// <inheritdoc/>
    public IDispatcher GetForCurrentThread() => this;

    /// <inheritdoc/>
    public bool Dispatch(Action action)
    {
        ArgumentNullException.ThrowIfNull(action);
        action();
        return true;
    }

    /// <inheritdoc/>
    public bool DispatchDelayed(TimeSpan delay, Action action) => throw new NotSupportedException("No shell test needs delayed work.");

    /// <inheritdoc/>
    public IDispatcherTimer CreateTimer() => throw new NotSupportedException("No shell test needs a timer.");
}
