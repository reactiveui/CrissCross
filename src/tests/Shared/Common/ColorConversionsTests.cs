// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="ColorConversions"/>.</summary>
public sealed class ColorConversionsTests
{
    /// <summary>A channel half way along its range.</summary>
    private const double Middle = 0.5D;

    /// <summary>The hue of blue, in degrees.</summary>
    private const double BlueHue = 240D;

    /// <summary>Checks a primary color has the hue of the standard color wheel.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Blue_IsTwoThirdsRoundTheWheel()
    {
        await Assert.That(ColorConversions.RgbToHsv(0, 0, 1)).IsEqualTo(new(BlueHue, 1D, 1D));
        await Assert.That(ColorConversions.RgbToHsl(0, 0, 1)).IsEqualTo(new(BlueHue, 1D, Middle));
        await Assert.That(ColorConversions.HsvToRgb(BlueHue, 1, 1)).IsEqualTo(new(0D, 0D, 1D));
        await Assert.That(ColorConversions.HslToRgb(BlueHue, 1, Middle)).IsEqualTo(new(0D, 0D, 1D));
    }

    /// <summary>Checks black and gray have no hue, and an undefined channel keeps the stored one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Grays_HaveNoHue()
    {
        const double None = ColorConversions.Undefined;

        await Assert.That(ColorConversions.RgbToHsv(0, 0, 0)).IsEqualTo(new(None, None, 0D));
        await Assert.That(ColorConversions.RgbToHsl(0, 0, 0)).IsEqualTo(new(None, None, 0D));
        await Assert.That(ColorConversions.RgbToHsl(Middle, Middle, Middle)).IsEqualTo(new(None, 0D, Middle));
        await Assert.That(ColorConversions.HsvToHsl(0, 0, 1).Saturation).IsEqualTo(None);
        await Assert.That(ColorConversions.HslToHsv(0, 0, 0).Saturation).IsEqualTo(None);
        await Assert.That(ColorConversions.Or(None, Middle)).IsEqualTo(Middle);
        await Assert.That(ColorConversions.Or(1D, Middle)).IsEqualTo(1D);
    }
}
