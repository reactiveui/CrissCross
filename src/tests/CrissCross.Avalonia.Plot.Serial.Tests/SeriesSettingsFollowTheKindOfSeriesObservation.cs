// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>
/// What <c>SeriesSettingsFollowTheKindOfSeries</c> and the tests like it compare: series label, limit, no limit, line, marker, baseline and period.
/// </summary>
/// <param name="SeriesLabel">The series label.</param>
/// <param name="Limit">The limit.</param>
/// <param name="NoLimit">The no limit.</param>
/// <param name="Line">The line.</param>
/// <param name="Marker">The marker.</param>
/// <param name="Baseline">The baseline.</param>
/// <param name="Period">The period.</param>
[System.Diagnostics.DebuggerDisplay("SeriesSettingsFollowTheKindOfSeriesObservation: {ToString(),nq}")]
internal readonly record struct SeriesSettingsFollowTheKindOfSeriesObservation(
    string SeriesLabel,
    int? Limit,
    int? NoLimit,
    double Line,
    double Marker,
    double Baseline,
    double Period);
