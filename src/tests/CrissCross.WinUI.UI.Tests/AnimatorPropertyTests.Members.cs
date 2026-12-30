// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using GifDataStream = CrissCross.Reactive.WinUI.UI.Controls.Decoding.GifDataStream;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using GifDataStream = CrissCross.WinUI.UI.Controls.Decoding.GifDataStream;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>Animator</c>.</summary>
public sealed class AnimatorPropertyTests
{
    /// <summary>Each notification reaches its subscribers with the source of the animation.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnimationSourceAndAnimationStartedAndOnAnimationStartedAndOnAnimationCompletedAndOnCurrentFrameChangedAndOnError_ReachSubscribers()
    {
        await using var stream = TestAnimation.Create(1, 1);
        var metadata = await GifDataStream.ReadAsync(stream);
        using var animator = ExposedAnimator.Create(stream, metadata);
        List<object?> sources = [];
        Exception? reported = null;
        var frames = 0;
        animator.AnimationStarted += (_, args) => sources.Add(args.Source);
        animator.AnimationCompleted += (_, args) => sources.Add(args.Source);
        animator.CurrentFrameChanged += (_, _) => frames++;
        animator.Error += (_, args) => reported = args.Exception;
        var failure = new InvalidOperationException("failure");
        animator.ExposedNotify(failure);
        await Assert.That((sources.Count == 2 && sources.TrueForAll(source => ReferenceEquals(source, animator))
                && frames == 1 && ReferenceEquals(reported, failure))).IsTrue();
    }

    /// <summary>A new animator of a stream has not finished, can be paused, names its source and states its repeat.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsCompleteAndIsPausedAndToStringAndGetSpecifiedRepeatBehavior_DescribeANewAnimator()
    {
        await using var stream = TestAnimation.Create(1, 1);
        var metadata = await GifDataStream.ReadAsync(stream);
        using var animator = ExposedAnimator.Create(stream, metadata);
        var fresh = !animator.IsComplete && !animator.IsPaused;
        animator.Pause();
        await Assert.That((fresh && animator.IsPaused && !animator.IsComplete
                && animator.ToString() == $"GIF: {stream}" && animator.GetSpecifiedRepeatBehavior() == new Microsoft.UI.Xaml.Media.Animation.RepeatBehavior(1))).IsTrue();
    }
}
