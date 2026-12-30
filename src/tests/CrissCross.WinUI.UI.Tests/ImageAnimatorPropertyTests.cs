// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Controls.Decoding;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the animator over images of any length.</summary>
public sealed class ImageAnimatorPropertyTests
{
    /// <summary>The number of colours in the table.</summary>
    private const int Colors = 2;

    /// <summary>The number of generated images.</summary>
    private const int Runs = 10;

    /// <summary>Every frame of the stream is counted.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateAsync_CountsEveryFrame()
    {
        var held = true;

        // The loop stays on the UI thread, where an image has to be made.
        for (var run = 0; run < Runs; run++)
        {
            var frames = Gen.Int[1, 6].Single();
            var builder = new GifBuilder().Header(1, 1, 0x80).ColorTable(Colors);
            for (var frame = 0; frame < frames; frame++)
            {
                _ = builder.Frame(GifFrameDisposalMethod.None, 0, [1]);
            }

            _ = builder.Bytes(0x3B);
            await using var stream = builder.ToStream();
            using var animator = await ImageAnimator.CreateAsync(stream, new(1), new(), false, ControlResourceLimits.Default);
            held &= animator.FrameCount == frames;
        }

        await Assert.That(held).IsTrue();
    }
}
