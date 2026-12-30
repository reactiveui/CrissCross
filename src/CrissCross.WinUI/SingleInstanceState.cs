// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Threading;
using Microsoft.UI.Xaml;
using Windows.Foundation;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI;
#else
namespace CrissCross.WinUI;
#endif

/// <summary>A claim on the primary instance. It only changes under the lock of the registration that holds it.</summary>
/// <param name="ActivationEvent">The event that keeps the claim.</param>
/// <param name="ActivationWait">The wait for later launches, or null when no window is attached.</param>
/// <param name="ClosedHandler">The handler attached to the window.</param>
/// <param name="Window">The window that later launches activate, or null when none is attached.</param>
internal readonly record struct SingleInstanceState(
    EventWaitHandle ActivationEvent,
    RegisteredWaitHandle? ActivationWait,
    TypedEventHandler<object, WindowEventArgs>? ClosedHandler,
    Window? Window);
