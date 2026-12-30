// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the size limits of animated images.</summary>
public sealed class GifLimitsPropertyTests
{
    /// <summary>Verifies frames are cached only while all of them together fit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FitsCache_CountsEveryFrame()
    {
        const int Side = 100;
        const int SeveralFrames = 4;
        var sizes = Gen.Select(Gen.Int[0, Side], Gen.Int[0, Side], static (width, height) => new GifFrameSize(width, height));
        Gen.Select(sizes.Array[0, 20], Gen.Long[0, Side * Side * SeveralFrames], Drawn.Of).Sample(
            static (frames, limit) =>
            {
                var total = 0L;
                foreach (var frame in frames)
                {
                    total += frame.Width * frame.Height;
                }

                return GifLimits.FitsCache(frames, static frame => frame, limit) == total <= limit;
            });
        await Task.CompletedTask;
    }
}
