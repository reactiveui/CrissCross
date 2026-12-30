// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="TitleBarButton"/> that change.</summary>
internal readonly record struct TitleBarButtonState
{
    /// <summary>Gets the background to show again when the pointer leaves.</summary>
    internal object? NormalBackground { get; init; }

    /// <summary>Gets the value of <c>IsHovered</c>.</summary>
    internal bool IsHovered { get; init; }
}
