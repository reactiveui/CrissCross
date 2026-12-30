// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of <see cref="RgbColorComponents"/>.</summary>
public sealed class RgbColorComponentsPropertyTests
{
    /// <summary>Each channel is reported as it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Channels_AreWhatTheyWereGiven() =>
        await Assert.That(static () => Gen.Select(Gen.Double, Gen.Double, Gen.Double, Drawn.Of).Sample(static (red, green, blue) =>
        {
            RgbColorComponents components = new(red, green, blue);
            return components.Red.CompareTo(red) == 0 && components.Green.CompareTo(green) == 0 && components.Blue.CompareTo(blue) == 0;
        })).ThrowsNothing();
}
