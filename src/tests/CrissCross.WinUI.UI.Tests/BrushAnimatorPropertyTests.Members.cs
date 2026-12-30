// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>BrushAnimator</c>.</summary>
public sealed class BrushAnimatorPropertyTests
{
    /// <summary>A brush animator repeats as it was asked to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnimationSourceAndGetSpecifiedRepeatBehavior_AreThoseItWasMadeWith()
    {
        await using var stream = TestAnimation.Create(1, 1);
        using var animator = await Controls.BrushAnimator.CreateAsync(stream, new(1));
        object? source = null;
        animator.AnimationStarted += (_, args) => source = args.Source;
        animator.Play();
        await Assert.That((ReferenceEquals(source, animator.Brush) && animator.RepeatBehavior == new Microsoft.UI.Xaml.Media.Animation.RepeatBehavior(1))).IsTrue();
    }
}
