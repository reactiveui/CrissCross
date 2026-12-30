// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>
/// Holds a color in red, green, and blue (RGB), hue, saturation, and value (HSV), and hue, saturation, and lightness (HSL).
/// Changing a component updates the other two color models. Opacity is independent.
/// </summary>
[DebuggerDisplay("{ToString(),nq}")]
public struct ColorState : IEquatable<ColorState>
{
    /// <summary>The components of the three color models.</summary>
    private ColorStateChannels _state;

    /// <summary>Initializes a new instance of the <see cref="ColorState"/> struct.</summary>
    /// <param name="rgb">The red, green, and blue intensities from 0 to 1.</param>
    /// <param name="alpha">Opacity from 0 (transparent) to 1 (opaque).</param>
    /// <param name="hsv">Hue in degrees, with saturation and value from 0 to 1.</param>
    /// <param name="hsl">Hue in degrees, with saturation and lightness from 0 to 1.</param>
    /// <remarks>The constructor stores each model as supplied. Pass components that describe the same color.</remarks>
    public ColorState(RgbColorComponents rgb, double alpha, HsvColorComponents hsv, HslColorComponents hsl)
    {
        A = alpha;
        _state = new(
            RgbR: rgb.Red,
            RgbG: rgb.Green,
            RgbB: rgb.Blue,
            HsvH: hsv.Hue,
            HsvS: hsv.Saturation,
            HsvV: hsv.Value,
            HslH: hsl.Hue,
            HslS: hsl.Saturation,
            HslL: hsl.Lightness);
    }

    /// <summary>Gets or sets opacity without changing any color component.</summary>
    /// <value>Opacity from 0 (transparent) to 1 (opaque).</value>
    public double A { get; set; }

    /// <summary>Gets or sets the red intensity. Setting it updates the HSV and HSL models.</summary>
    /// <value>Red intensity from 0 to 1.</value>
    public double RGB_R
    {
        readonly get => _state.RgbR;
        set
        {
            _state = _state with { RgbR = value };
            RecalculateHSVFromRGB();
            RecalculateHSLFromRGB();
        }
    }

    /// <summary>Gets or sets the green intensity. Setting it updates the HSV and HSL models.</summary>
    /// <value>Green intensity from 0 to 1.</value>
    public double RGB_G
    {
        readonly get => _state.RgbG;
        set
        {
            _state = _state with { RgbG = value };
            RecalculateHSVFromRGB();
            RecalculateHSLFromRGB();
        }
    }

    /// <summary>Gets or sets the blue intensity. Setting it updates the HSV and HSL models.</summary>
    /// <value>Blue intensity from 0 to 1.</value>
    public double RGB_B
    {
        readonly get => _state.RgbB;
        set
        {
            _state = _state with { RgbB = value };
            RecalculateHSVFromRGB();
            RecalculateHSLFromRGB();
        }
    }

    /// <summary>Gets or sets the HSV hue. Setting it also updates the RGB and HSL models.</summary>
    /// <value>The angle in degrees around the color wheel.</value>
    public double HSV_H
    {
        readonly get => _state.HsvH;
        set
        {
            _state = _state with { HsvH = value };
            RecalculateRGBFromHSV();
            RecalculateHSLFromHSV();
        }
    }

    /// <summary>Gets or sets the HSV saturation. Setting it updates the RGB and HSL models.</summary>
    /// <value>Saturation from 0 to 1.</value>
    public double HSV_S
    {
        readonly get => _state.HsvS;
        set
        {
            _state = _state with { HsvS = value };
            RecalculateRGBFromHSV();
            RecalculateHSLFromHSV();
        }
    }

    /// <summary>Gets or sets the HSV brightness. Setting it updates the RGB and HSL models.</summary>
    /// <value>Brightness from 0 to 1.</value>
    public double HSV_V
    {
        readonly get => _state.HsvV;
        set
        {
            _state = _state with { HsvV = value };
            RecalculateRGBFromHSV();
            RecalculateHSLFromHSV();
        }
    }

    /// <summary>Gets or sets the HSL hue. Setting it updates the RGB and HSV models.</summary>
    /// <value>The angle in degrees around the color wheel.</value>
    public double HSL_H
    {
        readonly get => _state.HslH;
        set
        {
            _state = _state with { HslH = value };
            RecalculateRGBFromHSL();
            RecalculateHSVFromHSL();
        }
    }

    /// <summary>Gets or sets the HSL saturation. Setting it updates the RGB and HSV models.</summary>
    /// <value>Saturation from 0 to 1.</value>
    public double HSL_S
    {
        readonly get => _state.HslS;
        set
        {
            _state = _state with { HslS = value };
            RecalculateRGBFromHSL();
            RecalculateHSVFromHSL();
        }
    }

    /// <summary>Gets or sets the HSL lightness. Setting it updates the RGB and HSV models.</summary>
    /// <value>Lightness from 0 (black) to 1 (white).</value>
    public double HSL_L
    {
        readonly get => _state.HslL;
        set
        {
            _state = _state with { HslL = value };
            RecalculateRGBFromHSL();
            RecalculateHSVFromHSL();
        }
    }

