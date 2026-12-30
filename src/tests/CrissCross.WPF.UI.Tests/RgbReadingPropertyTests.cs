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

/// <summary>Properties of <see cref="RgbReading"/>.</summary>
public sealed class RgbReadingPropertyTests
{
    /// <summary>Each channel is reported as it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Channels_AreWhatTheyWereGiven() =>
        await Assert.That(static () => Gen.Select(Gen.Int, Gen.Int, Gen.Int, Drawn.Of).Sample(static (red, green, blue) =>
        {
            RgbReading reading = new(red, green, blue);
            return reading.R == red && reading.G == green && reading.B == blue;
        })).ThrowsNothing();
}
