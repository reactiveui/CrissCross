// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Triangulation;

/// <summary>Represents a grid vertex using its integer coordinates.</summary>
/// <param name="I">The first grid coordinate.</param>
/// <param name="J">The second grid coordinate.</param>
[System.Diagnostics.DebuggerDisplay("Vertex: {ToString(),nq}")]
public readonly record struct Vertex(int I, int J);
