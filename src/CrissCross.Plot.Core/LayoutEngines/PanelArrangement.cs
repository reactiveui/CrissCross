// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.LayoutEngines;

/// <summary>Where the panels around a data area go.</summary>
/// <param name="Sizes">The size of each panel.</param>
/// <param name="Offsets">How far each panel is from the data area.</param>
/// <param name="Used">The space all panels take on each edge.</param>
internal readonly record struct PanelArrangement(Dictionary<IPanel, float> Sizes, Dictionary<IPanel, float> Offsets, PixelPadding Used);
