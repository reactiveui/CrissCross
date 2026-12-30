// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>The extra content a panel keeps around its viewport.</summary>
/// <param name="Length">The amount before and after the viewport.</param>
/// <param name="Unit">The unit of the amount.</param>
internal readonly record struct ViewportCache(VirtualizationCacheLength Length, VirtualizationCacheLengthUnit Unit);
