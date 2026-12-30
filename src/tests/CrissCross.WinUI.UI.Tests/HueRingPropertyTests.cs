// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Interop;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Interop;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <c>HueRing</c>.</summary>
public sealed class HueRingPropertyTests
{
    /// <summary>Turning a hue stays on the circle and turning back returns it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Turn_StaysOnTheCircle() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, 359], Gen.Int[-2000, 2000], Drawn.Of).Sample(static (hue, degrees) =>
        {
            var turned = HueRing.Turn(hue, degrees);
            return turned is >= 0D and < HueRing.DegreesInFullCircle
                && HueRing.Turn(turned, -degrees).CompareTo(hue) == 0;
        })).ThrowsNothing();

    /// <summary>The picture is a ring: its middle and corners are clear.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreatePixels_LeavesTheMiddleAndCornersClear() =>
        await Assert.That(static () => Gen.Int[20, 60].Sample(static size =>
        {
            var pixels = HueRing.CreatePixels(size);
            var half = size >> 1;
            var middle = ((half * size) + half) * HueRing.BytesPerPixel;
            return pixels.Length == size * size * HueRing.BytesPerPixel
                && pixels[HueRing.BytesPerPixel - 1] == 0
                && pixels[middle + HueRing.BytesPerPixel - 1] == 0
                && Array.Exists(pixels, static channel => channel == byte.MaxValue);
        })).ThrowsNothing();
}
