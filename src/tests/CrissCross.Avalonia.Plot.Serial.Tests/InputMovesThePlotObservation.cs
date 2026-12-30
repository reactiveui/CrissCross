// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>InputMovesThePlot</c> and the tests like it compare: start, zoomed, dragged and reset.</summary>
/// <param name="Start">The start.</param>
/// <param name="Zoomed">The zoomed.</param>
/// <param name="Dragged">The dragged.</param>
/// <param name="Reset">The reset.</param>
[System.Diagnostics.DebuggerDisplay("InputMovesThePlotObservation: {ToString(),nq}")]
internal readonly record struct InputMovesThePlotObservation(AxisLimits Start, AxisLimits Zoomed, AxisLimits Dragged, AxisLimits Reset);
