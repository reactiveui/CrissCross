// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Plottables;

/// <summary>What a heat map worked out from its values.</summary>
/// <param name="CellColors">The color of each cell, or null before the first update.</param>
/// <param name="Bitmap">The picture of the cells, or nothing until it is drawn.</param>
/// <param name="DataRange">The range of the values.</param>
internal readonly record struct HeatmapState(uint[] CellColors, SKBitmap? Bitmap, Range DataRange);
