// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Triangulation;

/// <summary>The counts that grow while triangles are built.</summary>
/// <param name="HullStart">The first point of the outline.</param>
/// <param name="HullSize">The number of points on the outline.</param>
/// <param name="TrianglesLength">The number of triangle corners.</param>
internal readonly record struct DelaunatorState(int HullStart, int HullSize, int TrianglesLength);
