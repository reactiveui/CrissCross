// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.TickGenerators;

/// <summary>The ticks made for one time unit, or the label that was too large to make them.</summary>
/// <param name="Ticks">The ticks made.</param>
/// <param name="TooLarge">The size of a label that did not fit, or nothing.</param>
internal readonly record struct GeneratedTicks(List<Tick> Ticks, PixelSize? TooLarge);
