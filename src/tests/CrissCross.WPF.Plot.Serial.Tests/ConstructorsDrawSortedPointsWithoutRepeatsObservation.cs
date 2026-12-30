// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>ConstructorsDrawSortedPointsWithoutRepeats</c> and the tests like it compare: data, pointer, fixed points and counts.</summary>
/// <param name="Data">The data.</param>
/// <param name="Pointer">The pointer.</param>
/// <param name="FixedPoints">The fixed points.</param>
/// <param name="Counts">The counts.</param>
[System.Diagnostics.DebuggerDisplay("ConstructorsDrawSortedPointsWithoutRepeatsObservation: {ToString(),nq}")]
internal readonly record struct ConstructorsDrawSortedPointsWithoutRepeatsObservation(
    IObservable<PlotSeriesPoints> Data,
    IObservable<Coordinates> Pointer,
    IObservable<bool> FixedPoints,
    IObservable<int> Counts);
