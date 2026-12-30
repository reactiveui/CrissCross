// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Numerics;

namespace CrissCross.Plot.Plottables;

/// <summary>The unit normals of the edge a bracket runs along.</summary>
/// <param name="Clockwise">The normal clockwise of the edge.</param>
/// <param name="CounterClockwise">The normal counterclockwise of the edge.</param>
/// <param name="Anti">The normal opposite to the first one found.</param>
internal readonly record struct EdgeNormals(Vector2 Clockwise, Vector2 CounterClockwise, Vector2 Anti);
