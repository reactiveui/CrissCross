// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>A color as hue, saturation and lightness, each from zero to one.</summary>
/// <param name="H">The hue.</param>
/// <param name="S">The saturation.</param>
/// <param name="L">The lightness.</param>
[System.Diagnostics.DebuggerDisplay("HslColor: {H}")]
public readonly record struct HslColor(float H, float S, float L);
