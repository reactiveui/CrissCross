// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Provides a manually pumped scheduler for deterministic binder tests.</summary>
[System.Diagnostics.DebuggerDisplay("ManualPumpScheduler: {Now}")]
public sealed class ManualPumpScheduler : IScheduler
{
#if REACTIVELIST_REACTIVE
    /// <summary>Stores queued work items.</summary>
    private readonly System.Collections.Concurrent.ConcurrentQueue<Action> _actions = new();
#else
    /// <summary>Stores queued work items.</summary>
    private readonly System.Collections.Concurrent.ConcurrentQueue<IWorkItem> _actions = new();
#endif

    /// <summary>Gets or sets a value indicating whether work runs as it arrives instead of waiting to be pumped.</summary>
    public bool RunsAtOnce { get; set; }

    /// <inheritdoc />
    public DateTimeOffset Now { get; } = TimeProvider.System.GetUtcNow();

#if REACTIVELIST_REACTIVE
    /// <inheritdoc />
    public IDisposable Schedule<TState>(
        TState state,
        Func<IScheduler, TState, IDisposable> action)
    {
        if (RunsAtOnce)
        {
            return action(this, state);
        }

        _actions.Enqueue(() => _ = action(this, state));
        return System.Reactive.Disposables.Disposable.Empty;
    }

    /// <inheritdoc />
    public IDisposable Schedule<TState>(
        TState state,
        TimeSpan dueTime,
        Func<IScheduler, TState, IDisposable> action) =>
        Schedule(state, action);

    /// <inheritdoc />
    public IDisposable Schedule<TState>(
        TState state,
        DateTimeOffset dueTime,
        Func<IScheduler, TState, IDisposable> action) =>
        Schedule(state, dueTime - Now, action);
#else
    /// <summary>Gets the last scheduled timestamp.</summary>
    public long Timestamp { get; private set; }

    /// <inheritdoc />
    public void Schedule(IWorkItem item)
    {
        if (RunsAtOnce)
        {
            item.Execute();
            return;
        }

        _actions.Enqueue(item);
    }

    /// <inheritdoc />
    public void Schedule(IWorkItem item, long dueTimestamp)
    {
        Timestamp = dueTimestamp;
        Schedule(item);
    }
#endif

    /// <summary>Runs the oldest queued work item, if there is one.</summary>
    internal void RunNext()
    {
        if (!_actions.TryDequeue(out var action))
        {
            return;
        }

#if REACTIVELIST_REACTIVE
        action();
#else
        action.Execute();
#endif
    }

    /// <summary>Drops the queued work items.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Clear() => _actions.Clear();

    /// <summary>Runs all queued work items.</summary>
    internal void RunAll()
    {
        while (_actions.TryDequeue(out var action))
        {
#if REACTIVELIST_REACTIVE
            action();
#else
            action.Execute();
#endif
        }
    }
}
