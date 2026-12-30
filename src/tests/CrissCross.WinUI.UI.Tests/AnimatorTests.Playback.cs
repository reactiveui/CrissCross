// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Media.Animation;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;
using Image = Microsoft.UI.Xaml.Controls.Image;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Controls.Decoding;
using Image = Microsoft.UI.Xaml.Controls.Image;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks an animator that plays in an image.</summary>
public sealed partial class AnimatorTests
{
    /// <summary>The delay of a frame in hundredths of a second.</summary>
    private const int FrameDelay = 2;

    /// <summary>A repeat count that differs from the count of the file.</summary>
    private const int ChangedPasses = 3;

    /// <summary>Rewinding an animation that ran to its end shows the first frame and leaves it paused there.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Rewind_AfterTheRunEnded_StaysPausedOnTheFirstFrame()
    {
        var seen = string.Empty;
        var image = new Image();
        await TestWindow.Show(image, async () =>
        {
            var completed = 0;
            AnimationBehavior.AddAnimationCompletedHandler(image, (_, _) => completed++);
            await using var stream = TwoFrames();
            AnimationBehavior.SetSourceStream(image, stream);
            _ = await TestWindow.WaitUntil(() => completed == 1);
            var animator = AnimationBehavior.GetAnimator(image)!;

            animator.Rewind();
            _ = await TestWindow.WaitUntil(() => animator.IsPaused);
            seen = $"{animator.CurrentFrameIndex} {animator.IsPaused} {animator.IsComplete} {completed}";
            AnimationBehavior.SetSourceStream(image, null);
        });

        await Assert.That(seen).IsEqualTo("0 True False 1");
    }

    /// <summary>A new repeat count restarts a playing animation once, and the same count again does nothing.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task RepeatBehavior_ChangedWhilePlaying_RestartsOnce()
    {
        var seen = string.Empty;
        var image = new Image();
        await TestWindow.Show(image, async () =>
        {
            var started = 0;
            var changes = 0;
            AnimationBehavior.AddAnimationStartedHandler(image, (_, _) => started++);
            await using var stream = TwoFrames();
            AnimationBehavior.SetRepeatBehavior(image, RepeatBehavior.Forever);
            AnimationBehavior.SetSourceStream(image, stream);
            _ = await TestWindow.WaitUntil(() => AnimationBehavior.GetAnimator(image) is { IsPaused: false });
            var animator = AnimationBehavior.GetAnimator(image)!;
            _ = await TestWindow.WaitUntil(() => animator.CurrentFrameIndex == 1);
            animator.CurrentFrameChanged += (_, _) => changes++;

            // The restart reports the first frame before the setter returns, so no timer can add to the count.
            var before = changes;
            AnimationBehavior.SetRepeatBehavior(image, new(ChangedPasses));
            var restarted = changes - before;
            var frame = animator.CurrentFrameIndex;
            before = changes;
            AnimationBehavior.SetRepeatBehavior(image, new(ChangedPasses));
            seen = $"{restarted} {frame} {changes - before} {started}";
            AnimationBehavior.SetSourceStream(image, null);
        });

        await Assert.That(seen).IsEqualTo("1 0 0 1");
    }

    /// <summary>Makes a GIF of two frames that plays once.</summary>
    /// <returns>The GIF.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static MemoryStream TwoFrames() =>
        new GifDrawingBuilder("..")
            .Application("NETSCAPE2.0", 1, 1, 0)
            .Control(GifFrameDisposalMethod.None, FrameDelay)
            .Frame("12")
            .Control(GifFrameDisposalMethod.None, FrameDelay)
            .Frame("34")
            .ToStream();
}
