// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Triangulation;

/// <summary>The points of a network and what follows from them.</summary>
/// <param name="Delaunator">The triangles.</param>
/// <param name="Points3D">The points.</param>
/// <param name="AxisLimits">The limits of the points.</param>
/// <param name="MinZ">The lowest height.</param>
/// <param name="MaxZ">The highest height.</param>
internal readonly record struct TriangulatedIrregularNetworkState(Delaunator Delaunator, Coordinates3d[] Points3D, AxisLimits3d AxisLimits, double MinZ, double MaxZ);
