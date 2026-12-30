// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>
/// What <c>SettingsOpenAndEditUpdatesNativeControlsAndSeries</c> and the tests like it compare: all choices present, legend position, title, color, line width,
/// line mode and hidden.
/// </summary>
/// <param name="AllChoicesPresent">The all choices present.</param>
/// <param name="LegendPosition">The legend position.</param>
/// <param name="Title">The title.</param>
/// <param name="Color">The color.</param>
/// <param name="LineWidth">The line width.</param>
/// <param name="LineMode">The line mode.</param>
/// <param name="Hidden">The hidden.</param>
[System.Diagnostics.DebuggerDisplay("SettingsOpenAndEditUpdatesNativeControlsAndSeriesObservation: {ToString(),nq}")]
internal readonly record struct SettingsOpenAndEditUpdatesNativeControlsAndSeriesObservation(
    bool AllChoicesPresent,
    LegendPosition LegendPosition,
    string Title,
    string Color,
    double LineWidth,
    PlotLineMode LineMode,
    bool Hidden);
