// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Settings without attributes.</summary>
[System.Diagnostics.DebuggerDisplay("TestPlainSettings: {Width}")]
public sealed class TestPlainSettings
{
    /// <summary>Reports a change.</summary>
    public event EventHandler? Changed;

    /// <summary>Reports the end.</summary>
    public event EventHandler? Closed;

    /// <summary>Gets or sets a width.</summary>
    public double Width { get; set; }

    /// <summary>Gets or sets a count.</summary>
    public int Count { get; set; }

    /// <summary>Listens to the change event of an object.</summary>
    /// <param name="settings">The object.</param>
    /// <param name="action">What to run on a change.</param>
    /// <returns>The subscription.</returns>
    internal static IDisposable SubscribeChanged(TestPlainSettings settings, Action action)
    {
        EventHandler handler = (_, _) => action();
        settings.Changed += handler;
        return new Subscription(() => settings.Changed -= handler);
    }

    /// <summary>Listens to the close event of an object.</summary>
    /// <param name="settings">The object.</param>
    /// <param name="action">What to run on closing.</param>
    /// <returns>The subscription.</returns>
    internal static IDisposable SubscribeClosed(TestPlainSettings settings, Action action)
    {
        EventHandler handler = (_, _) => action();
        settings.Closed += handler;
        return new Subscription(() => settings.Closed -= handler);
    }

    /// <summary>Reports a change.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Change() => Changed?.Invoke(this, EventArgs.Empty);

    /// <summary>Reports the end.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Close() => Closed?.Invoke(this, EventArgs.Empty);

    /// <summary>Ends a subscription.</summary>
    /// <param name="end">What ends it.</param>
    private sealed class Subscription(Action end) : IDisposable
    {
        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Dispose() => end();
    }
}
