// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>The values of a <see cref="MessageBoxAsync"/> that change.</summary>
internal readonly record struct MessageBoxAsyncState
{
    /// <summary>Gets the task that completes when the last queued message is closed.</summary>
    internal Task Queue { get; init; }

    /// <summary>Gets the source that receives the answer to the standard message on screen.</summary>
    internal TaskCompletionSource<MessageBoxResult>? StandardResult { get; init; }

    /// <summary>Gets the source that receives the answer to the custom message on screen.</summary>
    internal TaskCompletionSource<CustomMessageBoxResult>? CustomResult { get; init; }

    /// <summary>Gets the template part that covers the window.</summary>
    internal UIElement? Overlay { get; init; }

    /// <summary>Gets the template part with the message.</summary>
    internal UIElement? Message { get; init; }
}
