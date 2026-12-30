// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Whether an app bar is shown, and whether it is pinned open.</summary>
/// <param name="Shown">Whether the bar is shown.</param>
/// <param name="Sticky">Whether the bar is pinned open.</param>
internal readonly record struct AppBarPosition(bool Shown, bool Sticky);
