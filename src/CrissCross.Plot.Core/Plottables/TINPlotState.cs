// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Triangulation;

namespace CrissCross.Plot.Plottables;

/// <summary>The data of a triangulated plot.</summary>
/// <param name="Network">The network of triangles.</param>
internal readonly record struct TINPlotState(TriangulatedIrregularNetwork Network);
