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

/// <summary>Checks <c>HslReading</c> against the colour conversions of the base library.</summary>
public sealed class HslReadingPropertyTests
{
    /// <summary>How far a percentage may be from the model, for single precision.</summary>
    private const float Tolerance = 0.01F;

    /// <summary>The whole in percent.</summary>
    private const float Percent = 100F;

    /// <summary>Hue, saturation and lightness agree with the base library for every color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HueAndSaturationAndLightness_AgreeWithTheBaseLibrary() =>
        await Assert.That(AnyRgb.Matches(static (color, model) =>
        {
            var reading = color.ToHsl();
            return Math.Abs(reading.Hue - model.GetHue()) <= Tolerance
                && Math.Abs(reading.Saturation - (model.GetSaturation() * Percent)) <= Tolerance
                && Math.Abs(reading.Lightness - (model.GetBrightness() * Percent)) <= Tolerance;
        })).IsTrue();
}
