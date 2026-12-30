// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>What hovering the maximize button changed.</summary>
/// <param name="Elsewhere">Hovered after entering another region.</param>
/// <param name="Entered">Hovered after entering the maximize region.</param>
/// <param name="KeptWasMaximized">The remembered state after leaving another region.</param>
/// <param name="StillHovered">Hovered after leaving another region.</param>
/// <param name="IsHovered">Hovered after leaving the maximize region.</param>
/// <param name="LeftWasMaximized">The remembered state after leaving the maximize region.</param>
[System.Diagnostics.DebuggerDisplay("MaximizeHoverState: {ToString(),nq}")]
internal readonly record struct MaximizeHoverState(
    bool Elsewhere,
    bool Entered,
    bool? KeptWasMaximized,
    bool StillHovered,
    bool IsHovered,
    bool? LeftWasMaximized);
