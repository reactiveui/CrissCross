// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>AxisLinesAreDrawnOnceAndCleared</c> and the tests like it compare: first count, uses axes, not contains result and second count.</summary>
/// <param name="FirstCount">The first count.</param>
/// <param name="UsesAxes">The uses axes.</param>
/// <param name="NotContainsResult">The not contains result.</param>
/// <param name="SecondCount">The second count.</param>
[System.Diagnostics.DebuggerDisplay("AxisLinesAreDrawnOnceAndClearedObservation: {ToString(),nq}")]
internal readonly record struct AxisLinesAreDrawnOnceAndClearedObservation(int FirstCount, bool UsesAxes, bool NotContainsResult, int SecondCount);
