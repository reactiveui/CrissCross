// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Plottables;

/// <summary>The points of a polygon and what follows from them.</summary>
/// <param name="Limits">The limits of the points.</param>
/// <param name="Coordinates">The points.</param>
/// <param name="IsEmpty">Whether there are no points.</param>
internal readonly record struct PolygonState(AxisLimits Limits, Coordinates[] Coordinates, bool IsEmpty);
