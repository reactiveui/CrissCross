// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using StringReplaySignal = ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<string>;
using VisibilityReplaySignal = ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<Microsoft.UI.Xaml.Visibility>;
#else
using StringReplaySignal = ReactiveUI.Primitives.Signals.ReplaySignal<string>;
using VisibilityReplaySignal = ReactiveUI.Primitives.Signals.ReplaySignal<Microsoft.UI.Xaml.Visibility>;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>The streams and subscriptions that a modern window releases when it closes.</summary>
/// <param name="Activated">Publishes when the window becomes active.</param>
/// <param name="Deactivated">Publishes when the window loses activation.</param>
/// <param name="BusyStatusText">Publishes the status text of the running work.</param>
/// <param name="BusyVisibility">Publishes whether a busy indicator should be visible.</param>
/// <param name="BackNavigation">Follows whether the frame can navigate back.</param>
internal sealed record ModernWindowResources(
    Signal<Unit> Activated,
    Signal<Unit> Deactivated,
    StringReplaySignal BusyStatusText,
    VisibilityReplaySignal BusyVisibility,
    IDisposable BackNavigation);
