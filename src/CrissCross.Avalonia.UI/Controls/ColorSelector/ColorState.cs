// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI;
#else
namespace CrissCross.Avalonia.UI;
#endif

/// <summary>Holds one color in three color spaces: RGB (red, green, blue), HSV (hue, saturation, value) and HSL (hue, saturation, lightness).</summary>
/// <remarks>
/// Hue is in degrees from 0 to 360. All other components, including alpha, range from 0 to 1.
/// Setting an RGB, HSV or HSL component recalculates the other two color spaces. A hue or saturation that cannot be worked out, for example for black, usually keeps its last value.
/// </remarks>
[System.Diagnostics.DebuggerDisplay("ColorState: {A}")]
public sealed class ColorState
{
    /// <summary>The color in all three color spaces.</summary>
    private ColorChannelsState _state;

    /// <summary>Initializes a new instance of the <see cref="ColorState"/> class. The values are stored as given and are not checked against each other.</summary>
    /// <param name="rgb">The red, green and blue components, each from 0 to 1.</param>
    /// <param name="a">The alpha, or opacity, from 0 to 1.</param>
    /// <param name="hsv">The hue (0 to 360), saturation and value (0 to 1) of the same color.</param>
    /// <param name="hsl">The hue (0 to 360), saturation and lightness (0 to 1) of the same color.</param>
    public ColorState(RgbColorComponents rgb, double a, HsvColorComponents hsv, HslColorComponents hsl)
    {
        A = a;
        _state = new(rgb.Red, rgb.Green, rgb.Blue, hsv.Hue, hsv.Saturation, hsv.Value, hsl.Hue, hsl.Saturation, hsl.Lightness);
    }

    /// <summary>Gets or sets the alpha, or opacity, from 0 (transparent) to 1 (opaque).</summary>
    public double A { get; set; }

    /// <summary>Gets or sets the RGB red component, from 0 to 1. Setting it recalculates the HSV and HSL values.</summary>
    public double RGB_R
    {
        get => _state.Red;
        set => _state = FromRgb(_state with { Red = value });
    }

    /// <summary>Gets or sets the RGB green component, from 0 to 1. Setting it recalculates the HSV and HSL values.</summary>
    public double RGB_G
    {
        get => _state.Green;
        set => _state = FromRgb(_state with { Green = value });
    }

    /// <summary>Gets or sets the RGB blue component, from 0 to 1. Setting it recalculates the HSV and HSL values.</summary>
    public double RGB_B
    {
        get => _state.Blue;
        set => _state = FromRgb(_state with { Blue = value });
    }

    /// <summary>Gets or sets the HSV hue, from 0 to 360 degrees. Setting it recalculates the RGB and HSL values.</summary>
    public double HSV_H
    {
        get => _state.HsvHue;
        set => _state = FromHsv(_state with { HsvHue = value });
    }

    /// <summary>Gets or sets the HSV saturation, from 0 to 1. Setting it recalculates the RGB and HSL values.</summary>
    public double HSV_S
    {
        get => _state.HsvSaturation;
        set => _state = FromHsv(_state with { HsvSaturation = value });
    }

    /// <summary>Gets or sets the HSV value, or brightness, from 0 to 1. Setting it recalculates the RGB and HSL values.</summary>
    public double HSV_V
    {
        get => _state.HsvValue;
        set => _state = FromHsv(_state with { HsvValue = value });
    }

    /// <summary>Gets or sets the HSL hue, from 0 to 360 degrees. Setting it recalculates the RGB and HSV values.</summary>
    public double HSL_H
    {
        get => _state.HslHue;
        set => _state = FromHsl(_state with { HslHue = value });
    }

    /// <summary>Gets or sets the HSL saturation, from 0 to 1. Setting it recalculates the RGB and HSV values.</summary>
    public double HSL_S
    {
        get => _state.HslSaturation;
        set => _state = FromHsl(_state with { HslSaturation = value });
    }

    /// <summary>Gets or sets the HSL lightness, from 0 (black) to 1 (white). Setting it recalculates the RGB and HSV values.</summary>
    public double HSL_L
    {
        get => _state.HslLightness;
        set => _state = FromHsl(_state with { HslLightness = value });
    }

