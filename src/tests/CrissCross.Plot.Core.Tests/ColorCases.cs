// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks colors against their bits written out and the conversions published for CSS.</summary>
internal static class ColorCases
{
    /// <summary>The full value of a channel.</summary>
    internal const int Full = 255;

    /// <summary>The place of the alpha channel in the bits.</summary>
    internal const long AlphaPlace = 0x1000000L;

    /// <summary>The place of the red channel in the bits.</summary>
    internal const int RedPlace = 0x10000;

    /// <summary>The place of the green channel in the bits.</summary>
    internal const int GreenPlace = 0x100;

    /// <summary>The hues of the wheel, in the twelfths CSS counts in.</summary>
    internal const double Twelfths = 12;

    /// <summary>The sides of the color wheel.</summary>
    internal const double Sides = 6;

    /// <summary>The second kind, color and place.</summary>
    internal const int Second = 2;

    /// <summary>The third kind.</summary>
    internal const int Third = 3;

    /// <summary>The kind that is black.</summary>
    internal const int Black = 4;

    /// <summary>The place of blue in the CSS formula.</summary>
    internal const double BluePlace = 4;

    /// <summary>The place of green in the CSS formula.</summary>
    internal const double GreenShift = 8;

    /// <summary>Where the CSS ramp starts to fall.</summary>
    internal const double Falls = 9;

    /// <summary>Where the CSS ramp starts to rise.</summary>
    internal const double Rises = 3;

    /// <summary>A half.</summary>
    internal const float Half = 0.5F;

    /// <summary>The most a channel may be out by after rounding.</summary>
    internal const double Rounded = 0.51;

    /// <summary>The share by which two numbers may differ and still be the same.</summary>
    internal const double Close = 1e-4;

    /// <summary>The steps between fractions.</summary>
    internal const int Parts = 20;

    /// <summary>The most steps between two colors.</summary>
    internal const int Steps = 8;

