// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>What <c>RememberWatchesEachWindowOnce</c> and the tests like it compare: handle and closed.</summary>
/// <param name="Window">The window.</param>
/// <param name="Closed">The closed.</param>
[System.Diagnostics.DebuggerDisplay("HandleAndClosed: {ToString(),nq}")]
internal readonly record struct HandleAndClosed(long Window, Action Closed);
