// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="WrapPanel"/> that change.</summary>
internal readonly record struct WrapPanelState
{
    /// <summary>Gets the children that the last measure pass read.</summary>
    internal UIElement[] Children { get; init; }

    /// <summary>Gets the size of each child, kept between layout passes.</summary>
    internal Size[] Sizes { get; init; }

    /// <summary>Gets the place of each child, kept between layout passes.</summary>
    internal Rect[] Slots { get; init; }
}
