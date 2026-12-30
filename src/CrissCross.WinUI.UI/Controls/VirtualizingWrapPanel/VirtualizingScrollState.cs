// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="VirtualizingWrapPanel"/> that change.</summary>
internal readonly record struct VirtualizingScrollState
{
    /// <summary>Gets the wheel movement that has not yet made a notch.</summary>
    internal int WheelRemainder { get; init; }

    /// <summary>Gets the value of <c>ItemCount</c>.</summary>
    internal int ItemCount { get; init; }

    /// <summary>Gets the value of <c>Offset</c>.</summary>
    internal Point Offset { get; init; }

    /// <summary>Gets the value of <c>Extent</c>.</summary>
    internal Size Extent { get; init; }

    /// <summary>Gets the value of <c>Viewport</c>.</summary>
    internal Size Viewport { get; init; }
}
