// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Animations;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Converters;
using CrissCross.Reactive.WPF.UI.Designer;
using CrissCross.Reactive.WPF.UI.Hardware;
using CsCheck;
using Button = System.Windows.Controls.Button;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Animations;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Converters;
using CrissCross.WPF.UI.Designer;
using CrissCross.WPF.UI.Hardware;
using CsCheck;
using Button = System.Windows.Controls.Button;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>TransitionAnimationProvider</c>.</summary>
public sealed class TransitionAnimationProviderPropertyTests
{
    /// <summary>Verifies a transition is applied only to elements, for long enough, when the device can draw it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyTransition_NeedsAnElementAndTime()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            const int Shortest = 10;
            Gen.Select(Gen.Enum<Transition>(), Gen.Int[0, Shortest + Shortest], Gen.Bool, Drawn.Of).Sample(
                static (transition, duration, element) =>
                {
                    var border = new System.Windows.Controls.Border();
                    var target = element ? border : new object();
                    var expected = transition != Transition.None && element && duration >= Shortest
                        && HardwareAcceleration.IsSupported(RenderingTier.PartialAcceleration);
                    return TransitionAnimationProvider.ApplyTransition(target, transition, duration) == expected;
                },
                iter: 50,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies each transition animates the properties it names.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyTransition_AnimatesWhatTheTransitionNames()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            const int Duration = 500;
            if (!HardwareAcceleration.IsSupported(RenderingTier.PartialAcceleration))
            {
                return true;
            }

            foreach (var transition in Enum.GetValues<Transition>())
            {
                var border = new System.Windows.Controls.Border();
                _ = TransitionAnimationProvider.ApplyTransition(border, transition, Duration);
                var fades = transition is Transition.FadeIn or Transition.FadeInWithSlide;
                var slides = transition is Transition.FadeInWithSlide or Transition.SlideBottom
                    or Transition.SlideLeft or Transition.SlideRight;
                var slid = border.RenderTransform is TranslateTransform { HasAnimatedProperties: true };
                if (border.HasAnimatedProperties != fades || slid != slides)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
