// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Extensions;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Extensions;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Extensions;
#else
namespace CrissCross.WPF.UI.Extensions;
#endif

/// <summary>Converts colors to brushes and adjusts hue, saturation, lightness and brightness.</summary>
/// <remarks>HSL means hue, saturation and lightness. HSV means hue, saturation and value, also called brightness.</remarks>
public static partial class ColorExtensions
{
    /// <summary>Provides extension members for <see cref="Color"/>.</summary>
    /// <param name="color">The Color to extend.</param>
    extension(Color color)
    {
        /// <summary>Creates a <see cref="SolidColorBrush"/> from a <see cref="Color"/>.</summary>
        /// <returns>A new brush that uses the original color.</returns>
        public SolidColorBrush ToBrush() => new(color);

        /// <summary>Creates a solid brush with a separate opacity setting.</summary>
        /// <param name="opacity">The brush opacity from 0 for transparent to 1 for opaque.</param>
        /// <returns>A new brush with the supplied opacity and the color's original alpha channel.</returns>
        public SolidColorBrush ToBrush(double opacity) => new() { Color = color, Opacity = opacity };

        /// <summary>Reads the color's lightness in HSL.</summary>
        /// <returns>The lightness as a percentage from 0 to 100.</returns>
        public double GetLuminance() => (double)color.ToHsl().Lightness;

        /// <summary>Reads the color's brightness in HSV.</summary>
        /// <returns>The brightest red, green or blue channel as a percentage from 0 to 100.</returns>
        public double GetBrightness() => (double)color.ToHsv().Value;

        /// <summary>Reads the color's hue in HSV.</summary>
        /// <returns>The hue angle in degrees. Gray returns zero.</returns>
        public double GetHue() => (double)color.ToHsv().Hue;

        /// <summary>Reads the color's saturation in HSV.</summary>
        /// <returns>The saturation as a percentage from 0 to 100.</returns>
        public double GetSaturation() => (double)color.ToHsv().Saturation;

        /// <summary>Adds to the color's lightness in HSL.</summary>
        /// <param name="factor">The change in percentage points, from -100 to 100.</param>
        /// <returns>The adjusted color with the original alpha channel. Lightness is limited to 0 through 100.</returns>
        /// <exception cref="ArgumentOutOfRangeException">The adjustment is outside the allowed range.</exception>
        public Color UpdateLuminance(float factor)
        {
            CrissCross.ControlRules.PercentChange.Require(factor);
            var (hue, saturation, rawLuminance) = color.ToHsl();
            return AdjustedColor.From(color.A, FromHslToRgb(hue, saturation, ToPercentage(rawLuminance + factor)));
        }

        /// <summary>Adds to the color's saturation in HSL.</summary>
        /// <param name="factor">The change in percentage points, from -100 to 100.</param>
        /// <returns>The adjusted color with the original alpha channel. Saturation is limited to 0 through 100.</returns>
        /// <exception cref="ArgumentOutOfRangeException">The adjustment is outside the allowed range.</exception>
        public Color UpdateSaturation(float factor)
        {
            CrissCross.ControlRules.PercentChange.Require(factor);
            var (hue, rawSaturation, brightness) = color.ToHsl();
            return AdjustedColor.From(color.A, FromHslToRgb(hue, ToPercentage(rawSaturation + factor), brightness));
        }

        /// <summary>Adds to the color's brightness in HSV.</summary>
        /// <param name="factor">The change in percentage points, from -100 to 100.</param>
        /// <returns>The adjusted color with the original alpha channel. Brightness is limited to 0 through 100.</returns>
        /// <exception cref="ArgumentOutOfRangeException">The adjustment is outside the allowed range.</exception>
        public Color UpdateBrightness(float factor)
        {
            CrissCross.ControlRules.PercentChange.Require(factor);
            var (hue, saturation, rawBrightness) = color.ToHsv();
            return AdjustedColor.From(color.A, FromHsvToRgb(hue, saturation, ToPercentage(rawBrightness + factor)));
        }

