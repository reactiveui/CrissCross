// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Animations;
using CrissCross.Reactive.WPF.UI.Hardware;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Animations;
using CrissCross.WPF.UI.Hardware;
#endif
using SystemBorder = System.Windows.Controls.Border;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks which transitions start and what they animate.</summary>
public sealed class TransitionAnimationProviderPropertyTests
{
    /// <summary>The shortest duration that animates.</summary>
    private const int Shortest = 10;

    /// <summary>A duration beyond the longest allowed.</summary>
    private const int Beyond = 20_000;

    /// <summary>The middle of an element, as a transform origin.</summary>
    private const double Middle = 0.5D;

    /// <summary>Verifies each transition animates the opacity, the position, or both.</summary>
    /// <param name="type">The transition.</param>
    /// <param name="fades">Whether it animates opacity.</param>
    /// <param name="moves">Whether it moves the element.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(Transition.FadeIn, true, false)]
    [Arguments(Transition.FadeInWithSlide, true, true)]
    [Arguments(Transition.SlideBottom, false, true)]
    [Arguments(Transition.SlideRight, false, true)]
    [Arguments(Transition.SlideLeft, false, true)]
    public async Task ApplyTransition_AnimatesWhatTheKindNames(Transition type, bool fades, bool moves)
    {
        await Assert.That(Holds()).IsTrue();

        bool Holds()
        {
            Gen.Select(Gen.Int[Shortest, Beyond], Gen.Bool, Drawn.Of).Sample(
                (duration, prepared) =>
                {
                    var element = new SystemBorder();
                    var own = new TranslateTransform();
                    if (prepared)
                    {
                        element.RenderTransform = own;
                        element.RenderTransformOrigin = new(Middle, Middle);
                    }

                    var started = TransitionAnimationProvider.ApplyTransition(element, type, duration, true);
                    var moved = element.RenderTransform is TranslateTransform { HasAnimatedProperties: true };
                    var kept = !moves || !prepared || ReferenceEquals(element.RenderTransform, own);
                    var centered = !moves || element.RenderTransformOrigin.Equals(new(Middle, Middle));
                    return started && element.HasAnimatedProperties == fades && moved == moves && kept && centered;
                },
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies nothing starts without a kind, hardware, an element or a long enough duration.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyTransition_RefusesWhatItCannotAnimate()
    {
        var element = new SystemBorder();
        await Assert.That(!TransitionAnimationProvider.ApplyTransition(element, Transition.None, Shortest, true)
            && !TransitionAnimationProvider.ApplyTransition(element, Transition.FadeIn, Shortest, false)
            && !TransitionAnimationProvider.ApplyTransition(new(), Transition.FadeIn, Shortest, true)
            && !TransitionAnimationProvider.ApplyTransition(element, Transition.FadeIn, Shortest - 1, true)
            && !TransitionAnimationProvider.ApplyTransition(element, (Transition)int.MaxValue, Shortest, true)
            && !element.HasAnimatedProperties).IsTrue();
    }

    /// <summary>Verifies the public form follows the hardware the device reports.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyTransition_FollowsTheDeviceHardware() =>
        await Assert.That(TransitionAnimationProvider.ApplyTransition(new SystemBorder(), Transition.FadeIn, Shortest)
                == HardwareAcceleration.IsSupported(RenderingTier.PartialAcceleration)).IsTrue();
}
