// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="FluentNavigationWindow"/> that change.</summary>
internal readonly record struct FluentNavigationWindowState
{
    /// <summary>Gets a value indicating whether the window is active.</summary>
    internal bool IsActive { get; init; }

    /// <summary>Gets a value indicating whether the window is closed.</summary>
    internal bool Closed { get; init; }

    /// <summary>Gets a value indicating whether the frame and the streams are released.</summary>
    internal bool Disposed { get; init; }

    /// <summary>Gets a value indicating whether the frame is registered under the name of the window.</summary>
    internal bool IsRegistered { get; init; }
}
