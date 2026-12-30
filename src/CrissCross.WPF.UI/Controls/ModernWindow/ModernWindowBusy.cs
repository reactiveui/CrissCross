// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Input;
using System.Windows.Media.Animation;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF;
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF;
using CrissCross.WPF.UI.Controls;
#endif
using ReactiveUI.Hosting.Extensions.Wpf;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif

#if REACTIVE_SHIM
using StringReplaySignal = ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<string>;
using VisibilityReplaySignal = ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<System.Windows.Visibility>;
#else
using StringReplaySignal = ReactiveUI.Primitives.Signals.ReplaySignal<string>;
using VisibilityReplaySignal = ReactiveUI.Primitives.Signals.ReplaySignal<System.Windows.Visibility>;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>The busy calls of a window and the signals that report them.</summary>
/// <param name="Calls">The running calls and their messages.</param>
/// <param name="Status">The message of the latest call.</param>
/// <param name="Visibility">Whether anything is running.</param>
[DebuggerDisplay("ModernWindowBusy: {Calls.Count}")]
internal sealed record ModernWindowBusy(
    Dictionary<string, string> Calls,
    StringReplaySignal Status,
    VisibilityReplaySignal Visibility);
