// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="VirtualizingItemsControl"/> that change.</summary>
internal readonly record struct VirtualizingItemsControlState
{
    /// <summary>Gets the panel of the current template.</summary>
    internal VirtualizingWrapPanel? Panel { get; init; }

    /// <summary>Gets the template used once the control's own template was taken away, when it has been needed.</summary>
    internal DataTemplate? PlainTemplate { get; init; }
}
