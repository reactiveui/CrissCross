// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>The values that change while the instance is in use.</summary>
/// <param name="WindowStateChangedSubscription">Tracks changes to the attached window's state.</param>
/// <param name="WindowClosingSubscription">Tracks when the attached window starts closing.</param>
/// <param name="OldWindow">Tracks the window whose events this border listens to.</param>
/// <param name="BorderBrushApplied">Records whether the border set the window's fallback brush.</param>
internal readonly record struct ClientAreaBorderState(
    IDisposable? WindowStateChangedSubscription,
    IDisposable? WindowClosingSubscription,
    System.Windows.Window? OldWindow,
    bool BorderBrushApplied);
