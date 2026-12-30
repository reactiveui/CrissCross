// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="VirtualizingGridView"/> that change.</summary>
internal readonly record struct VirtualizingGridViewState
{
    /// <summary>Gets the first container, whose size counts for all items.</summary>
    internal FrameworkElement? FirstContainer { get; init; }

    /// <summary>Gets the natural size of one item, or an empty size before the first item is measured.</summary>
    internal Size ItemSize { get; init; }

    /// <summary>Gets the items panel that was last sized.</summary>
    internal Microsoft.UI.Xaml.Controls.ItemsWrapGrid? Panel { get; init; }
}
