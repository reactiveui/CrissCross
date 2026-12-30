// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>What <c>ListenForBusyAndIsBusyAndStopListeningTellTheListenerUntilItStops</c> and the tests like it compare: call, busy and message.</summary>
/// <param name="Call">The call.</param>
/// <param name="Busy">The busy.</param>
/// <param name="Message">The message.</param>
[System.Diagnostics.DebuggerDisplay("CallBusyAndMessage: {ToString(),nq}")]
internal readonly record struct CallBusyAndMessage(string Call, bool Busy, string Message);
