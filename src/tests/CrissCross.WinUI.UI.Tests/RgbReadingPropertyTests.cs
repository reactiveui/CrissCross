// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Extensions;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Extensions;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>RgbReading</c> against the colour conversions of the base library.</summary>
public sealed class RgbReadingPropertyTests
{
    /// <summary>Reading a color as hue based values and back gives the color, to within one unit a channel.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RAndGAndB_ComeBackFromEitherReading() =>
        await Assert.That(AnyRgb.Matches(static (color, _) =>
        {
            var hsl = color.ToHsl();
            var hsv = color.ToHsv();
            return Near(hsl.Hue.FromHslToRgb(hsl.Saturation, hsl.Lightness), color)
                && Near(hsv.Hue.FromHsvToRgb(hsv.Saturation, hsv.Value), color);
        })).IsTrue();

    /// <summary>Gets whether a reading is a color.</summary>
    /// <param name="reading">The reading.</param>
    /// <param name="color">The color.</param>
    /// <returns>Whether every channel is within one unit.</returns>
    private static bool Near(RgbReading reading, Color color) =>
        Math.Abs(reading.R - color.R) <= 1 && Math.Abs(reading.G - color.G) <= 1 && Math.Abs(reading.B - color.B) <= 1;
}
