// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.LegendLayouts;

/// <summary>The measured labels of the items in a legend, and the largest sizes among them.</summary>
/// <param name="LabelSizes">The size of each label.</param>
/// <param name="MaxLabelWidth">The width of the widest label.</param>
/// <param name="MaxLabelHeight">The height of the tallest label.</param>
/// <param name="MaxMarkerSize">The size of the largest marker.</param>
internal readonly record struct LegendItemSizes(PixelSize[] LabelSizes, float MaxLabelWidth, float MaxLabelHeight, float MaxMarkerSize);
