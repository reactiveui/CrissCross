// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Extensions;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using Color = Windows.UI.Color;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Extensions;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using Color = Windows.UI.Color;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows.Media;
using CrissCross.Reactive.WPF.UI.Extensions;
using Color = System.Windows.Media.Color;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows.Media;
using CrissCross.WPF.UI.Extensions;
using Color = System.Windows.Media.Color;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the color conversions and adjustments.</summary>
public sealed partial class ColorExtensionsPropertyTests
{
    /// <summary>The allowed difference between two single-precision conversions.</summary>
    internal const float Tolerance = 0.01F;

    /// <summary>The largest percentage adjustment.</summary>
    internal const float Percent = 100F;

    /// <summary>The number of adjustment members that validate their range.</summary>
    internal const int AdjustmentCount = 6;

    /// <summary>A full turn of hue in degrees.</summary>
    private const float Turn = 360F;

    /// <summary>A hue so slightly below zero that it can round up to a full turn.</summary>
    private const float BarelyNegativeHue = -1e-9F;

    /// <summary>The largest generated hue, ten turns.</summary>
    private const float LargestHue = Turn * 10F;

    /// <summary>Half brightness as a percentage.</summary>
    private const float HalfBrightness = 50F;

    /// <summary>The smallest channel half brightness can give.</summary>
    private const int HalfChannel = 127;

    /// <summary>Generates any color.</summary>
    private static readonly Gen<Color> AnyColor = Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, Gen.Byte, Color.FromArgb);

    /// <summary>Generates an adjustment in percentage points, including both ends.</summary>
    private static readonly Gen<float> Adjustment = Gen.Int[0, AdjustmentCount].SelectMany(static pick =>
        pick == 0 ? Gen.OneOf(-Percent, 0F, Percent) : Gen.Float[-Percent, Percent]);

    /// <summary>Verifies HSL matches the definition used by the platform's drawing library.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToHsl_MatchesTheDefinition()
    {
        AnyColor.Sample(static color =>
        {
            var model = System.Drawing.Color.FromArgb(color.R, color.G, color.B);
            var (hue, saturation, lightness) = color.ToHsl();
            return Math.Abs(hue - model.GetHue()) < Tolerance
                && Math.Abs(saturation - (model.GetSaturation() * Percent)) < Tolerance
                && Math.Abs(lightness - (model.GetBrightness() * Percent)) < Tolerance;
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies HSL converts back to the same channels.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FromHslToRgb_ReversesToHsl()
    {
        AnyColor.Sample(static color =>
        {
            var (hue, saturation, lightness) = color.ToHsl();
            var (red, green, blue) = hue.FromHslToRgb(saturation, lightness);
            return Math.Abs(red - color.R) <= 1 && Math.Abs(green - color.G) <= 1 && Math.Abs(blue - color.B) <= 1;
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies HSV converts back to the same channels.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FromHsvToRgb_ReversesToHsv()
    {
        AnyColor.Sample(static color =>
        {
            var (hue, saturation, value) = color.ToHsv();
            return hue is >= 0F and < Turn && hue.FromHsvToRgb(saturation, value) == new RgbReading(color.R, color.G, color.B);
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies any hue, however many turns, gives channels in the byte range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FromHsvToRgb_WithAnyHue_StaysInRange()
    {
        Gen.Select(
                Gen.Int[0, AdjustmentCount].SelectMany(static pick => pick == 0 ? Gen.Const(BarelyNegativeHue) : Gen.Float[-LargestHue, LargestHue]),
                Gen.Float[0F, Percent],
                Gen.Float[HalfBrightness, Percent],
                Drawn.Of)
            .Sample(static (hue, saturation, brightness) =>
            {
                var (red, green, blue) = hue.FromHsvToRgb(saturation, brightness);
                return Math.Max(red, Math.Max(green, blue)) is >= HalfChannel and <= byte.MaxValue
                    && Math.Min(red, Math.Min(green, blue)) >= 0;
            });

        await Task.CompletedTask;
    }

    /// <summary>Verifies adjusting by nothing changes nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Update_ByZero_KeepsTheColor()
    {
        AnyColor.Sample(static color =>
            color.Update(0F) == color
            && color.Update(0F, 0F) == color
            && color.Update(0F, 0F, 0F) == color
            && color.UpdateBrightness(0F) == color
            && IsNear(color.UpdateLuminance(0F), color)
            && IsNear(color.UpdateSaturation(0F), color));

        await Task.CompletedTask;
    }

    /// <summary>Verifies every adjustment keeps the alpha channel and moves in the asked direction.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Update_MovesInTheAskedDirection()
    {
        Gen.Select(AnyColor, Adjustment, Drawn.Of).Sample(static (color, factor) =>
        {
            var luminance = color.UpdateLuminance(factor);
            var brightness = color.UpdateBrightness(factor);
            var saturation = color.UpdateSaturation(factor);
            var all = color.Update(factor, factor, factor);

            // Rounding to bytes can move a result a little against the adjustment.
            return luminance.A == color.A && brightness.A == color.A && saturation.A == color.A && all.A == color.A
                && (luminance.GetLuminance() - color.GetLuminance()) * factor >= -Percent
                && (brightness.GetBrightness() - color.GetBrightness()) * factor >= -Percent;
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies the single-channel getters agree with the conversions.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Getters_AgreeWithTheConversions()
    {
        AnyColor.Sample(static color =>
        {
            var hsv = color.ToHsv();
            return DoubleComparison.AreClose(color.GetHue(), hsv.Hue)
                && DoubleComparison.AreClose(color.GetSaturation(), hsv.Saturation)
                && DoubleComparison.AreClose(color.GetBrightness(), hsv.Value)
                && DoubleComparison.AreClose(color.GetLuminance(), color.ToHsl().Lightness);
        });

        await Task.CompletedTask;
    }

    /// <summary>Says whether two colors differ by at most one step in each channel.</summary>
    /// <param name="left">The first color.</param>
    /// <param name="right">The second color.</param>
    /// <returns>True when the channels are near.</returns>
    private static bool IsNear(Color left, Color right) =>
        Math.Abs(left.R - right.R) <= 1 && Math.Abs(left.G - right.G) <= 1 && Math.Abs(left.B - right.B) <= 1;
}
