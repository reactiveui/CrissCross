// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>What <c>ScrollingFollowsAModelOfTheOffsets</c> and the tests like it compare: way and offset.</summary>
/// <param name="Way">The way.</param>
/// <param name="Offset">The offset.</param>
[System.Diagnostics.DebuggerDisplay("WayAndOffset: {ToString(),nq}")]
internal readonly record struct WayAndOffset(int Way, int Offset);
