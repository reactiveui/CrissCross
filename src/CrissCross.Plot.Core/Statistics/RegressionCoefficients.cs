// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Statistics;

/// <summary>A fitted straight line and how well it fits.</summary>
/// <param name="Slope">The rise for each unit across.</param>
/// <param name="Offset">The height at zero.</param>
/// <param name="CoefficientOfDetermination">The share of the variation the line explains.</param>
internal readonly record struct RegressionCoefficients(double Slope, double Offset, double CoefficientOfDetermination);
