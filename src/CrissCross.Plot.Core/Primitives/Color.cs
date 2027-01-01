// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SkiaSharp;

namespace CrissCross.Plot;

/// <summary>Represents a red, green, blue, and alpha color.</summary>
[System.Diagnostics.DebuggerDisplay("Color: {R}")]
public readonly struct Color : IEquatable<Color>
{
    /// <summary>The alpha used when none is given.</summary>
    private const byte DefaultAlpha = 255;

    /// <summary>The opacity used when none is given.</summary>
    private const double DefaultOpacity = .5;

    /// <summary>The lightness used when none is given.</summary>
    private const float DefaultLightness = .5F;

    /// <summary>The fraction used when none is given.</summary>
    private const double DefaultFraction = .5F;

    /// <summary>The maximum value representable by a color channel.</summary>
    private const int ByteMaximum = byte.MaxValue;

    /// <summary>The number of digits in a hexadecimal color without an alpha value.</summary>
    private const int OpaqueDigits = 6;

    /// <summary>The number of bits that a hexadecimal digit holds.</summary>
    private const int BitsPerDigit = 4;

    /// <summary>The value of the first hexadecimal digit that is a letter.</summary>
    private const int FirstLetterDigit = 10;

    /// <summary>The half fraction used in color conversions.</summary>
    private const float FractionHalf = 0.5F;

    /// <summary>The one-third fraction used in color conversions.</summary>
    private const float FractionThird = 1F / 3F;

    /// <summary>The two-thirds fraction used in color conversions.</summary>
    private const float FractionTwoThirds = 2F / 3F;

    /// <summary>The one-sixth fraction used in color conversions.</summary>
    private const float FractionSixth = 1F / 6F;

    /// <summary>The value two used in HSL conversions.</summary>
    private const float FractionTwo = 2F;

    /// <summary>The value four used in HSL conversions.</summary>
    private const float FractionFour = 4F;

    /// <summary>The value six used in HSL conversions.</summary>
    private const float FractionSix = 6F;

    /// <summary>Initializes a new instance of the <see cref="Color"/> struct from byte components.</summary>
    /// <param name="red">The red component.</param>
    /// <param name="green">The green component.</param>
    /// <param name="blue">The blue component.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Color(byte red, byte green, byte blue)
        : this(red, green, blue, DefaultAlpha)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="Color"/> struct from byte components.</summary>
    /// <param name="red">The red component.</param>
    /// <param name="green">The green component.</param>
    /// <param name="blue">The blue component.</param>
    /// <param name="alpha">The alpha component.</param>
    public Color(byte red, byte green, byte blue, byte alpha)
    {
        Red = red;
        Green = green;
        Blue = blue;
        Alpha = alpha;
    }

    /// <summary>Initializes a new instance of the <see cref="Color"/> struct from fractional components.</summary>
    /// <param name="red">The red component from 0 to 1.</param>
    /// <param name="green">The green component from 0 to 1.</param>
    /// <param name="blue">The blue component from 0 to 1.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Color(float red, float green, float blue)
        : this(red, green, blue, 1)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="Color"/> struct from fractional components.</summary>
    /// <param name="red">The red component from 0 to 1.</param>
    /// <param name="green">The green component from 0 to 1.</param>
    /// <param name="blue">The blue component from 0 to 1.</param>
    /// <param name="alpha">The alpha component from 0 to 1.</param>
    public Color(float red, float green, float blue, float alpha)
    {
        Red = ToWholeChannel(red * ByteMaximum);
        Green = ToWholeChannel(green * ByteMaximum);
        Blue = ToWholeChannel(blue * ByteMaximum);
        Alpha = ToWholeChannel(alpha * ByteMaximum);
    }

    /// <summary>Initializes a new instance of the <see cref="Color"/> struct from hexadecimal text.</summary>
    /// <param name="hexCode">A hexadecimal color string.</param>
    public Color(string hexCode)
        : this(Hex2Argb(hexCode))
    {
    }

    /// <summary>Initializes a new instance of the <see cref="Color"/> struct from an ARGB value.</summary>
    /// <param name="argb">The unsigned ARGB value.</param>
    public Color(uint argb)
    {
        Alpha = (byte)(argb >> 24);
        Red = (byte)(argb >> 16);
        Green = (byte)(argb >> 8);
        Blue = (byte)argb;
    }

    /// <summary>Initializes a new instance of the <see cref="Color"/> struct from a SkiaSharp color.</summary>
    /// <param name="color">The SkiaSharp color.</param>
    public Color(SKColor color)
    {
        Alpha = color.Alpha;
        Red = color.Red;
        Green = color.Green;
        Blue = color.Blue;
    }

    /// <summary>Initializes a new instance of the <see cref="Color"/> struct from a System.Drawing color.</summary>
    /// <param name="color">The System.Drawing color.</param>
    public Color(System.Drawing.Color color)
    {
        Alpha = color.A;
        Red = color.R;
        Green = color.G;
        Blue = color.B;
    }

    /// <summary>Gets the red component.</summary>
    public byte Red { get; }

    /// <summary>Gets the green component.</summary>
    public byte Green { get; }

    /// <summary>Gets the blue component.</summary>
    public byte Blue { get; }

    /// <summary>Gets the alpha component.</summary>
    public byte Alpha { get; }

    /// <summary>Gets the red component.</summary>
    public byte R => Red;

    /// <summary>Gets the green component.</summary>
    public byte G => Green;

    /// <summary>Gets the blue component.</summary>
    public byte B => Blue;

    /// <summary>Gets the alpha component.</summary>
    public byte A => Alpha;

    /// <summary>Gets the ARGB value.</summary>
    public uint ARGB => ((uint)Alpha << 24)
        | ((uint)Red << 16)
        | ((uint)Green << 8)
        | (uint)Blue;

    /// <summary>Gets the opacity fraction from 0 to 1.</summary>
    public double Opacity => Alpha / (double)ByteMaximum;

    /// <summary>Gets the premultiplied ARGB value.</summary>
    public uint PremultipliedARGB => ((uint)Alpha << 24)
                | ((uint)((byte)((Red * Alpha) / ByteMaximum)) << 16)
                | ((uint)((byte)((Green * Alpha) / ByteMaximum)) << 8)
                | (uint)((byte)((Blue * Alpha) / ByteMaximum));

    /// <summary>Gets luminance as a fraction from 0 to 1.</summary>
    public float Luminance => ToHSL().L;

    /// <summary>Gets hue as a fraction from 0 to 1.</summary>
    public float Hue => ToHSL().H;

    /// <summary>Gets saturation as a fraction from 0 to 1.</summary>
    public float Saturation => ToHSL().S;

    /// <summary>Determines whether two colors have the same ARGB value.</summary>
    /// <param name="a">The first color.</param>
    /// <param name="b">The second color.</param>
    /// <returns><see langword="true"/> when the colors are equal; otherwise, <see langword="false"/>.</returns>
    public static bool operator ==(Color a, Color b) => a.ARGB == b.ARGB;

    /// <summary>Determines whether two colors differ.</summary>
    /// <param name="a">The first color.</param>
    /// <param name="b">The second color.</param>
    /// <returns><see langword="true"/> when the colors differ; otherwise, <see langword="false"/>.</returns>
    public static bool operator !=(Color a, Color b) => a.ARGB != b.ARGB;

    /// <summary>Creates a grayscale color.</summary>
    /// <param name="value">The gray component value.</param>
    /// <returns>The grayscale color.</returns>
    public static Color Gray(byte value) => new(value, value, value);

    /// <summary>Creates a CrissCross.Plot color from a System.Drawing color.</summary>
    /// <param name="color">The System.Drawing color.</param>
    /// <returns>The corresponding CrissCross plot color.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Color FromColor(System.Drawing.Color color) => FromSDColor(color);

    /// <summary>Gets a color from a signed ARGB value.</summary>
    /// <param name="argb">The signed ARGB value.</param>
    /// <returns>The corresponding color.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Color FromARGB(int argb) => FromARGB((uint)argb);

    /// <summary>Gets a color from an unsigned ARGB value.</summary>
    /// <param name="argb">The unsigned ARGB value.</param>
    /// <returns>The corresponding color.</returns>
    public static Color FromARGB(uint argb) => new(argb);

    /// <summary>Creates a color from hexadecimal text.</summary>
    /// <param name="hex">The hexadecimal color text.</param>
    /// <returns>The parsed color.</returns>
    public static Color FromHex(string hex) => new(hex);

    /// <summary>Creates colors from hexadecimal text.</summary>
    /// <param name="hex">The hexadecimal color strings.</param>
    /// <returns>An array of parsed colors.</returns>
    public static Color[] FromHex(IEnumerable<string> hex)
    {
        List<Color> result = [];
        foreach (var hexCode in hex)
        {
            result.Add(FromHex(hexCode));
        }

        return result.ToArray();
    }

    /// <summary>Creates a color from HTML text.</summary>
    /// <param name="html">The HTML color text.</param>
    /// <returns>The parsed color.</returns>
    public static Color FromHtml(string html) => new(html);

    /// <summary>Converts a CrissCross plot color to a System.Drawing color.</summary>
    /// <param name="color">The CrissCross plot color.</param>
    /// <returns>The System.Drawing color.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static System.Drawing.Color ToColor(Color color) => System.Drawing.Color.FromArgb(color.A, color.R, color.G, color.B);

    /// <summary>Creates a CrissCross.Plot color from a SkiaSharp color.</summary>
    /// <param name="skcolor">The SkiaSharp color.</param>
    /// <returns>The corresponding CrissCross plot color.</returns>
    public static Color FromSKColor(SKColor skcolor) => new(skcolor.Red, skcolor.Green, skcolor.Blue, skcolor.Alpha);

    /// <summary>Creates a CrissCross plot color from a System.Drawing color.</summary>
    /// <param name="standardDeviationColor">The System.Drawing color.</param>
    /// <returns>The corresponding CrissCross plot color.</returns>
    public static Color FromSDColor(System.Drawing.Color standardDeviationColor) => new(standardDeviationColor.R, standardDeviationColor.G, standardDeviationColor.B, standardDeviationColor.A);

    /// <summary>Creates a color given hue, saturation, and luminance.</summary>
    /// <param name="hue">Hue from 0 to 1. Other values wrap around the color circle.</param>
    /// <param name="saturation">Saturation from 0 to 1.</param>
    /// <param name="luminosity">Luminance from 0 to 1.</param>
    /// <returns>The converted color.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static Color FromHSL(float hue, float saturation, float luminosity) =>
        FromHSL(hue, saturation, luminosity, 1);

    /// <summary>Creates a color given hue, saturation, and luminance.</summary>
    /// <param name="hue">Hue from 0 to 1. Other values wrap around the color circle.</param>
    /// <param name="saturation">Saturation from 0 to 1.</param>
    /// <param name="luminosity">Luminance from 0 to 1.</param>
    /// <param name="alpha">Alpha from 0 to 1.</param>
    /// <returns>The converted color.</returns>
    public static Color FromHSL(float hue, float saturation, float luminosity, float alpha)
    {
        var upper = luminosity <= FractionHalf ? luminosity * (1F + saturation) : luminosity + saturation - (luminosity * saturation);
        var lower = (FractionTwo * luminosity) - upper;
        return new(
            ToChannel(GetHueShare(hue + FractionThird, lower, upper)),
            ToChannel(GetHueShare(hue, lower, upper)),
            ToChannel(GetHueShare(hue - FractionThird, lower, upper)),
            ToChannel(alpha));
    }

    /// <summary>Creates a random fully saturated middle-luminance color.</summary>
    /// <returns>A random-hue color.</returns>
    public static Color RandomHue()
    {
        var hue = (float)Generate.RandomNumber();
        const float saturation = 1;
        const float luminosity = 0.5F;
        return FromHSL(hue, saturation, luminosity);
    }

    /// <summary>Interpolates between two colors.</summary>
    /// <param name="c1">The first color.</param>
    /// <param name="c2">The second color.</param>
    /// <param name="fraction">The interpolation fraction.</param>
    /// <returns>The interpolated color.</returns>
    public static Color InterpolateRgb(Color c1, Color c2, double fraction) => new(
        InterpolateRgb(c1.R, c2.R, fraction),
        InterpolateRgb(c1.G, c2.G, fraction),
        InterpolateRgb(c1.B, c2.B, fraction),
        InterpolateRgb(c1.A, c2.A, fraction));

    /// <summary>Creates an array of RGB interpolation steps.</summary>
    /// <param name="c1">The first color.</param>
    /// <param name="c2">The second color.</param>
    /// <param name="steps">The number of steps.</param>
    /// <returns>The interpolated colors.</returns>
    public static Color[] InterpolateRgbArray(Color c1, Color c2, int steps)
    {
        if (steps == 1)
        {
            return [c1];
        }

        double lastIndex = steps - 1;
        var array = new Color[steps];
        for (var i = 0; i < steps; ++i)
        {
            array[i] = InterpolateRgb(c1, c2, i / lastIndex);
        }

        return array;
    }

    /// <summary>Interpolates this color with another color.</summary>
    /// <param name="c1">The first color.</param>
    /// <param name="fraction">The interpolation fraction.</param>
    /// <returns>The interpolated color.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Color InterpolateRgb(Color c1, double fraction) => InterpolateRgb(this, c1, fraction);

    /// <summary>Creates an array of RGB interpolation steps between this color and another color.</summary>
    /// <param name="c1">The other color.</param>
    /// <param name="steps">The number of steps.</param>
    /// <returns>The interpolated colors.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Color[] InterpolateArrayRgb(Color c1, int steps) => InterpolateRgbArray(this, c1, steps);

    /// <inheritdoc/>
    public override string ToString() => $"Color {ToHex()} (R={R}, G={G}, B={B}, A={A})";

    /// <inheritdoc/>
    public override int GetHashCode() => (int)ARGB;

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is Color color && Equals(color);

    /// <summary>Determines whether this color equals another color.</summary>
    /// <param name="other">The color to compare.</param>
    /// <returns><see langword="true"/> when the colors are equal; otherwise, <see langword="false"/>.</returns>
    public bool Equals(Color other) => other.ARGB == ARGB;

    /// <summary>Creates a copy with a replacement red component.</summary>
    /// <param name="red">The red component.</param>
    /// <returns>The updated color.</returns>
    public Color WithRed(byte red) => new(red, Green, Blue, Alpha);

    /// <summary>Creates a copy with a replacement green component.</summary>
    /// <param name="green">The green component.</param>
    /// <returns>The updated color.</returns>
    public Color WithGreen(byte green) => new(Red, green, Blue, Alpha);

    /// <summary>Creates a copy with a replacement blue component.</summary>
    /// <param name="blue">The blue component.</param>
    /// <returns>The updated color.</returns>
    public Color WithBlue(byte blue) => new(Red, Green, blue, Alpha);

    /// <summary>Creates a copy with a replacement alpha component.</summary>
    /// <param name="alpha">The alpha component.</param>
    /// <returns>The updated color.</returns>
    public Color WithAlpha(byte alpha)
    {
        // If requesting a semitransparent black, make it slightly non-black
        // to prevent SVG export from rendering the color as opaque.
        return Red == 0 && Green == 0 && Blue == 0 && alpha < ByteMaximum ? new(1, 1, 1, alpha) : new(Red, Green, Blue, alpha);
    }

    /// <summary>Creates a copy with a replacement fractional alpha component.</summary>
    /// <param name="alpha">The alpha fraction from 0 to 1.</param>
    /// <returns>The updated color.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Color WithAlpha(double alpha) => WithAlpha(ToWholeChannel(alpha * ByteMaximum));

    /// <summary>Creates a copy with a replacement opacity.</summary>
    /// <returns>The updated color.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Color WithOpacity() =>
        WithOpacity(DefaultOpacity);

    /// <summary>Creates a copy with a replacement opacity.</summary>
    /// <param name="opacity">The opacity fraction from 0 to 1.</param>
    /// <returns>The updated color.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Color WithOpacity(double opacity) => WithAlpha(ToWholeChannel(opacity * ByteMaximum));

    /// <summary>Creates a copy with replacement luminance.</summary>
    /// <returns>The updated color.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Color WithLightness() =>
        WithLightness(DefaultLightness);

    /// <summary>Creates a copy with replacement luminance.</summary>
    /// <param name="lightness">The luminance fraction from 0 to 1.</param>
    /// <returns>The updated color.</returns>
    public Color WithLightness(float lightness)
    {
        var color = ToHSL();
        return FromHSL(color.H, color.S, Math.Min(Math.Max(lightness, 0F), 1F));
    }

    /// <summary>Lightens the color.</summary>
    /// <returns>The lightened color.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Color Lighten() =>
        Lighten(DefaultFraction);

    /// <summary>Lightens the color.</summary>
    /// <param name="fraction">The fraction to lighten.</param>
    /// <returns>The lightened color.</returns>
    public Color Lighten(double fraction)
    {
        if (fraction < 0)
        {
            return Darken(-fraction);
        }

        fraction = Math.Min(1F, fraction);

        static byte LightenByte(byte color, double amount) => (byte)Math.Min(Math.Max(color + ((ByteMaximum - color) * amount), 0), ByteMaximum);

        var r = LightenByte(R, fraction);
        var g = LightenByte(G, fraction);
        var b = LightenByte(B, fraction);
        return new(r, g, b, Alpha);
    }

    /// <summary>Darkens the color.</summary>
    /// <returns>The darkened color.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Color Darken() =>
        Darken(DefaultFraction);

    /// <summary>Darkens the color.</summary>
    /// <param name="fraction">The fraction to darken.</param>
    /// <returns>The darkened color.</returns>
    public Color Darken(double fraction)
    {
        if (fraction < 0)
        {
            return Lighten(-fraction);
        }

        fraction = Math.Max(0F, 1F - fraction);

        static byte DarkenByte(byte color, double amount) => (byte)Math.Min(Math.Max(color * amount, 0), ByteMaximum);

        var r = DarkenByte(R, fraction);
        var g = DarkenByte(G, fraction);
        var b = DarkenByte(B, fraction);
        return new(r, g, b, Alpha);
    }

    /// <summary>Creates a copy with inverted RGB components.</summary>
    /// <returns>The inverted color.</returns>
    public Color Inverted() => new(
        (byte)(ByteMaximum - R),
        (byte)(ByteMaximum - G),
        (byte)(ByteMaximum - B),
        Alpha);

    /// <summary>Creates a copy with the hue rotated by half a cycle.</summary>
    /// <returns>The hue-inverted color.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Color InvertedHue() => FromHSL(Hue + FractionHalf, Saturation, Luminance).WithAlpha(Alpha);

    /// <summary>Mixes this color with another color.</summary>
    /// <param name="otherColor">The color to mix.</param>
    /// <param name="fraction">The fraction of <paramref name="otherColor"/> to use.</param>
    /// <returns>The mixed color.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Color MixedWith(Color otherColor, double fraction) => InterpolateRgb(otherColor, fraction);

    /// <summary>Returns this color formatted as hexadecimal RGB or RGBA text.</summary>
    /// <returns>A string such as "#6699AA" or "#6699AA42".</returns>
    public string ToHex() => Alpha == ByteMaximum
        ? $"#{R:X2}{G:X2}{B:X2}"
        : $"#{R:X2}{G:X2}{B:X2}{A:X2}";

    /// <summary>Returns this color formatted as hexadecimal RGB text.</summary>
    /// <returns>A string such as "#6699AA".</returns>
    public string ToStringRGB() => $"#{R:X2}{G:X2}{B:X2}";

    /// <summary>Returns this color formatted as hexadecimal RGBA text.</summary>
    /// <returns>A string such as "#6699AAFF".</returns>
    public string ToStringRGBA() => $"#{R:X2}{G:X2}{B:X2}{A:X2}";

    /// <summary>Creates a SkiaSharp color.</summary>
    /// <returns>The SkiaSharp color.</returns>
    public SKColor ToSKColor() => new(Red, Green, Blue, Alpha);

    /// <summary>Creates a System.Drawing color.</summary>
    /// <returns>The System.Drawing color.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public System.Drawing.Color ToSDColor() => System.Drawing.Color.FromArgb(Alpha, Red, Green, Blue);

    /// <summary>Converts hue, saturation, and luminance to this color representation.</summary>
    /// <returns>The hue, saturation, and luminance fractions.</returns>
    public HslColor ToHSL()
    {
        // adapted from http://en.wikipedia.org/wiki/HSL_color_space
        var r = Red / (float)ByteMaximum;
        var g = Green / (float)ByteMaximum;
        var b = Blue / (float)ByteMaximum;

        var max = Math.Max(Math.Max(r, g), b);
        var min = Math.Min(Math.Min(r, g), b);

        float h;
        float s;
        var l = (min + max) / FractionTwo;
        if (l <= 0F)
        {
            return new(0F, 0F, 0F);
        }

        var delta = max - min;
        s = delta;
        if (s <= 0F)
        {
            return new(0F, 0F, l);
        }

        s = l > FractionHalf ? delta / (FractionTwo - max - min) : delta / (max + min);

        h = GetHueSextant(r, g, b, delta) / FractionSix;
        return new(h, s, l);
    }

    /// <summary>Converts a hexadecimal color string to an ARGB value.</summary>
    /// <param name="hex">The hexadecimal color string.</param>
    /// <returns>The ARGB value.</returns>
    private static uint Hex2Argb(string hex)
    {
        var digits = hex.AsSpan(hex[0] == '#' ? 1 : 0);
        if (!TryReadHex(digits, out var rgba))
        {
            return 0;
        }

        return digits.Length == OpaqueDigits
            ? 0xFF000000 | rgba
            : ((rgba & 0xFF) << 24) | (rgba >> 8);
    }

    /// <summary>Reads a hexadecimal number of up to 32 bits.</summary>
    /// <param name="digits">The digits, in either case.</param>
    /// <param name="value">Receives the number, or zero when the text is not one.</param>
    /// <returns><see langword="false"/> when there are no digits, a character is not a digit or the number is too large.</returns>
    private static bool TryReadHex(ReadOnlySpan<char> digits, out uint value)
    {
        value = 0;
        foreach (var character in digits)
        {
            var digit = ReadHexDigit(character);
            if (digit < 0 || value > uint.MaxValue >> BitsPerDigit)
            {
                value = 0;
                return false;
            }

            value = (value << BitsPerDigit) | (uint)digit;
        }

        return !digits.IsEmpty;
    }

    /// <summary>Reads one hexadecimal digit.</summary>
    /// <param name="character">The character.</param>
    /// <returns>The value of the digit, or -1 when the character is not one.</returns>
    private static int ReadHexDigit(char character) => character switch
    {
        >= '0' and <= '9' => character - '0',
        >= 'a' and <= 'f' => character - 'a' + FirstLetterDigit,
        >= 'A' and <= 'F' => character - 'A' + FirstLetterDigit,
        _ => -1,
    };

    /// <summary>Interpolates one color channel between two byte values.</summary>
    /// <param name="b1">The first channel value.</param>
    /// <param name="b2">The second channel value.</param>
    /// <param name="fraction">The interpolation fraction.</param>
    /// <returns>The interpolated channel value.</returns>
    private static byte InterpolateRgb(byte b1, byte b2, double fraction) => b1 < b2
        ? (byte)NumericConversion.Clamp(b1 + ((b2 - b1) * fraction), 0, ByteMaximum)
        : (byte)NumericConversion.Clamp(b2 + ((b1 - b2) * (1D - fraction)), 0, ByteMaximum);

    /// <summary>Gets how much of one color channel a hue has.</summary>
    /// <param name="hue">The hue, moved round the color circle by the channel's position.</param>
    /// <param name="lower">The smallest share a channel can have.</param>
    /// <param name="upper">The largest share a channel can have.</param>
    /// <returns>The channel's share, from 0 to 1.</returns>
    private static float GetHueShare(float hue, float lower, float upper)
    {
        var position = hue - (float)Math.Floor(hue);
        if (position < FractionSixth)
        {
            return lower + ((upper - lower) * position * FractionSix);
        }

        if (position < FractionHalf)
        {
            return upper;
        }

        return position < FractionTwoThirds
            ? lower + ((upper - lower) * (FractionTwoThirds - position) * FractionSix)
            : lower;
    }

    /// <summary>Drops the part of a scaled fraction after the point, held between none and a full channel.</summary>
    /// <param name="scaled">The fraction times the full channel.</param>
    /// <returns>The channel, which is none for a value that is not a number.</returns>
    private static byte ToWholeChannel(double scaled)
    {
        // Converting a number outside a byte gives different channels on different runtimes.
        if (scaled >= ByteMaximum)
        {
            return byte.MaxValue;
        }

        return scaled > 0 ? (byte)scaled : byte.MinValue;
    }

    /// <summary>Changes a share of a color channel to the nearest channel value.</summary>
    /// <param name="share">The share, from 0 to 1.</param>
    /// <returns>The channel value.</returns>
    private static byte ToChannel(float share) => (byte)Math.Round(NumericConversion.Clamp(share, 0F, 1F) * ByteMaximum);

    /// <summary>Gets the hue of a color with some saturation, in sixths of a turn.</summary>
    /// <param name="r">The red share.</param>
    /// <param name="g">The green share.</param>
    /// <param name="b">The blue share.</param>
    /// <param name="delta">The difference between the largest and smallest share.</param>
    /// <returns>The hue, from nought to six.</returns>
    private static float GetHueSextant(float r, float g, float b, float delta)
    {
        if (r > g && r > b)
        {
            return ((g - b) / delta) + (g < b ? FractionSix : 0F);
        }

        return g > b ? ((b - r) / delta) + FractionTwo : ((r - g) / delta) + FractionFour;
    }
}
