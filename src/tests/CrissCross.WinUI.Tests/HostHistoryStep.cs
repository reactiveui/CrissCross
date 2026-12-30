// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>One step of a host history run.</summary>
/// <param name="Step">What to do.</param>
/// <param name="Route">Which route to use.</param>
/// <param name="Overload">Which overload to use.</param>
/// <param name="Permitted">The new back setting.</param>
[System.Diagnostics.DebuggerDisplay("HostHistoryStep: {Step}")]
internal readonly record struct HostHistoryStep(HostStep Step, int Route, int Overload, bool? Permitted);
