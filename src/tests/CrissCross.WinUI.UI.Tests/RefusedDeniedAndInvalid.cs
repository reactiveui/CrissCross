// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>What <c>OpenAsyncARefusedLaunchIsNotThrown</c> and the tests like it compare: refused, denied and invalid.</summary>
/// <param name="Refused">The refused.</param>
/// <param name="Denied">The denied.</param>
/// <param name="Invalid">The invalid.</param>
[System.Diagnostics.DebuggerDisplay("RefusedDeniedAndInvalid: {ToString(),nq}")]
internal readonly record struct RefusedDeniedAndInvalid(bool Refused, bool Denied, bool Invalid);
