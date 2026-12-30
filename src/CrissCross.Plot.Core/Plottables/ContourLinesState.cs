// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Plottables;

/// <summary>What a contour plot worked out from its last data.</summary>
/// <param name="Limits">The limits of the lines.</param>
/// <param name="Levels">The levels asked for, or nothing to choose them.</param>
/// <param name="Lines">The lines.</param>
/// <param name="MinZ">The lowest value of the data.</param>
/// <param name="MaxZ">The highest value of the data.</param>
/// <param name="RectangularGrid">Whether the data was a grid.</param>
internal readonly record struct ContourLinesState(AxisLimits Limits, double[]? Levels, List<ContourLine> Lines, double MinZ, double MaxZ, bool RectangularGrid);
