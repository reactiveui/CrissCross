// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Media.Animation;

#if REACTIVELIST_REACTIVE
using StringReplaySignal = ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<string>;
using VisibilityReplaySignal = ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<System.Windows.Visibility>;
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>The values that change while the instance is in use.</summary>
/// <param name="AppBar">The grid in the template that hosts the app bar.</param>
/// <param name="BackgroundAnimation">The optional background animation from the window border's resources.</param>
/// <param name="Hide">The storyboard that hides the app bar.</param>
/// <param name="Show">The storyboard that reveals the app bar.</param>
/// <param name="AppBarVisible">Tracks whether the app bar is open so show and hide requests do not repeat the animation.</param>
/// <param name="MouseIsOverAppBar">Prevents pointer events inside the app bar from toggling it.</param>
internal readonly record struct ModernWindowState(
    System.Windows.Controls.Grid? AppBar,
    Storyboard? BackgroundAnimation,
    Storyboard? Hide,
    Storyboard? Show,
    bool AppBarVisible,
    bool MouseIsOverAppBar);
