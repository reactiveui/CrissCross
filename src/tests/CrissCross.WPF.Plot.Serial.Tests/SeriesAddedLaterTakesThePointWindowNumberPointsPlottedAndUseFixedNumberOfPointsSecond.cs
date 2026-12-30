// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>SeriesAddedLaterTakesThePointWindow</c> and the tests like it compare: number points plotted and use fixed number of points.</summary>
/// <param name="NumberPointsPlotted">The number points plotted.</param>
/// <param name="UseFixedNumberOfPoints">The use fixed number of points.</param>
[System.Diagnostics.DebuggerDisplay("SeriesAddedLaterTakesThePointWindowNumberPointsPlottedAndUseFixedNumberOfPointsSecond: {ToString(),nq}")]
internal readonly record struct SeriesAddedLaterTakesThePointWindowNumberPointsPlottedAndUseFixedNumberOfPointsSecond(
    int NumberPointsPlotted,
    bool UseFixedNumberOfPoints);
