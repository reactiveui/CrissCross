// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>A tracked object with plain properties and events.</summary>
[DebuggerDisplay("TrackedModel: {Width}")]
public class TrackedModel
{
    /// <summary>Raised to save the settings.</summary>
    public event EventHandler? Changed;

    /// <summary>Raised to stop tracking.</summary>
    public event EventHandler? Closed;

    /// <summary>Gets or sets a number.</summary>
    public int Width { get; set; }

    /// <summary>Gets or sets a text.</summary>
    public string? Title { get; set; }

    /// <summary>Gets or sets an optional number.</summary>
    public int? Limit { get; set; }

    /// <summary>Gets the number of subscribers to the save event.</summary>
    internal int ChangedSubscribers => Changed?.GetInvocationList().Length ?? 0;

    /// <summary>Runs an action each time <see cref="Changed"/> is raised.</summary>
    /// <param name="model">The model.</param>
    /// <param name="action">The action.</param>
    /// <returns>Stops running it.</returns>
    internal static IDisposable OnChanged(TrackedModel model, Action action)
    {
        EventHandler handler = (_, _) => action();
        model.Changed += handler;
        return new Removal(() => model.Changed -= handler);
    }

    /// <summary>Runs an action each time <see cref="Closed"/> is raised.</summary>
    /// <param name="model">The model.</param>
    /// <param name="action">The action.</param>
    /// <returns>Stops running it.</returns>
    internal static IDisposable OnClosed(TrackedModel model, Action action)
    {
        EventHandler handler = (_, _) => action();
        model.Closed += handler;
        return new Removal(() => model.Closed -= handler);
    }

    /// <summary>Raises <see cref="Changed"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void RaiseChanged() => Changed?.Invoke(this, EventArgs.Empty);

    /// <summary>Raises <see cref="Closed"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void RaiseClosed() => Closed?.Invoke(this, EventArgs.Empty);

    /// <summary>Runs an action once, when disposed.</summary>
    /// <param name="remove">The action.</param>
    private sealed class Removal(Action remove) : IDisposable
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Dispose() => remove();
    }
}
