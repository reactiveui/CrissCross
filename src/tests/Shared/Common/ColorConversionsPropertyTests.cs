// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="ColorConversions"/>.</summary>
public sealed class ColorConversionsPropertyTests
{
    /// <summary>The largest value of a byte channel.</summary>
    private const int Largest = 255;

    /// <summary>How far a channel may move in a round trip.</summary>
    private const double Tolerance = 1E-6D;

    /// <summary>Checks every byte color comes back from HSV and from HSL, straight and by way of the other model.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Colors_RoundTrip()
    {
        var channel = Gen.Int[0, Largest].Select(static value => value / (double)Largest);

        await Assert.That(() => Gen.Select(channel, channel, channel, Drawn.Of).Sample(static (red, green, blue) =>
        {
            var hsv = ColorConversions.RgbToHsv(red, green, blue);
            var hsl = ColorConversions.RgbToHsl(red, green, blue);
            var fromHsv = ColorConversions.HsvToRgb(hsv.Hue, Math.Max(0, hsv.Saturation), hsv.Value);
            var fromHsl = ColorConversions.HslToRgb(hsl.Hue, Math.Max(0, hsl.Saturation), hsl.Lightness);
            return IsSame(fromHsv, red, green, blue) && IsSame(fromHsl, red, green, blue);
        })).ThrowsNothing();
    }

    /// <summary>Compares a converted color with the channels it came from.</summary>
    /// <param name="color">The converted color.</param>
    /// <param name="red">Red.</param>
    /// <param name="green">Green.</param>
    /// <param name="blue">Blue.</param>
    /// <returns><see langword="true"/> when every channel is within the tolerance.</returns>
    private static bool IsSame(RgbColor color, double red, double green, double blue) =>
        Math.Abs(color.Red - red) <= Tolerance && Math.Abs(color.Green - green) <= Tolerance && Math.Abs(color.Blue - blue) <= Tolerance;
}
