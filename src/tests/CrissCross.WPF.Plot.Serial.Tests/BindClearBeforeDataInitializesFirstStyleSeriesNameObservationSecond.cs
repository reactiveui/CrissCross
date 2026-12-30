// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>
/// What <c>BindClearBeforeDataInitializesFirstStyle</c> and the tests like it compare: series name, is cross hair visible, max points, is visible, line width,
/// marker size, fill yvalue and show in legend.
/// </summary>
/// <param name="SeriesName">The series name.</param>
/// <param name="IsCrossHairVisible">The is cross hair visible.</param>
/// <param name="MaxPoints">The max points.</param>
/// <param name="IsVisible">The is visible.</param>
/// <param name="LineWidth">The line width.</param>
/// <param name="MarkerSize">The marker size.</param>
/// <param name="FillYValue">The fill yvalue.</param>
/// <param name="ShowInLegend">The show in legend.</param>
[System.Diagnostics.DebuggerDisplay("BindClearBeforeDataInitializesFirstStyleSeriesNameObservationSecond: {ToString(),nq}")]
internal readonly record struct BindClearBeforeDataInitializesFirstStyleSeriesNameObservationSecond(
    string SeriesName,
    bool IsCrossHairVisible,
    int? MaxPoints,
    bool IsVisible,
    float LineWidth,
    float MarkerSize,
    double FillYValue,
    bool ShowInLegend);
