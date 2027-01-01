// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="TreeGridHeaderPanel"/> that change.</summary>
internal readonly record struct TreeGridHeaderPanelState
{
    /// <summary>Gets the children that the last measure pass read.</summary>
    internal UIElement[] Children { get; init; }

    /// <summary>Gets the widths found by the last measure pass. The array is filled again by each pass.</summary>
    internal double[] Widths { get; init; }

    /// <summary>Gets the group of each header in the last measure pass. The array is filled again by each pass.</summary>
    internal string?[] Groups { get; init; }
}
