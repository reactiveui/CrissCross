// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Extensions;
#else
using CrissCross.WPF.UI.Extensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of <see cref="HslReading"/>.</summary>
public sealed class HslReadingPropertyTests
{
    /// <summary>Each channel is reported as it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Channels_AreWhatTheyWereGiven() =>
        await Assert.That(static () => Gen.Select(Gen.Float, Gen.Float, Gen.Float, Drawn.Of).Sample(static (hue, saturation, lightness) =>
        {
            HslReading reading = new(hue, saturation, lightness);
            return reading.Hue.CompareTo(hue) == 0 && reading.Saturation.CompareTo(saturation) == 0 && reading.Lightness.CompareTo(lightness) == 0;
        })).ThrowsNothing();
}
