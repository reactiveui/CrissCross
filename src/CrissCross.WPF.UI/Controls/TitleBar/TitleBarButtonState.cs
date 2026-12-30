// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>The values that change while the instance is in use.</summary>
/// <param name="ReturnValue">The native hit-test code that identifies this button's role.</param>
/// <param name="IsClickedDown">Tracks whether the button received a native mouse press that has not triggered a click.</param>
/// <param name="IsHovered">Whether this instance is hovered.</param>
internal readonly record struct TitleBarButtonState(
    User32.HitTest ReturnValue,
    bool IsClickedDown,
    bool IsHovered);
