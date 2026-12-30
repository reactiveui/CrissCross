// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>ModesTicksAndIsFixed</c> and the tests like it compare: line mode, baseline mode, streamer view mode and legend position.</summary>
/// <param name="LineMode">The line mode.</param>
/// <param name="BaselineMode">The baseline mode.</param>
/// <param name="StreamerViewMode">The streamer view mode.</param>
/// <param name="LegendPosition">The legend position.</param>
[System.Diagnostics.DebuggerDisplay("ModesTicksAndIsFixedObservation: {ToString(),nq}")]
internal readonly record struct ModesTicksAndIsFixedObservation(
    PlotLineMode LineMode,
    PlotBaselineMode BaselineMode,
    StreamerViewMode StreamerViewMode,
    LegendPosition LegendPosition);
