// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Extensions;
#else
using CrissCross.Avalonia.UI.Extensions;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="ColorExtensions"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class ColorExtensionsPropertyTests
{
    /// <summary>The largest change the update methods accept.</summary>
    private const int FullChange = 100;

    /// <summary>The largest change of a color part, in percent.</summary>
    private const float Most = 100F;

    /// <summary>A half opacity.</summary>
    private const double Opacity = 0.5D;

    /// <summary>Any color.</summary>
    private static readonly Gen<Color> Colours = Gen.UInt.Select(Color.FromUInt32);

    /// <summary>Colors of every kind.</summary>
    private static readonly Gen<Color> Colors32 = Gen.UInt.Select(Color.FromUInt32);

    /// <summary>Checks the hexadecimal forms read back as the color they came from.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Hex_ReadsBack()
    {
        Colours.Sample(static color =>
            color.ToHex().FromHex() == color
            && color.ToHexWithoutAlpha().FromHex() == new Color(byte.MaxValue, color.R, color.G, color.B));

        await Assert.That("not a color".FromHex()).IsNull();
    }

    /// <summary>Checks a brush paints with the color and opacity asked for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Brush_HasTheColorAndOpacity()
    {
        Gen.Select(Colours, Gen.Int[0, FullChange], Drawn.Of).Sample(
            static (color, percent) =>
            {
                var opacity = (double)percent / FullChange;
                var brush = color.ToBrush(opacity);
                return color.ToBrush().Color == color
                    && brush.Color == color
                    && BitConverter.DoubleToInt64Bits(brush.Opacity) == BitConverter.DoubleToInt64Bits(opacity);
            },
            threads: 1);

        await Assert.That(Colors.Red.ToBrush().Color).IsEqualTo(Colors.Red);
    }

    /// <summary>Checks each component is the one the color model gives.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Components_MatchTheColorModels()
    {
        Colours.Sample(static color =>
        {
            var hsv = color.ToHsv();
            return color.GetHue().CompareTo(hsv.H) == 0
                && color.GetSaturation().CompareTo(hsv.S) == 0
                && color.GetBrightness().CompareTo(hsv.V) == 0
                && color.GetLuminance().CompareTo(color.ToHsl().L) == 0;
        });

        await Assert.That(Colors.White.GetBrightness()).IsEqualTo(1);
    }

    /// <summary>Checks a change never loses the transparency and never moves the wrong way.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Updates_MoveTheWayAskedAndKeepAlpha()
    {
        Gen.Select(Colours, Gen.Int[0, FullChange], Drawn.Of).Sample(static (color, change) =>
        {
            // Rounding to bytes can move a component by a little.
            const double Tolerance = 0.02;
            var lighter = color.UpdateLuminance(change);
            var brighter = color.UpdateBrightness(change);
            var darker = color.UpdateBrightness(-change);
            var stronger = color.UpdateSaturation(change);
            return lighter.A == color.A
                && brighter.A == color.A
                && stronger.A == color.A
                && lighter.GetLuminance() >= color.GetLuminance() - Tolerance
                && brighter.GetBrightness() >= color.GetBrightness() - Tolerance
                && darker.GetBrightness() <= color.GetBrightness() + Tolerance;
        });

        await Assert.That(static () => Colors.Red.UpdateLuminance(FullChange + 1)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => Colors.Red.UpdateSaturation(-FullChange - 1)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => Colors.Red.UpdateBrightness(FullChange + 1)).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Checks the color helpers against the color's own parts.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ColorExtensions_AgreeWithTheColorParts()
    {
        Gen.Select(Colors32, Gen.Float[-Most, Most], Drawn.Of).Sample(
            static (color, factor) =>
            {
                var hsl = color.ToHsl();
                var hsv = color.ToHsv();
                var parts = Same(color.GetLuminance(), hsl.L) && Same(color.GetBrightness(), hsv.V)
                    && Same(color.GetHue(), hsv.H) && Same(color.GetSaturation(), hsv.S);
                var changed = color.UpdateLuminance(factor) == HslColor.ToRgb(hsl.H, hsl.S, Math.Clamp(hsl.L + (factor / (double)Most), 0, 1), hsl.A)
                    && color.UpdateSaturation(factor) == HslColor.ToRgb(hsl.H, Math.Clamp(hsl.S + (factor / (double)Most), 0, 1), hsl.L, hsl.A)
                    && color.UpdateBrightness(factor) == HsvColor.ToRgb(hsv.H, hsv.S, Math.Clamp(hsv.V + (factor / (double)Most), 0, 1), hsv.A);
                return parts && changed
                    && color.ToBrush().Color == color
                    && Same(color.ToBrush(Opacity).Opacity, Opacity)
                    && color.ToHex().FromHex() == color
                    && color.ToHexWithoutAlpha().FromHex() == Color.FromRgb(color.R, color.G, color.B);
            },
            threads: 1);

        const float over = Most + 1;
        await Assert.That(static () => Colors.Red.UpdateLuminance(over)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => Colors.Red.UpdateSaturation(-over)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => Colors.Red.UpdateBrightness(over)).Throws<ArgumentOutOfRangeException>();
        await Assert.That("not a color".FromHex()).IsNull();
    }

    /// <summary>Compares two numbers bit for bit.</summary>
    /// <param name="left">The first number.</param>
    /// <param name="right">The second number.</param>
    /// <returns><see langword="true"/> when they are the same.</returns>
    private static bool Same(double left, double right) => BitConverter.DoubleToInt64Bits(left) == BitConverter.DoubleToInt64Bits(right);
}
