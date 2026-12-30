// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Controls.Decoding;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Controls.Decoding;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Controls.Decoding;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks how <c>Animator</c> disposes of each frame before drawing the next.</summary>
public sealed partial class AnimatorPropertyTests
{
    /// <summary>Verifies rewinding while paused and playing again leaves one playback loop, not two.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Play_AfterARewindWhilePaused_ShowsEachFrameOnce()
    {
        const int Frames = 4;
        const ushort Delay = 20;
        await using var stream = TestAnimation.Create(Frames, Delay);
        var metadata = await GifDataStream.ReadAsync(stream);
        using var animator = ExposedAnimator.Create(stream, metadata);
        var finished = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        animator.AnimationCompleted += (_, _) => finished.TrySetResult();
        animator.Play();
        animator.Pause();
        List<int> shown = [];
        animator.CurrentFrameChanged += (_, _) => shown.Add(animator.CurrentFrameIndex);
        animator.Rewind();
        animator.Play();
        await Assert.That(await UiWait.Within(finished.Task) && shown.SequenceEqual(Enumerable.Range(0, Frames))).IsTrue();
    }

    /// <summary>Verifies disposing while the frames are loading ends the first frame and reports no error.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_WhileFramesLoad_CancelsTheLoad()
    {
        const int Frames = 3;
        await using var stream = await HeldAnimation(Frames);
        var metadata = await GifDataStream.ReadAsync(stream);
        stream.Position = 0;
        stream.Hold(true);
        var animator = ExposedAnimator.Create(stream, null, metadata);
        var errors = 0;
        animator.Error += (_, _) => errors++;
        var showing = animator.ShowFirstFrameAsync();
        animator.Dispose();
        await Assert.That(await UiWait.Within(showing)).IsTrue();
        await Assert.That(errors).IsEqualTo(0);
    }

    /// <summary>Verifies disposing ends the first frame even when the read under way cannot be canceled.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_WhileAReadCannotBeCanceled_LeavesNoFault()
    {
        const int Frames = 3;
        await using var stream = await HeldAnimation(Frames);
        var metadata = await GifDataStream.ReadAsync(stream);
        stream.Position = 0;
        stream.Hold(false);
        var animator = ExposedAnimator.Create(stream, new(Path.Combine(Path.GetTempPath(), "held.gif")), metadata);
        var showing = animator.ShowFirstFrameAsync();
        animator.Dispose();
        await Assert.That(await UiWait.Within(showing)).IsTrue();
    }

    /// <summary>Verifies an image or frame whose header claims too many pixels is refused before it is allocated.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_OfAnOversizedImage_IsRefused()
    {
        const byte GlobalTableOfFour = 0x81;
        const int Colors = 4;
        const byte Trailer = 0x3B;

        // The largest canvas a header can claim, then a frame larger than a limit its canvas is within.
        HostileGif[] hostile =
        [
            new(ushort.MaxValue, 1, new ControlResourceLimits().MaximumAnimationPixels),
            new(1, ushort.MaxValue, 1),
        ];
        foreach (var (canvas, frame, pixels) in hostile)
        {
            var builder = new GifBuilder().Header(canvas, canvas, GlobalTableOfFour).ColorTable(Colors);
            _ = builder.Frame(GifFrameDisposalMethod.None, 0, new byte[frame]);
            await using var stream = builder.Bytes(Trailer).ToStream();
            var metadata = await GifDataStream.ReadAsync(stream);
            var limits = new ControlResourceLimits { MaximumAnimationPixels = pixels };

            await Assert.That(() => ExposedAnimator.Create(stream, metadata, limits)).Throws<InvalidDataException>();
        }
    }

    /// <summary>Creates an animation in a stream whose reads can be held.</summary>
    /// <param name="frames">The number of frames.</param>
    /// <returns>A task that supplies the stream.</returns>
    private static async Task<HeldStream> HeldAnimation(int frames)
    {
        await using var animation = TestAnimation.Create(frames, 1);
        return new(animation.ToArray());
    }

    /// <summary>An image whose header claims more than it may.</summary>
    /// <param name="Canvas">The side of the canvas.</param>
    /// <param name="Frame">The length of the frame.</param>
    /// <param name="Limit">The pixels allowed.</param>
    private readonly record struct HostileGif(ushort Canvas, ushort Frame, long Limit);
}
