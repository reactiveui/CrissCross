// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace CrissCross.ControlRules;

/// <summary>
/// Converts colors between the RGB, HSV and HSL models. Red, green, blue, saturation, value and lightness are in the range
/// 0 to 1, and hue is in degrees from 0 to less than 360. A channel with no meaningful value is <see cref="Undefined"/>.
/// </summary>
internal static class ColorConversions
{
    /// <summary>Marks a hue or saturation that a gray or black color does not have.</summary>
    internal const double Undefined = -1D;

    /// <summary>How close two channels must be to count as the same.</summary>
    private const double Tolerance = 1E-10D;

    /// <summary>The degrees in a full turn of the color wheel.</summary>
    private const double FullCircle = 360D;

    /// <summary>The degrees of one of the six hue sectors.</summary>
    private const double SectorDegrees = 60D;

    /// <summary>The number of hue sectors.</summary>
    private const double Sectors = 6D;

    /// <summary>The sector offset of hues that follow green.</summary>
    private const double GreenOffset = 2D;

    /// <summary>The sector offset of hues that follow blue.</summary>
    private const double BlueOffset = 4D;

    /// <summary>The part of a turn at which green lies.</summary>
    private const double OneThird = 1D / 3D;

    /// <summary>The part of a turn at which blue lies.</summary>
    private const double TwoThirds = 2D / 3D;

    /// <summary>Half of the range of a channel.</summary>
    private const double Half = 0.5D;

    /// <summary>The number of channels that lightness averages.</summary>
    private const double Two = 2D;

    /// <summary>The sector from green to cyan.</summary>
    private const int GreenCyanSector = 2;

    /// <summary>The sector from cyan to blue.</summary>
    private const int CyanBlueSector = 3;

    /// <summary>The sector from blue to purple.</summary>
    private const int BluePurpleSector = 4;

    /// <summary>Chooses a converted channel, or the stored one when the conversion has no answer.</summary>
    /// <param name="converted">The converted channel.</param>
    /// <param name="stored">The channel held before.</param>
    /// <returns>The channel to hold.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double Or(double converted, double stored) => AreClose(converted, Undefined) ? stored : converted;

    /// <summary>Converts RGB to HSV.</summary>
    /// <param name="red">Red.</param>
    /// <param name="green">Green.</param>
    /// <param name="blue">Blue.</param>
    /// <returns>Hue, saturation and value. Black has no hue or saturation; other grays have no hue.</returns>
    internal static HsvColor RgbToHsv(double red, double green, double blue)
    {
        var min = Math.Min(red, Math.Min(green, blue));
        var max = Math.Max(red, Math.Max(green, blue));
        if (AreClose(max, 0D))
        {
            return new(Undefined, Undefined, max);
        }

        var delta = max - min;
        var sector = max switch
        {
            _ when AreClose(red, max) => (green - blue) / delta,
            _ when AreClose(green, max) => GreenOffset + ((blue - red) / delta),
            _ => BlueOffset + ((red - green) / delta),
        };

        var hue = sector * SectorDegrees;
        if (hue < 0)
        {
            hue += FullCircle;
        }

        return new(double.IsNaN(hue) ? Undefined : hue, delta / max, max);
    }

    /// <summary>Converts RGB to HSL.</summary>
    /// <param name="red">Red.</param>
    /// <param name="green">Green.</param>
    /// <param name="blue">Blue.</param>
    /// <returns>Hue, saturation and lightness. Black has no hue or saturation; other grays have no hue.</returns>
    internal static HslColor RgbToHsl(double red, double green, double blue)
    {
        var min = Math.Min(Math.Min(red, green), blue);
        var max = Math.Max(Math.Max(red, green), blue);
        var delta = max - min;
        var lightness = (max + min) / Two;
        if (AreClose(max, 0D))
        {
            return new(Undefined, Undefined, 0D);
        }

        if (AreClose(delta, 0D))
        {
            return new(Undefined, 0D, lightness);
        }

        var saturation = lightness <= Half ? delta / (max + min) : delta / (Two - max - min);
        var turn = max switch
        {
            _ when AreClose(red, max) => (green - blue) / Sectors / delta,
            _ when AreClose(green, max) => OneThird + ((blue - red) / Sectors / delta),
            _ => TwoThirds + ((red - green) / Sectors / delta),
        };

        if (turn < 0)
        {
            turn++;
        }

        return new(turn * FullCircle, saturation, lightness);
    }

