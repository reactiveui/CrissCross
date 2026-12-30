// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>NewDataScalesTheAxesOfTheSeries</c> and the tests like it compare: lower limit and upper limit.</summary>
/// <param name="LowerLimit">The lower limit.</param>
/// <param name="UpperLimit">The upper limit.</param>
[System.Diagnostics.DebuggerDisplay("NewDataScalesTheAxesOfTheSeriesObservation: {ToString(),nq}")]
internal readonly record struct NewDataScalesTheAxesOfTheSeriesObservation(double LowerLimit, double UpperLimit);