    /// <summary>Generates the four channels of a color.</summary>
    internal static readonly Gen<Drawn<byte, byte, byte, byte>> Channels =
        Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, Gen.Byte, Drawn.Of).Select(static input => Drawn.Of(input.First, input.Second, input.Third, input.Fourth));

    /// <summary>Generates a color, often a gray or with a channel at an end.</summary>
    internal static readonly Gen<Drawn<byte, byte, byte, byte>> SampleColors = Gen.Select(Channels, Gen.Int[0, Black + 1], Drawn.Of).Select(static Drawn<byte, byte, byte, byte> (input) =>
    {
        var ((r, g, b, a), kind) = input;
        return kind switch
        {
            0 => new(r, r, r, a),
            1 => new(r, r, b, a),
            Second => new(r, g, g, a),
            Third => new(r, g, r, a),
            Black => new(byte.MinValue, byte.MinValue, byte.MinValue, a),
            _ => new(r, g, b, a),
        };
    });

    /// <summary>Generates a fraction from minus two to two.</summary>
    internal static readonly Gen<float> Fraction = Gen.Int[-Parts - Parts, Parts + Parts].Select(static parts => parts / (float)Parts);

    /// <summary>Checks the bits and text of a color.</summary>
    /// <param name="channels">The channels.</param>
    /// <returns>Whether they are as written out.</returns>
    internal static bool Packs(Drawn<byte, byte, byte, byte> channels)
    {
        var (r, g, b, a) = channels;
        var color = new Color(r, g, b, a);
        var argb = (uint)((a * AlphaPlace) + (r * RedPlace) + (g * GreenPlace) + b);
        var premultiplied = (uint)((a * AlphaPlace) + (r * a / Full * RedPlace) + (g * a / Full * GreenPlace) + (b * a / Full));
        var six = string.Create(CultureInfo.InvariantCulture, $"#{r:X2}{g:X2}{b:X2}");
        var eight = string.Create(CultureInfo.InvariantCulture, $"#{r:X2}{g:X2}{b:X2}{a:X2}");
        return All(
            color.ARGB == argb,
            color.PremultipliedARGB == premultiplied,
            color.R == r,
            color.G == g,
            color.B == b,
            color.A == a,
            Color.FromARGB(argb) == color,
            Color.FromARGB(unchecked((int)argb)) == color,
            color.ToHex() == (a == Full ? six : eight),
            color.ToStringRGB() == six,
            color.ToStringRGBA() == eight,
            Color.FromHex(eight) == color,
            Color.FromHtml(eight[1..]) == color,
            Color.FromHex(six) == new Color(r, g, b),
            Math.Abs(color.Opacity - (a / (double)Full)) < Close,
            color.GetHashCode() == unchecked((int)argb));
    }

    /// <summary>Checks a color goes to the drawing libraries and back.</summary>
    /// <param name="channels">The channels.</param>
    /// <returns>Whether it does.</returns>
    internal static bool Converts(Drawn<byte, byte, byte, byte> channels)
    {
        var (r, g, b, a) = channels;
        var color = new Color(r, g, b, a);
        var drawing = System.Drawing.Color.FromArgb(a, r, g, b);
        var skia = color.ToSKColor();
        return skia == new SKColor(r, g, b, a) && new Color(skia) == color && Color.FromSKColor(skia) == color
            && color.ToSDColor() == drawing && Color.ToColor(color) == drawing && new Color(drawing) == color && Color.FromColor(drawing) == color;
    }

    /// <summary>Checks replacing one channel leaves the rest.</summary>
    /// <param name="channels">The channels.</param>
    /// <returns>Whether it does.</returns>
    internal static bool Replaces(Drawn<byte, byte, byte, byte> channels)
    {
        var (r, g, b, a) = channels;
        var color = new Color(r, g, b, a);
        return color.WithRed(g) == new Color(g, g, b, a) && color.WithGreen(b) == new Color(r, b, b, a) && color.WithBlue(r) == new Color(r, g, r, a)
            && color.Inverted() == new Color((byte)(Full - r), (byte)(Full - g), (byte)(Full - b), a)
            && Color.Gray(r) == new Color(r, r, r);
    }

    /// <summary>Checks lightening and darkening.</summary>
    /// <param name="color">The color.</param>
    /// <param name="amount">The share.</param>
    /// <returns>Whether each channel moves by it.</returns>
    internal static bool Lightens(Color color, float amount)
    {
        var share = Math.Max(-1, Math.Min(1, (double)amount));
        return color.Lighten(amount) == Shaded(color, share) && color.Darken(amount) == Shaded(color, -share)
            && color.Lighten() == Shaded(color, Half) && color.Darken() == Shaded(color, -Half)
            && Matches(color.WithLightness(), FromCss(color.Hue, color.Saturation, Half), Full);
    }

    /// <summary>Checks mixing and the steps between two colors.</summary>
    /// <param name="color">One color.</param>
    /// <param name="other">The other.</param>
    /// <param name="amount">The share.</param>
    /// <param name="steps">The number of steps.</param>
    /// <returns>Whether each channel is its share of the way.</returns>
    internal static bool Mixes(Color color, Color other, float amount, int steps)
    {
        // A share outside nought to one carries on past the colors, stopping at the ends of each channel.
        var mixed = Blend(color, other, amount);
        var array = color.InterpolateArrayRgb(other, steps);
        var even = array.Length == steps && Color.InterpolateRgbArray(color, other, steps)[^1] == array[^1];
        for (var index = 0; even && index < steps; index++)
        {
            even = Alike(array[index], Blend(color, other, steps == 1 ? 0 : index / (steps - 1D)));
        }

        return even && Alike(color.MixedWith(other, amount), mixed) && color.InterpolateRgb(other, amount) == color.MixedWith(other, amount);
    }

    /// <summary>Checks fading, which keeps a clear black apart from black.</summary>
    /// <param name="color">The color.</param>
    /// <param name="amount">The share.</param>
    /// <returns>Whether the alpha is the share.</returns>
    internal static bool Fades(Color color, float amount)
    {
        var within = Math.Max(0, Math.Min(1, (double)amount));
        var faded = (byte)(within * Full);
        var black = color.R == 0 && color.G == 0 && color.B == 0;
        var clear = black && faded < Full ? new Color(1, 1, 1, faded) : new Color(color.R, color.G, color.B, faded);
        return color.WithAlpha(faded) == clear && color.WithAlpha(within) == clear && color.WithOpacity(within) == clear
            && color.WithOpacity().A == (byte)(Full * Half);
    }

    /// <summary>Gets the color a share of the way from one to another.</summary>
    /// <param name="from">The first.</param>
    /// <param name="to">The second.</param>
    /// <param name="share">The share of the way.</param>
    /// <returns>The color.</returns>
    internal static Color Blend(Color from, Color to, double share)
    {
        return new(Between(from.R, to.R), Between(from.G, to.G), Between(from.B, to.B), Between(from.A, to.A));

        byte Between(byte one, byte two) => (byte)Math.Max(0, Math.Min(Full, Math.Floor((one * (1 - share)) + (two * share) + Close)));
    }

    /// <summary>Moves each channel towards white, or towards black by a negative share.</summary>
    /// <param name="color">The color.</param>
    /// <param name="share">The share of the way.</param>
    /// <returns>The shade.</returns>
    internal static Color Shaded(Color color, double share)
    {
        return new(Move(color.R), Move(color.G), Move(color.B), color.A);

        byte Move(byte channel) => share >= 0
            ? (byte)(channel + ((Full - channel) * share))
            : (byte)(channel * (1 + share));
    }

    /// <summary>The CSS rgbToHsl conversion, with the hue as a share of a turn.</summary>
    /// <param name="r">Red.</param>
    /// <param name="g">Green.</param>
    /// <param name="b">Blue.</param>
    /// <returns>Hue, saturation and lightness.</returns>
    internal static Drawn<double, double, double> ToCss(byte r, byte g, byte b)
    {
        var red = r / (double)Full;
        var green = g / (double)Full;
        var blue = b / (double)Full;
        var max = Math.Max(red, Math.Max(green, blue));
        var min = Math.Min(red, Math.Min(green, blue));
        var light = (min + max) * Half;
        var chroma = max - min;
        if (chroma <= 0)
        {
            return new(0, 0, light);
        }

        var saturation = (max - light) / Math.Min(light, 1 - light);
        return new(Place(red, green, blue, chroma) / Sides, saturation, light);
    }

    /// <summary>Gets the place of a color on the six sided wheel.</summary>
    /// <param name="red">Red.</param>
    /// <param name="green">Green.</param>
    /// <param name="blue">Blue.</param>
    /// <param name="chroma">The span of the channels.</param>
    /// <returns>The place.</returns>
    internal static double Place(double red, double green, double blue, double chroma)
    {
        if (red >= green && red >= blue)
        {
            return ((green - blue) / chroma) + (green < blue ? Sides : 0);
        }

        return green >= blue ? ((blue - red) / chroma) + Second : ((red - green) / chroma) + BluePlace;
    }

    /// <summary>The CSS hslToRgb conversion, with the hue as a share of a turn.</summary>
    /// <param name="hue">Hue.</param>
    /// <param name="saturation">Saturation.</param>
    /// <param name="light">Lightness.</param>
    /// <returns>The channels, out of 255.</returns>
    internal static Drawn<double, double, double> FromCss(double hue, double saturation, double light)
    {
        var turn = hue - Math.Floor(hue);
        return new(Channel(0), Channel(GreenShift), Channel(BluePlace));

        double Channel(double n)
        {
            var k = (n + (turn * Twelfths)) % Twelfths;
            var a = saturation * Math.Min(light, 1 - light);
            return (light - (a * Math.Max(-1, Math.Min(Math.Min(k - Rises, Falls - k), 1)))) * Full;
        }
    }

    /// <summary>Checks a color is the published one, but for rounding.</summary>
    /// <param name="actual">The color.</param>
    /// <param name="expected">The published channels.</param>
    /// <param name="alpha">The alpha.</param>
    /// <param name="nearBlack">Whether it is a clear near black, which is nudged off black.</param>
    /// <returns>Whether it is.</returns>
    internal static bool Matches(Color actual, Drawn<double, double, double> expected, int alpha, bool nearBlack = false) =>
        actual.A == alpha
        && (nearBlack || (Math.Abs(actual.R - expected.First) < Rounded && Math.Abs(actual.G - expected.Second) < Rounded && Math.Abs(actual.B - expected.Third) < Rounded));

    /// <summary>Gets whether two colors are the same but for one step of rounding in a channel.</summary>
    /// <param name="first">One color.</param>
    /// <param name="second">The other.</param>
    /// <returns><see langword="true"/> when they are.</returns>
    internal static bool Alike(Color first, Color second) =>
        Math.Abs(first.R - second.R) <= 1 && Math.Abs(first.G - second.G) <= 1 && Math.Abs(first.B - second.B) <= 1 && Math.Abs(first.A - second.A) <= 1;

    /// <summary>Gets whether every check passed.</summary>
    /// <param name="checks">The checks.</param>
    /// <returns><see langword="true"/> when all did.</returns>
    internal static bool All(params ReadOnlySpan<bool> checks) => !checks.Contains(false);

    /// <summary>Gets whether two numbers are the same but for rounding.</summary>
    /// <param name="first">One number.</param>
    /// <param name="second">The other.</param>
    /// <returns><see langword="true"/> when close.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool Near(double first, double second) => Math.Abs(first - second) <= Close;
}
