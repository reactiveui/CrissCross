// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>MouseDragMovesThePlot</c> and the tests like it compare: number and true for all result.</summary>
/// <param name="Number">The number.</param>
/// <param name="TrueForAllResult">The true for all result.</param>
[System.Diagnostics.DebuggerDisplay("MouseDragMovesThePlotObservation: {ToString(),nq}")]
internal readonly record struct MouseDragMovesThePlotObservation(float Number, bool TrueForAllResult);