    /// <summary>Converts HSV to RGB.</summary>
    /// <param name="hue">Hue.</param>
    /// <param name="saturation">Saturation.</param>
    /// <param name="value">Value.</param>
    /// <returns>Red, green and blue.</returns>
    internal static RgbColor HsvToRgb(double hue, double saturation, double value)
    {
        if (AreClose(saturation, 0D))
        {
            return new(value, value, value);
        }

        var position = (hue >= FullCircle ? 0D : hue) / SectorDegrees;
        var sector = (int)position;
        var fraction = position - sector;
        var low = value * (1 - saturation);
        var falling = value * (1 - (saturation * fraction));
        var rising = value * (1 - (saturation * (1 - fraction)));

        return sector switch
        {
            0 => new(value, rising, low),
            1 => new(falling, value, low),
            GreenCyanSector => new(low, value, rising),
            CyanBlueSector => new(low, falling, value),
            BluePurpleSector => new(rising, low, value),
            _ => new(value, low, falling),
        };
    }

    /// <summary>Converts HSV to HSL.</summary>
    /// <param name="hue">Hue.</param>
    /// <param name="saturation">Saturation.</param>
    /// <param name="value">Value.</param>
    /// <returns>Hue, saturation and lightness. Black and white have no saturation.</returns>
    internal static HslColor HsvToHsl(double hue, double saturation, double value)
    {
        var lightness = value * (1 - (saturation / Two));
        var converted = AreClose(lightness, 0D) || AreClose(lightness, 1D)
            ? Undefined
            : (value - lightness) / Math.Min(lightness, 1 - lightness);
        return new(hue, converted, lightness);
    }

    /// <summary>Converts HSL to RGB.</summary>
    /// <param name="hue">Hue.</param>
    /// <param name="saturation">Saturation.</param>
    /// <param name="lightness">Lightness.</param>
    /// <returns>Red, green and blue.</returns>
    internal static RgbColor HslToRgb(double hue, double saturation, double lightness)
    {
        var turned = hue >= FullCircle ? 0D : hue;
        var sector = (int)(turned / SectorDegrees);
        var fraction = (turned - (SectorDegrees * sector)) / SectorDegrees;
        var high = lightness < Half ? lightness * (1 + saturation) : lightness + saturation - (lightness * saturation);
        var low = (Two * lightness) - high;
        var delta = high - low;
        var rising = (delta * fraction) + low;
        var falling = (delta * (1 - fraction)) + low;

        return sector switch
        {
            0 => new(high, rising, low),
            1 => new(falling, high, low),
            GreenCyanSector => new(low, high, rising),
            CyanBlueSector => new(low, falling, high),
            BluePurpleSector => new(rising, low, high),
            _ => new(high, low, falling),
        };
    }

    /// <summary>Converts HSL to HSV.</summary>
    /// <param name="hue">Hue.</param>
    /// <param name="saturation">Saturation.</param>
    /// <param name="lightness">Lightness.</param>
    /// <returns>Hue, saturation and value. Black has no saturation.</returns>
    internal static HsvColor HslToHsv(double hue, double saturation, double lightness)
    {
        var value = lightness + (saturation * Math.Min(lightness, 1 - lightness));
        return new(hue, AreClose(value, 0D) ? Undefined : Two * (1 - (lightness / value)), value);
    }

    /// <summary>Checks whether two channels are the same.</summary>
    /// <param name="left">One channel.</param>
    /// <param name="right">The other channel.</param>
    /// <returns><see langword="true"/> when they are within the tolerance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool AreClose(double left, double right) => Math.Abs(left - right) <= Tolerance;
}
