// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using CsCheck;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
#endif

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the size limits of animated images.</summary>
public sealed class GifLimitsPropertyTests
{
    /// <summary>The largest side a GIF header can claim.</summary>
    private const int LargestSide = ushort.MaxValue;

    /// <summary>Verifies exactly the images within the pixel limit are accepted, without overflow.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EnsurePixels_AcceptsOnlyImagesWithinTheLimit()
    {
        Gen.Select(Gen.Int[0, LargestSide], Gen.Int[0, LargestSide], Gen.Long[1, long.MaxValue], Drawn.Of).Sample(
            static (width, height, limit) =>
            {
                try
                {
                    GifLimits.EnsurePixels(width, height, limit);
                    return (long)width * height <= limit;
                }
                catch (InvalidDataException)
                {
                    return (long)width * height > limit;
                }
            });
        await Task.CompletedTask;
    }

    /// <summary>Verifies the largest image a header can claim is refused at the default limit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EnsurePixels_RefusesTheLargestHeader() =>
        await Assert.That(static () => GifLimits.EnsurePixels(LargestSide, LargestSide, new ControlResourceLimits().MaximumAnimationPixels))
            .Throws<InvalidDataException>();

    /// <summary>Verifies frames are cached only while all of them together fit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FitsCache_CountsEveryFrame()
    {
        const int Side = 100;
        const int SeveralFrames = 4;
        Gen.Select(
                Gen.Select(
                    Gen.Int[0, Side],
                    Gen.Int[0, Side],
                    static (firstNumber, secondNumber) => new WidthAndHeight(firstNumber, secondNumber)).Array[0, 20],
                Gen.Long[0, Side * Side * SeveralFrames],
                Drawn.Of).Sample(
            static (frames, limit) =>
            {
                var total = 0L;
                foreach (var (width, height) in frames)
                {
                    total += width * height;
                }

                return GifLimits.FitsCache(frames, static frame => new(frame.Width, frame.Height), limit) == total <= limit;
            });
        await Task.CompletedTask;
    }
}
