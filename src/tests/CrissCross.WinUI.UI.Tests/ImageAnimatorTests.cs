// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Controls.Decoding;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the animator that draws into an image.</summary>
public sealed class ImageAnimatorTests
{
    /// <summary>The number of frames in the image.</summary>
    private const int Frames = 2;

    /// <summary>An animator made from a stream counts the frames of the image.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateAsync_FromAStream_ReadsTheFrames()
    {
        var builder = new GifBuilder().Header(1, 1, 0x80).ColorTable(Frames);
        _ = builder.Frame(GifFrameDisposalMethod.None, 0, [1]).Frame(GifFrameDisposalMethod.None, 0, [0]).Bytes(0x3B);
        await using var stream = builder.ToStream();
        using var animator = await ImageAnimator.CreateAsync(stream, new(1), new(), false, ControlResourceLimits.Default);
        await Assert.That((animator.FrameCount == Frames)).IsTrue();
    }
}
