// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Media;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.UIExtensions;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.UIExtensions;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the color that <c>TruncatedColor</c> builds from components.</summary>
public sealed class TruncatedColorTests
{
    /// <summary>The fraction of a channel is dropped, not rounded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task From_AComponentBetweenTwoBytes_DropsTheFraction()
    {
        const double almostFull = 0.999D;
        const double half = 0.5D;
        const byte belowFull = 254;
        const byte belowHalf = 127;

        await Assert.That(TruncatedColor.From(1D, new(almostFull, half, 0D)))
            .IsEqualTo(Color.FromArgb(byte.MaxValue, belowFull, belowHalf, 0));
    }

    /// <summary>Every channel that came from a byte keeps it, give or take the dropped fraction.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task From_ComponentsOfBytes_GivesThoseBytes()
    {
        Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, Gen.Byte, Drawn.Of).Sample(static (a, r, g, b) =>
        {
            var color = TruncatedColor.From(
                a / (double)byte.MaxValue,
                new(r / (double)byte.MaxValue, g / (double)byte.MaxValue, b / (double)byte.MaxValue));
            return Math.Abs(color.A - a) <= 1 && Math.Abs(color.R - r) <= 1 && Math.Abs(color.G - g) <= 1 && Math.Abs(color.B - b) <= 1;
        });

        await Task.CompletedTask;
    }
}
