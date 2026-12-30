// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using Microsoft.Maui.Dispatching;

namespace CrissCross.Maui.Benchmarks;

/// <summary>Runs dispatched work at once, so that controls work without a UI platform.</summary>
[System.Diagnostics.DebuggerDisplay("ImmediateDispatcher")]
public sealed class ImmediateDispatcher : IDispatcher, IDispatcherProvider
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
    public bool DispatchDelayed(TimeSpan delay, Action action) => throw new NotSupportedException();

    /// <inheritdoc/>
    public IDispatcherTimer CreateTimer() => throw new NotSupportedException();
}
