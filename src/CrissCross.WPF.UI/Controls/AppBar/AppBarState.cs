// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>The values that change while the instance is in use.</summary>
/// <param name="AppBarVisible">Tracks whether the bar has started showing and has not started hiding.</param>
/// <param name="MouseIsOverAppBar">Tracks whether the pointer is over the bar so clicks there do not hide it.</param>
internal readonly record struct AppBarState(
    bool AppBarVisible,
    bool MouseIsOverAppBar);