    /// <summary>Compares opacity and every stored color component.</summary>
    /// <param name="left">The first color state to compare.</param>
    /// <param name="right">The second color state to compare.</param>
    /// <returns>True if all components match. Otherwise, false.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(ColorState left, ColorState right) => left.Equals(right);

    /// <summary>Checks whether opacity or any stored color component differs.</summary>
    /// <param name="left">The first color state to compare.</param>
    /// <param name="right">The second color state to compare.</param>
    /// <returns>True if any component differs. Otherwise, false.</returns>
    public static bool operator !=(ColorState left, ColorState right) => !left.Equals(right);

    /// <inheritdoc/>
    public readonly bool Equals(ColorState other) =>
        EqualityComparer<double>.Default.Equals(_state.RgbR, other._state.RgbR)
        && EqualityComparer<double>.Default.Equals(_state.RgbG, other._state.RgbG)
        && EqualityComparer<double>.Default.Equals(_state.RgbB, other._state.RgbB)
        && EqualityComparer<double>.Default.Equals(A, other.A)
        && EqualityComparer<double>.Default.Equals(_state.HsvH, other._state.HsvH)
        && EqualityComparer<double>.Default.Equals(_state.HsvS, other._state.HsvS)
        && EqualityComparer<double>.Default.Equals(_state.HsvV, other._state.HsvV)
        && EqualityComparer<double>.Default.Equals(_state.HslH, other._state.HslH)
        && EqualityComparer<double>.Default.Equals(_state.HslS, other._state.HslS)
        && EqualityComparer<double>.Default.Equals(_state.HslL, other._state.HslL);

    /// <inheritdoc/>
    public override readonly bool Equals(object? obj) => obj is ColorState other && Equals(other);

    /// <inheritdoc/>
    public override readonly int GetHashCode() => typeof(ColorState).GetHashCode();

    /// <summary>Sets opacity and the three RGB components. Then it updates the HSV and HSL models.</summary>
    /// <param name="a">Opacity from 0 (transparent) to 1 (opaque).</param>
    /// <param name="r">Red intensity from 0 to 1.</param>
    /// <param name="g">Green intensity from 0 to 1.</param>
    /// <param name="b">Blue intensity from 0 to 1.</param>
    /// <remarks>If the new color has no defined hue or saturation, the affected model keeps that component's existing setting.</remarks>
    public void SetARGB(double a, double r, double g, double b)
    {
        A = a;
        _state = _state with
        {
            RgbR = r,
            RgbG = g,
            RgbB = b,
        };
        RecalculateHSVFromRGB();
        RecalculateHSLFromRGB();
    }

    /// <summary>Updates HSL from RGB. It keeps the stored hue or saturation if the new color does not define it.</summary>
    private void RecalculateHSLFromRGB()
    {
        var (h, s, l) = ColorSpaceHelper.RgbToHsl(_state.RgbR, _state.RgbG, _state.RgbB);
        _state = _state with { HslH = DefinedColorComponent.Or(h, _state.HslH), HslS = DefinedColorComponent.Or(s, _state.HslS), HslL = l };
    }

    /// <summary>Updates HSL from HSV, keeping the stored saturation if the new color does not define it.</summary>
    private void RecalculateHSLFromHSV()
    {
        var (h, s, l) = ColorSpaceHelper.HsvToHsl(_state.HsvH, _state.HsvS, _state.HsvV);
        _state = _state with { HslH = h, HslS = DefinedColorComponent.Or(s, _state.HslS), HslL = l };
    }

    /// <summary>Updates HSV from RGB. It keeps the stored hue or saturation if the new color does not define it.</summary>
    private void RecalculateHSVFromRGB()
    {
        var (h, s, v) = ColorSpaceHelper.RgbToHsv(_state.RgbR, _state.RgbG, _state.RgbB);
        _state = _state with { HsvH = DefinedColorComponent.Or(h, _state.HsvH), HsvS = DefinedColorComponent.Or(s, _state.HsvS), HsvV = v };
    }

    /// <summary>Updates HSV from HSL, keeping the stored saturation if the new color does not define it.</summary>
    private void RecalculateHSVFromHSL()
    {
        var (h, s, v) = ColorSpaceHelper.HslToHsv(_state.HslH, _state.HslS, _state.HslL);
        _state = _state with { HsvH = h, HsvS = DefinedColorComponent.Or(s, _state.HsvS), HsvV = v };
    }

    /// <summary>Updates the three RGB intensities from the stored HSL components.</summary>
    private void RecalculateRGBFromHSL()
    {
        var rgbtuple = ColorSpaceHelper.HslToRgb(_state.HslH, _state.HslS, _state.HslL);
        _state = _state with
        {
            RgbR = rgbtuple.First,
            RgbG = rgbtuple.Second,
            RgbB = rgbtuple.Third,
        };
    }

    /// <summary>Updates the three RGB intensities from the stored HSV components.</summary>
    private void RecalculateRGBFromHSV()
    {
        var rgbtuple = ColorSpaceHelper.HsvToRgb(_state.HsvH, _state.HsvS, _state.HsvV);
        _state = _state with
        {
            RgbR = rgbtuple.First,
            RgbG = rgbtuple.Second,
            RgbB = rgbtuple.Third,
        };
    }
}
