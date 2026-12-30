// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Size = System.Windows.Size;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>The values that change while the instance is in use.</summary>
/// <param name="ChildSize">Size of the single child element.</param>
/// <param name="RowCount">Amount of the displayed rows.</param>
/// <param name="ItemsPerRowCount">Amount of displayed items per row.</param>
internal readonly record struct VirtualizingWrapPanelState(
    Size ChildSize,
    int RowCount,
    int ItemsPerRowCount);
