// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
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
}
