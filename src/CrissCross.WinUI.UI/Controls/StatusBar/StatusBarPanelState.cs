// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="StatusBarPanel"/> that change.</summary>
internal readonly record struct StatusBarPanelState
{
    /// <summary>Gets the children that the last measure pass read.</summary>
    internal UIElement[] Children { get; init; }

    /// <summary>Gets the width of each child, kept between layout passes.</summary>
    internal double[] Widths { get; init; }

    /// <summary>Gets a value indicating whether each child stands at the right end, kept between layout passes.</summary>
    internal bool[] AtEnd { get; init; }

    /// <summary>Gets the horizontal place of each child, kept between layout passes.</summary>
    internal PanelSlot[] Slots { get; init; }
}
