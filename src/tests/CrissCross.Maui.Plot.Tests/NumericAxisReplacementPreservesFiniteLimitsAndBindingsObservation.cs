// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>
/// What <c>NumericAxisReplacementPreservesFiniteLimitsAndBindings</c> and the tests like it compare: min, max, grid updated and series updated.
/// </summary>
/// <param name="Min">The min.</param>
/// <param name="Max">The max.</param>
/// <param name="GridUpdated">The grid updated.</param>
/// <param name="SeriesUpdated">The series updated.</param>
[System.Diagnostics.DebuggerDisplay("NumericAxisReplacementPreservesFiniteLimitsAndBindingsObservation: {ToString(),nq}")]
internal readonly record struct NumericAxisReplacementPreservesFiniteLimitsAndBindingsObservation(double Min, double Max, bool GridUpdated, bool SeriesUpdated);
