// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>PinchGestureZoomsAroundItsCenter</c> and the tests like it compare: is still, moved and ratio.</summary>
/// <param name="IsStill">The is still.</param>
/// <param name="Moved">The moved.</param>
/// <param name="Ratio">The ratio.</param>
[System.Diagnostics.DebuggerDisplay("IsStillMovedAndRatio: {ToString(),nq}")]
internal readonly record struct IsStillMovedAndRatio(bool IsStill, double Moved, double Ratio);
