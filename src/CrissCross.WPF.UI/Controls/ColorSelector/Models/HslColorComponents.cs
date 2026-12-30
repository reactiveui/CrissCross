// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Groups HSL color components.</summary>
/// <param name="hue">The hue component.</param>
/// <param name="saturation">The saturation component.</param>
/// <param name="lightness">The lightness component.</param>
[DebuggerDisplay("{ToString(),nq}")]
public sealed class HslColorComponents(double hue, double saturation, double lightness)
{
    /// <summary>Gets the hue component.</summary>
    public double Hue { get; } = hue;

    /// <summary>Gets the saturation component.</summary>
    public double Saturation { get; } = saturation;

    /// <summary>Gets the lightness component.</summary>
    public double Lightness { get; } = lightness;
}
