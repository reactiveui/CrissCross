// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>PlotSeriesDataPropertyTests</c> and the tests like it compare: x and y.</summary>
/// <param name="X">The x.</param>
/// <param name="Y">The y.</param>
[System.Diagnostics.DebuggerDisplay("PlotSeriesDataPropertyTestsXAndY: {ToString(),nq}")]
internal readonly record struct PlotSeriesDataPropertyTestsXAndY(double[] X, double[] Y);
