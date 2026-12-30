// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using NativeBorder = Microsoft.UI.Xaml.Controls.Border;
using Transition = CrissCross.Reactive.WinUI.UI.Animations.Transition;
using TransitionAnimationProvider = CrissCross.Reactive.WinUI.UI.Animations.TransitionAnimationProvider;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using NativeBorder = Microsoft.UI.Xaml.Controls.Border;
using Transition = CrissCross.WinUI.UI.Animations.Transition;
using TransitionAnimationProvider = CrissCross.WinUI.UI.Animations.TransitionAnimationProvider;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>TransitionAnimationProvider</c>.</summary>
public sealed class TransitionAnimationProviderPropertyTests
{
    /// <summary>A duration long enough to animate.</summary>
    private const int Milliseconds = 100;

    /// <summary>Nothing is animated without an element, a transition or a duration.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyTransition_NeedsAnElementATransitionAndADuration() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Select(Gen.Enum<Transition>(), Gen.Int[-10, 0], Drawn.Of),
            static (_, input) =>
            {
                var (transition, duration) = input;
                return !TransitionAnimationProvider.ApplyTransition(new(), transition, Milliseconds)
                    && !TransitionAnimationProvider.ApplyTransition(new NativeBorder(), transition, duration)
                    && !TransitionAnimationProvider.ApplyTransition(new NativeBorder(), Transition.None, Milliseconds);
            })).IsTrue();
}
