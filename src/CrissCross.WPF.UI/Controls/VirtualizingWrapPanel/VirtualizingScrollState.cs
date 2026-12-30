// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
using System.Windows.Controls.Primitives;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>The values that change while the instance is in use.</summary>
/// <param name="CacheLength">The cache length before and after the viewport.</param>
/// <param name="CacheLengthUnit">The Unit of the cache length. Can be Pixel, Item or Page. When the ItemsOwner is a group item it can only be pixel or item.</param>
/// <param name="Offset">The current horizontal and vertical scroll offsets in device-independent pixels.</param>
/// <param name="Extent">The <see cref="Extent"/>.</param>
/// <param name="Viewport">The size of the visible area in device-independent pixels.</param>
/// <param name="PreviousVerticalScrollBarVisibility">The last measured vertical scrollbar visibility, used to detect when an automatic scrollbar hides.</param>
/// <param name="PreviousHorizontalScrollBarVisibility">The last measured horizontal scrollbar visibility, used to detect when an automatic scrollbar hides.</param>
/// <param name="MouseWheelScrollDirection">Direction in which the panel scrolls when user turns the mouse wheel.</param>
/// <param name="ItemRange">Range of items that a realized in <see cref="Viewport"/> or cache.</param>
/// <param name="RecyclingItemContainerGenerator">The panel's container generator, or null until first asked.</param>
internal readonly record struct VirtualizingScrollState(
    VirtualizationCacheLength CacheLength,
    VirtualizationCacheLengthUnit CacheLengthUnit,
    Point Offset,
    Size Extent,
    Size Viewport,
    Visibility PreviousVerticalScrollBarVisibility,
    Visibility PreviousHorizontalScrollBarVisibility,
    ScrollDirection MouseWheelScrollDirection,
    ItemRange ItemRange,
    IRecyclingItemContainerGenerator? RecyclingItemContainerGenerator);
