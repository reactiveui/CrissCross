// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>
/// What <c>UnusableValueIsNotKeptUnusableValueIsNotKeptObservation</c> and the tests like it compare: line width, marker size, sample period and max points.
/// </summary>
/// <param name="LineWidth">The line width.</param>
/// <param name="MarkerSize">The marker size.</param>
/// <param name="SamplePeriod">The sample period.</param>
/// <param name="MaxPoints">The max points.</param>
[System.Diagnostics.DebuggerDisplay("UnusableValueIsNotKeptUnusableValueIsNotKeptObservationObservation: {ToString(),nq}")]
internal readonly record struct UnusableValueIsNotKeptUnusableValueIsNotKeptObservationObservation(
    double LineWidth,
    double MarkerSize,
    double SamplePeriod,
    int? MaxPoints);