    /// <summary>Sets alpha, red, green and blue together, then recalculates the HSV and HSL values once.</summary>
    /// <param name="a">The alpha, from 0 to 1.</param>
    /// <param name="r">The red component, from 0 to 1.</param>
    /// <param name="g">The green component, from 0 to 1.</param>
    /// <param name="b">The blue component, from 0 to 1.</param>
    public void SetARGB(double a, double r, double g, double b)
    {
        A = a;
        _state = FromRgb(_state with { Red = r, Green = g, Blue = b });
    }

    /// <summary>Updates the HSV and HSL values from the RGB values. An undefined hue or saturation keeps its last value.</summary>
    /// <param name="state">The channels whose RGB values are new.</param>
    /// <returns>The channels in step with them.</returns>
    private static ColorChannelsState FromRgb(in ColorChannelsState state)
    {
        var (hsvHue, hsvSaturation, hsvValue) = ColorSpaceHelper.RgbToHsv(state.Red, state.Green, state.Blue);
        var (hslHue, hslSaturation, hslLightness) = ColorSpaceHelper.RgbToHsl(state.Red, state.Green, state.Blue);
        return state with
        {
            HsvHue = ColorConversions.Or(hsvHue, state.HsvHue),
            HsvSaturation = ColorConversions.Or(hsvSaturation, state.HsvSaturation),
            HsvValue = hsvValue,
            HslHue = ColorConversions.Or(hslHue, state.HslHue),
            HslSaturation = ColorConversions.Or(hslSaturation, state.HslSaturation),
            HslLightness = hslLightness,
        };
    }

    /// <summary>Updates the RGB and HSL values from the HSV values. An undefined saturation keeps its last value.</summary>
    /// <param name="state">The channels whose HSV values are new.</param>
    /// <returns>The channels in step with them.</returns>
    private static ColorChannelsState FromHsv(in ColorChannelsState state)
    {
        var (red, green, blue) = ColorSpaceHelper.HsvToRgb(state.HsvHue, state.HsvSaturation, state.HsvValue);
        var (hue, saturation, lightness) = ColorSpaceHelper.HsvToHsl(state.HsvHue, state.HsvSaturation, state.HsvValue);
        return state with
        {
            Red = red,
            Green = green,
            Blue = blue,
            HslHue = hue,
            HslSaturation = ColorConversions.Or(saturation, state.HslSaturation),
            HslLightness = lightness,
        };
    }

    /// <summary>Updates the RGB and HSV values from the HSL values. An undefined saturation keeps its last value.</summary>
    /// <param name="state">The channels whose HSL values are new.</param>
    /// <returns>The channels in step with them.</returns>
    private static ColorChannelsState FromHsl(in ColorChannelsState state)
    {
        var (red, green, blue) = ColorSpaceHelper.HslToRgb(state.HslHue, state.HslSaturation, state.HslLightness);
        var (hue, saturation, value) = ColorSpaceHelper.HslToHsv(state.HslHue, state.HslSaturation, state.HslLightness);
        return state with
        {
            Red = red,
            Green = green,
            Blue = blue,
            HsvHue = hue,
            HsvSaturation = ColorConversions.Or(saturation, state.HsvSaturation),
            HsvValue = value,
        };
    }

    /// <summary>Holds the red, green and blue components of a color, scaled from 0 to 1.</summary>
    /// <param name="Red">The red component, from 0 to 1.</param>
    /// <param name="Green">The green component, from 0 to 1.</param>
    /// <param name="Blue">The blue component, from 0 to 1.</param>
    [System.Diagnostics.DebuggerDisplay("RgbColorComponents: {ToString(),nq}")]
    public readonly record struct RgbColorComponents(double Red, double Green, double Blue);

    /// <summary>Holds the hue, saturation and value of a color.</summary>
    /// <param name="Hue">The hue in degrees, from 0 to 360.</param>
    /// <param name="Saturation">The saturation, from 0 to 1.</param>
    /// <param name="Value">The value, or brightness, from 0 to 1.</param>
    [System.Diagnostics.DebuggerDisplay("HsvColorComponents: {ToString(),nq}")]
    public readonly record struct HsvColorComponents(double Hue, double Saturation, double Value);

    /// <summary>Holds the hue, saturation and lightness of a color.</summary>
    /// <param name="Hue">The hue in degrees, from 0 to 360.</param>
    /// <param name="Saturation">The saturation, from 0 to 1.</param>
    /// <param name="Lightness">The lightness, from 0 to 1.</param>
    [System.Diagnostics.DebuggerDisplay("HslColorComponents: {ToString(),nq}")]
    public readonly record struct HslColorComponents(double Hue, double Saturation, double Lightness);
}