        /// <summary>Adds to the color's brightness without applying a saturation or lightness adjustment.</summary>
        /// <param name="brightnessFactor">The change in percentage points, from -100 to 100.</param>
        /// <returns>The new color with the original alpha channel.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Color Update(float brightnessFactor) => color.Update(brightnessFactor, 0, 0);

        /// <summary>Updates the color brightness and saturation.</summary>
        /// <param name="brightnessFactor">The brightness change in percentage points, from -100 to 100.</param>
        /// <param name="saturationFactor">The saturation change in percentage points, from -100 to 100.</param>
        /// <returns>The new color with the original alpha channel.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Color Update(float brightnessFactor, float saturationFactor) =>
            color.Update(brightnessFactor, saturationFactor, 0);

        /// <summary>Adjusts brightness and saturation in HSV, then applies a lightness adjustment in HSL if requested.</summary>
        /// <param name="brightnessFactor">The brightness change in percentage points, from -100 to 100.</param>
        /// <param name="saturationFactor">The saturation change in percentage points, from -100 to 100.</param>
        /// <param name="luminanceFactor">The lightness change in percentage points, from -100 to 100. Zero skips the HSL step.</param>
        /// <returns>The new color with the original alpha channel.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Any adjustment is outside the allowed range.</exception>
        public Color Update(float brightnessFactor, float saturationFactor, float luminanceFactor)
        {
            CrissCross.ControlRules.PercentChange.Require(brightnessFactor);
            CrissCross.ControlRules.PercentChange.Require(saturationFactor);
            CrissCross.ControlRules.PercentChange.Require(luminanceFactor);

            var (hue, rawSaturation, rawBrightness) = color.ToHsv();

            var adjusted = AdjustedColor.From(
                color.A,
                FromHsvToRgb(hue, ToPercentage(rawSaturation + saturationFactor), ToPercentage(rawBrightness + brightnessFactor)));

            if (luminanceFactor == 0)
            {
                return adjusted;
            }

            var reading = adjusted.ToHsl();
            var lightened = ToPercentage(reading.Lightness + luminanceFactor);

            return AdjustedColor.From(color.A, FromHslToRgb(reading.Hue, reading.Saturation, lightened));
        }

        /// <summary>Converts color bytes to hue, saturation and lightness without using the alpha channel.</summary>
        /// <returns>The hue angle in degrees, followed by saturation and lightness as percentages.</returns>
        public HslReading ToHsl()
        {
            var max = Math.Max(color.R, Math.Max(color.G, color.B));
            var min = Math.Min(color.R, Math.Min(color.G, color.B));
            var lightness = (max + min) / ByteMax / LightnessAverageDivisor;

            if (max == min)
            {
                return new(0F, 0F, lightness * MaximumPercentage);
            }

            var saturation = (max - min) / ByteMax / (1F - Math.Abs((LightnessAverageDivisor * lightness) - 1F));

            return new(ToHueAngle(color, max, min), Math.Min(saturation, 1F) * MaximumPercentage, lightness * MaximumPercentage);
        }

        /// <summary>Converts color bytes to hue, saturation and brightness without using the alpha channel.</summary>
        /// <returns>The hue angle in degrees, followed by saturation and brightness as percentages.</returns>
        public HsvReading ToHsv()
        {
            var max = Math.Max(color.R, Math.Max(color.G, color.B));
            var min = Math.Min(color.R, Math.Min(color.G, color.B));
            var value = max / ByteMax * MaximumPercentage;

            return max == min
                ? new(0F, 0F, value)
                : new HsvReading(ToHueAngle(color, max, min), (max - min) / (float)max * MaximumPercentage, value);
        }
    }

    /// <summary>Converts hue and two color components to red, green and blue channels.</summary>
    /// <param name="hue">The hue angle in degrees.</param>
    extension(float hue)
    {
        /// <summary>Converts hue, saturation and lightness to red, green and blue channels.</summary>
        /// <param name="saturation">The saturation percentage.</param>
        /// <param name="lightness">The lightness percentage.</param>
        /// <returns>The red, green and blue channel integers. This method does not clamp them to byte range.</returns>
        public RgbReading FromHslToRgb(float saturation, float lightness)
        {
            if (Math.Abs(saturation) <= ColorComparisonTolerance)
            {
                var color = ToHsvChannel(lightness / MaximumPercentage);

                return new(color, color, color);
            }

            lightness /= MaximumPercentage;
            saturation /= MaximumPercentage;

            var hueAngle = hue / FullHueAngle;

            return new(
                CalcHslChannel(hueAngle + OneThirdHue, saturation, lightness),
                CalcHslChannel(hueAngle, saturation, lightness),
                CalcHslChannel(hueAngle - OneThirdHue, saturation, lightness));
        }

