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

/// <summary>Checks <c>HsvReading</c> against the colour conversions of the base library.</summary>
public sealed class HsvReadingPropertyTests
{
    /// <summary>How far a percentage may be from the model, for single precision.</summary>
    private const float Tolerance = 0.01F;

    /// <summary>The whole in percent.</summary>
    private const float Percent = 100F;

    /// <summary>Hue, saturation and value follow the largest and smallest channel.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HueAndSaturationAndValue_FollowTheChannels() =>
        await Assert.That(AnyRgb.Matches(static (color, model) =>
        {
            var reading = color.ToHsv();
            float largest = Math.Max(color.R, Math.Max(color.G, color.B));
            float smallest = Math.Min(color.R, Math.Min(color.G, color.B));
            var saturation = largest > 0F ? (largest - smallest) / largest * Percent : 0F;
            return Math.Abs(reading.Hue - model.GetHue()) <= Tolerance
                && Math.Abs(reading.Saturation - saturation) <= Tolerance
                && Math.Abs(reading.Value - (largest / byte.MaxValue * Percent)) <= Tolerance;
        })).IsTrue();
}
