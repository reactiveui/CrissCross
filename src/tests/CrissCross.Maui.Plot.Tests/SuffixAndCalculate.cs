// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>AddCloud</c> and the tests like it compare: suffix and calculate.</summary>
/// <param name="Suffix">The suffix.</param>
/// <param name="Calculate">The calculate.</param>
[System.Diagnostics.DebuggerDisplay("SuffixAndCalculate: {ToString(),nq}")]
internal readonly record struct SuffixAndCalculate(string Suffix, Func<PlotSeriesData, PlotSeriesData> Calculate);
