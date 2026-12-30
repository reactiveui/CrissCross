// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>The values that change while the instance is in use.</summary>
/// <param name="MinimalChange">The minimum offset change cached for scroll events.</param>
/// <param name="Timeout">The inactivity delay cached for vertical scroll checks, in milliseconds.</param>
/// <param name="ScrollingVertically">Caches the vertical state to avoid reading the dependency property on each scroll event.</param>
/// <param name="ScrollingHorizontally">Caches the horizontal state to avoid reading the dependency property on each scroll event.</param>
internal readonly record struct DynamicScrollViewerState(
    double MinimalChange,
    int Timeout,
    bool ScrollingVertically,
    bool ScrollingHorizontally);
