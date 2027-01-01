// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Plottables;

/// <summary>The vectors of one color, which are next to each other.</summary>
/// <param name="Color">The color.</param>
/// <param name="Start">The place of the first one.</param>
/// <param name="Count">The number of them.</param>
internal readonly record struct VectorGroup(Color Color, int Start, int Count);
