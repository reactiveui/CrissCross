// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>The red channel before and after a change.</summary>
/// <param name="Old">The first value.</param>
/// <param name="New">The second value.</param>
[System.Diagnostics.DebuggerDisplay("OldAndNewRed: {ToString(),nq}")]
internal readonly record struct OldAndNewRed(byte Old, byte New);
