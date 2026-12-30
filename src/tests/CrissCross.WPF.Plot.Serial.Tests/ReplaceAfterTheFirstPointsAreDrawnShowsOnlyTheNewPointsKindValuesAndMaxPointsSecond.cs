// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>ReplaceAfterTheFirstPointsAreDrawnShowsOnlyTheNewPoints</c> and the tests like it compare: kind, values and max points.</summary>
/// <param name="Kind">The kind.</param>
/// <param name="Values">The values.</param>
/// <param name="MaxPoints">The max points.</param>
[System.Diagnostics.DebuggerDisplay("ReplaceAfterTheFirstPointsAreDrawnShowsOnlyTheNewPointsKindValuesAndMaxPointsSecond: {ToString(),nq}")]
internal readonly record struct ReplaceAfterTheFirstPointsAreDrawnShowsOnlyTheNewPointsKindValuesAndMaxPointsSecond(
    ReactivePlotUpdateKind Kind,
    double[] Values,
    int? MaxPoints);
