// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>
/// What <c>BindStyleEditsAndVisibilityPersistAcrossUpdates</c> and the tests like it compare: hidden, is visible, line width, marker size, line color, top,
/// series label and show in legend.
/// </summary>
/// <param name="Hidden">The hidden.</param>
/// <param name="IsVisible">The is visible.</param>
/// <param name="LineWidth">The line width.</param>
/// <param name="MarkerSize">The marker size.</param>
/// <param name="LineColor">The line color.</param>
/// <param name="Top">The top.</param>
/// <param name="SeriesLabel">The series label.</param>
/// <param name="ShowInLegend">The show in legend.</param>
[System.Diagnostics.DebuggerDisplay("BindStyleEditsAndVisibilityPersistAcrossUpdatesHiddenObservationSecond: {ToString(),nq}")]
internal readonly record struct BindStyleEditsAndVisibilityPersistAcrossUpdatesHiddenObservationSecond(
    bool Hidden,
    bool IsVisible,
    float LineWidth,
    float MarkerSize,
    Color LineColor,
    double Top,
    string SeriesLabel,
    bool ShowInLegend);
