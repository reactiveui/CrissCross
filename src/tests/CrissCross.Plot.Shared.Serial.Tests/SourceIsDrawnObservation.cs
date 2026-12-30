// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>SourceIsDrawn</c> and the tests like it compare: lines, item name, is in plot, on first axis, is visible and limits.</summary>
/// <param name="Lines">The lines.</param>
/// <param name="ItemName">The item name.</param>
/// <param name="IsInPlot">The is in plot.</param>
/// <param name="OnFirstAxis">The on first axis.</param>
/// <param name="IsVisible">The is visible.</param>
/// <param name="Limits">The limits.</param>
[System.Diagnostics.DebuggerDisplay("SourceIsDrawnObservation: {ToString(),nq}")]
internal readonly record struct SourceIsDrawnObservation(int Lines, string? ItemName, bool IsInPlot, bool OnFirstAxis, bool IsVisible, AxisLimits Limits);
