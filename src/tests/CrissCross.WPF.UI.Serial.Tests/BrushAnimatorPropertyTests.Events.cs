// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the less used members of <c>BrushAnimator</c>.</summary>
public sealed partial class BrushAnimatorPropertyTests
{
    /// <summary>The number of frames.</summary>
    private const int Frames = 2;

    /// <summary>The events can be followed and left, and the first frame shown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Events_CanBeFollowedAndLeft()
    {
        await using var stream = TestAnimation.Create(Frames, 1);
        using var animator = await BrushAnimator.CreateAsync(stream, new(1));
        var raised = 0;
        EventHandler<AnimationCompletedEventArgs> completed = (_, _) => raised++;
        EventHandler<AnimationStartedEventArgs> started = (_, _) => raised++;
        EventHandler changed = (_, _) => raised++;
        EventHandler<AnimationErrorEventArgs> failed = (_, _) => raised++;
        animator.AnimationCompleted += completed;
        animator.AnimationStarted += started;
        animator.CurrentFrameChanged += changed;
        animator.Error += failed;
        animator.AnimationCompleted -= completed;
        animator.AnimationStarted -= started;
        animator.CurrentFrameChanged -= changed;
        animator.Error -= failed;
        await animator.ShowFirstFrameAsync();
        await Assert.That(raised).IsEqualTo(0);
        await Assert.That(animator.Brush.ImageSource is not null).IsTrue();
    }
}
