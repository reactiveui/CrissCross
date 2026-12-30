// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Media.Animation;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Controls.Decoding;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the events of <see cref="BrushAnimator"/>.</summary>
public sealed class BrushAnimatorTests
{
    /// <summary>The delay of a frame in hundredths of a second.</summary>
    private const int FrameDelay = 2;

    /// <summary>A handler hears the frames and the failures while added, and nothing once removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CurrentFrameChangedAndError_AreHeardOnlyWhileAdded()
    {
        await using var stream = new GifDrawingBuilder("..")
            .Control(GifFrameDisposalMethod.None, FrameDelay)
            .Frame("12")
            .Control(GifFrameDisposalMethod.None, FrameDelay)
            .Frame("34")
            .ToStream();

        // The run loops, so that a resumed run always has another frame to draw. A run that plays the GIF once
        // can be on its last frame when it is paused, and then it ends without drawing and without a failure.
        using var animator = await BrushAnimator.CreateAsync(stream, RepeatBehavior.Forever);
        var frames = 0;
        var errors = 0;
        var otherErrors = 0;
        EventHandler changed = (_, _) => frames++;
        EventHandler<AnimationErrorEventArgs> failed = (_, _) => errors++;
        animator.CurrentFrameChanged += changed;
        animator.Error += failed;

        animator.Play();
        var changedWhileAdded = await TestWindow.WaitUntil(() => frames > 0);
        animator.Pause();
        animator.CurrentFrameChanged -= changed;
        var heard = frames;
        await stream.DisposeAsync();
        animator.Play();
        var failedWhileAdded = await TestWindow.WaitUntil(() => errors > 0);

        animator.Error -= failed;
        animator.Error += (_, _) => otherErrors++;
        var reported = errors;
        animator.Rewind();
        animator.Play();
        var failedAgain = await TestWindow.WaitUntil(() => otherErrors > 0);

        await Assert.That(changedWhileAdded).IsTrue();
        await Assert.That(failedWhileAdded).IsTrue();
        await Assert.That(failedAgain).IsTrue();
        await Assert.That(frames).IsEqualTo(heard);
        await Assert.That(errors).IsEqualTo(reported);
    }

    /// <summary>A rewind after the run draws the first frame again, and reports that the stream has gone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Rewind_AfterTheRunAndWithoutTheStream_ReportsARenderingFailure()
    {
        await using var stream = new GifDrawingBuilder("..")
            .Control(GifFrameDisposalMethod.None, FrameDelay)
            .Frame("12")
            .Control(GifFrameDisposalMethod.None, FrameDelay)
            .Frame("34")
            .ToStream();
        using var animator = await BrushAnimator.CreateAsync(stream, new(1));
        var completed = false;
        AnimationErrorKind? kind = null;
        animator.AnimationCompleted += (_, _) => completed = true;
        animator.Error += (_, args) => kind = args.Kind;

        // The completed run leaves the last frame drawn, so the first frame has to be read again.
        animator.Play();
        var finished = await TestWindow.WaitUntil(() => completed);
        await stream.DisposeAsync();
        animator.Rewind();
        var failed = await TestWindow.WaitUntil(() => kind is not null);

        await Assert.That(finished).IsTrue();
        await Assert.That(failed).IsTrue();
        await Assert.That(kind).IsEqualTo(AnimationErrorKind.Rendering);
        await Assert.That(animator.CurrentFrameIndex).IsEqualTo(0);
    }

    /// <summary>A frame that fails because the animator was disposed while it was drawn is not reported.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_WhileAFrameIsDrawn_ReportsNothing()
    {
        await using var stream = new FailingStream(new GifDrawingBuilder("..")
            .Control(GifFrameDisposalMethod.None, FrameDelay)
            .Frame("12")
            .Control(GifFrameDisposalMethod.None, FrameDelay)
            .Frame("34")
            .ToArray());
        using var animator = await BrushAnimator.CreateAsync(stream, new(1));
        var completed = false;
        var errors = 0;
        animator.AnimationCompleted += (_, _) => completed = true;
        animator.Error += (_, _) => errors++;
        animator.Play();
        var finished = await TestWindow.WaitUntil(() => completed);

        // The read disposes the animator and then fails, so the failure always arrives after the disposal.
        stream.BeforeFailing = animator.Dispose;
        animator.Rewind();

        // The failure is handled on this thread after the read, so it has been handled a frame after the read failed.
        var seen = false;
        var settled = await TestWindow.WaitUntil(() =>
        {
            var earlier = seen;
            seen = stream.Failed;
            return earlier;
        });

        await Assert.That(finished).IsTrue();
        await Assert.That(settled).IsTrue();
        await Assert.That(errors).IsEqualTo(0);
    }

    /// <summary>A stream that reads normally until it is told to fail.</summary>
    /// <param name="bytes">The content of the stream.</param>
    private sealed class FailingStream(byte[] bytes) : MemoryStream(bytes)
    {
        /// <summary>Gets or sets what a read does before it fails; null lets reads succeed.</summary>
        internal Action? BeforeFailing { get; set; }

        /// <summary>Gets a value indicating whether a read has failed.</summary>
        internal bool Failed { get; private set; }

        /// <inheritdoc/>
        public override int Read(byte[] buffer, int offset, int count)
        {
            FailWhenTold();
            return base.Read(buffer, offset, count);
        }

        /// <inheritdoc/>
        public override int Read(Span<byte> buffer)
        {
            FailWhenTold();
            return base.Read(buffer);
        }

        /// <inheritdoc/>
        public override int ReadByte()
        {
            FailWhenTold();
            return base.ReadByte();
        }

        /// <summary>Fails the read once a failure was asked for.</summary>
        /// <exception cref="IOException">A failure was asked for.</exception>
        private void FailWhenTold()
        {
            if (BeforeFailing is not { } before)
            {
                return;
            }

            before();
            Failed = true;
            throw new IOException("The test stream failed.");
        }
    }
}
