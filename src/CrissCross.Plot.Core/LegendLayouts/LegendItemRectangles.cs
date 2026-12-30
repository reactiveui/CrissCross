// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.LegendLayouts;

/// <summary>Where the label and symbol of each legend item go.</summary>
/// <param name="LabelRects">The place of each label.</param>
/// <param name="SymbolRects">The place of each symbol.</param>
internal readonly record struct LegendItemRectangles(PixelRect[] LabelRects, PixelRect[] SymbolRects);
