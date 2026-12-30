// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using ReactiveUI.Primitives.Disposables;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>An object whose settings are tracked through delegates, with no tracking attributes.</summary>
[System.Diagnostics.DebuggerDisplay("SettingsSubject: {Count}")]
internal sealed class SettingsSubject
{
    /// <summary>Runs when the settings change.</summary>
    private Action? _changed;

    /// <summary>Runs when the tracking ends.</summary>
    private Action? _closed;

    /// <summary>Gets or sets a number.</summary>
    internal int Count { get; set; }

    /// <summary>Gets or sets a text.</summary>
    internal string? Title { get; set; }

    /// <summary>Gets or sets a value of the application's own type.</summary>
    internal SubjectLayout? Layout { get; set; }

    /// <summary>Gets the number of subscriptions.</summary>
    internal int HandlerCount => (_changed?.GetInvocationList().Length ?? 0) + (_closed?.GetInvocationList().Length ?? 0);

    /// <summary>Subscribes to the change event.</summary>
    /// <param name="target">The object.</param>
    /// <param name="action">Runs on each change.</param>
    /// <returns>What ends the subscription.</returns>
    internal static IDisposable SubscribeChanged(SettingsSubject target, Action action)
    {
        target._changed += action;
        return Scope.Create(new TargetAndAction(target, action), static state => state.Target._changed -= state.Action);
    }

    /// <summary>Subscribes to the end event.</summary>
    /// <param name="target">The object.</param>
    /// <param name="action">Runs at the end.</param>
    /// <returns>What ends the subscription.</returns>
    internal static IDisposable SubscribeClosed(SettingsSubject target, Action action)
    {
        target._closed += action;
        return Scope.Create(new TargetAndAction(target, action), static state => state.Target._closed -= state.Action);
    }

    /// <summary>Reports a change.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Change() => _changed?.Invoke();

    /// <summary>Reports the end.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Close() => _closed?.Invoke();
}
