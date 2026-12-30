// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="VirtualizingWrapPanel"/> that change.</summary>
internal readonly record struct VirtualizingWrapPanelState
{
    /// <summary>Gets the largest size of an item, taken from the first element.</summary>
    internal Size MaximumSize { get; init; }

    /// <summary>Gets a value indicating whether the child size comes from the current items.</summary>
    internal bool IsMeasured { get; init; }
}
