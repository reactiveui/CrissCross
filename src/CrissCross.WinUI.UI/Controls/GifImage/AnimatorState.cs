// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="Animator"/> that change.</summary>
internal readonly record struct AnimatorState
{
    /// <summary>Gets the last requested drawing step. Each step waits for the one before it.</summary>
    internal Task LastRender { get; init; }

    /// <summary>Gets the zero-based number of the frame that the running drawing step draws.</summary>
    internal int PendingFrame { get; init; }

    /// <summary>Gets the source that stops the active playback loop, or null if none runs.</summary>
    internal CancellationTokenSource? Playback { get; init; }

    /// <summary>Gets a value indicating whether the animator has been disposed.</summary>
    internal bool IsDisposed { get; init; }

    /// <summary>Gets a value indicating whether a playback run has started and was not rewound since.</summary>
    internal bool IsStarted { get; init; }
}
