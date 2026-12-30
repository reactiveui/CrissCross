// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>A tick on an edge of a triangular axis.</summary>
/// <param name="Point">Where the tick is.</param>
/// <param name="Label">The label.</param>
[System.Diagnostics.DebuggerDisplay("TriangularTick: {Point}")]
public readonly record struct TriangularTick(Coordinates Point, string Label);