        /// <summary>Converts hue, saturation and brightness to red, green and blue channels.</summary>
        /// <param name="saturation">The saturation percentage. Near-zero values give a gray.</param>
        /// <param name="brightness">The brightness percentage.</param>
        /// <returns>The three channel integers. With percentages from 0 to 100, they range from 0 to 255.</returns>
        public RgbReading FromHsvToRgb(float saturation, float brightness)
        {
            if (Math.Abs(saturation) <= ColorComparisonTolerance)
            {
                var channel = ToHsvChannel(brightness / MaximumPercentage);

                return new(channel, channel, channel);
            }

            var normalizedHue = hue / FullHueAngle;
            brightness /= MaximumPercentage;
            saturation /= MaximumPercentage;

            var hueAngle = (normalizedHue - (float)Math.Floor(normalizedHue)) * HueSectorCount % HueSectorCount;
            var f = hueAngle - (float)Math.Floor(hueAngle);

            var p = brightness * (1.0F - saturation);
            var q = brightness * (1.0F - (saturation * f));
            var t = brightness * (1.0F - (saturation * (1.0F - f)));

            var levels = (int)hueAngle switch
            {
                0 => new(brightness, t, p),
                1 => new(q, brightness, p),
                BlueHueSector => new(p, brightness, t),
                MagentaHueSector => new(p, q, brightness),
                RedHueSector => new(t, p, brightness),
                _ => new RgbLevels(brightness, p, q),
            };

            return new(ToHsvChannel(levels.Red), ToHsvChannel(levels.Green), ToHsvChannel(levels.Blue));
        }
    }

    /// <summary>Calculates one color channel from its position in the hue rotation.</summary>
    /// <param name="color">The hue fraction for the channel, offset by a third of a turn for red or blue.</param>
    /// <param name="saturation">The saturation fraction from 0 to 1.</param>
    /// <param name="lightness">The lightness fraction from 0 to 1.</param>
    /// <returns>The resulting channel as an integer scaled to the byte range.</returns>
    private static int CalcHslChannel(float color, float saturation, float lightness)
    {
        float num1;
        float num2;

        if (color > 1)
        {
            color--;
        }

        if (color < 0)
        {
            color++;
        }

        num1 =
            lightness < NormalizedMidpoint
                ? lightness * (1F + saturation)
                : lightness + saturation - (lightness * saturation);

        num2 = lightness + lightness - num1;

        if (color * HueSectorCount < 1)
        {
            return ToHsvChannel(num2 + ((num1 - num2) * HueSectorCount * color));
        }

        if (color + color < 1)
        {
            return ToHsvChannel(num1);
        }

        return color * HslUpperSegmentScale < HslUpperSegmentBoundary
            ? ToHsvChannel(num2 + ((num1 - num2) * (TwoThirdsHue - color) * HueSectorCount))
            : ToHsvChannel(num2);
    }

    /// <summary>Works out the hue angle of a color that is not gray.</summary>
    /// <param name="color">The color.</param>
    /// <param name="max">The largest of the red, green and blue channels.</param>
    /// <param name="min">The smallest of the red, green and blue channels.</param>
    /// <returns>The hue in degrees, from 0 up to 360.</returns>
    private static float ToHueAngle(Color color, byte max, byte min)
    {
        float delta = max - min;
        var sector = max switch
        {
            _ when max == color.R => (color.G - color.B) / delta,
            _ when max == color.G => GreenHueOffset + ((color.B - color.R) / delta),
            _ => BlueHueOffset + ((color.R - color.G) / delta),
        };

        return (sector < 0F ? sector + HueSectorCount : sector) * HueSectorAngle;
    }
}
