// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Media.Animation;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Animations;
#else
namespace CrissCross.WPF.UI.Animations;
#endif

/// <summary>Animates elements as they enter a frame when the device supports hardware acceleration.</summary>
/// <example>
/// <code lang="csharp">
/// TransitionAnimationProvider.ApplyTransition(MyFrameworkElement, Transition.FadeIn, 500);
/// </code>
/// </example>
public static class TransitionAnimationProvider
{
    /// <summary>The fraction of each animation spent slowing down.</summary>
    private const double DefaultDecelerationRatio = 0.7D;

    /// <summary>The shortest transition the provider will run, in milliseconds.</summary>
    private const int MinimumDurationMilliseconds = 10;

    /// <summary>The longest transition the provider will run, in milliseconds.</summary>
    private const int MaximumDurationMilliseconds = 10_000;

    /// <summary>The distance a vertical slide starts below the final position, in device-independent pixels.</summary>
    private const double VerticalSlideOffset = 30D;

    /// <summary>The distance a horizontal slide starts from the final position, in device-independent pixels.</summary>
    private const double HorizontalSlideOffset = 50D;

    /// <summary>Starts the requested entrance animation on a WPF element.</summary>
    /// <param name="element">The element to animate. It must be a <see cref="UIElement"/>.</param>
    /// <param name="type">The entrance animation. Use <see cref="Transition.None"/> to skip it.</param>
    /// <param name="duration">The duration in milliseconds. The method caps it at 10,000 milliseconds.</param>
    /// <returns><c>true</c> if the animation starts; otherwise, <c>false</c>.</returns>
    /// <remarks>The method skips animations shorter than 10 milliseconds or when hardware acceleration is unavailable.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool ApplyTransition(object element, Transition type, int duration) =>
        ApplyTransition(element, type, duration, HardwareAcceleration.IsSupported(RenderingTier.PartialAcceleration));

    /// <summary>Applies a transition, given whether the device draws it in hardware.</summary>
    /// <param name="element">The element to animate.</param>
    /// <param name="type">The transition.</param>
    /// <param name="duration">The length in milliseconds.</param>
    /// <param name="accelerated">Whether the device has hardware drawing.</param>
    /// <returns>True when an animation was started.</returns>
    internal static bool ApplyTransition(object element, Transition type, int duration, bool accelerated)
    {
        // Disable transitions for non-accelerated devices.
        if (type == Transition.None || !accelerated)
        {
            return false;
        }

        if (element is not UIElement uiElement)
        {
            return false;
        }

        if (duration < MinimumDurationMilliseconds)
        {
            return false;
        }

        if (duration > MaximumDurationMilliseconds)
        {
            duration = MaximumDurationMilliseconds;
        }

        var timespanDuration = new Duration(TimeSpan.FromMilliseconds(duration));

        return type switch
        {
            Transition.FadeIn => ApplyTransition(uiElement, timespanDuration, FadeInTransition),
            Transition.FadeInWithSlide => ApplyTransition(uiElement, timespanDuration, FadeInWithSlideTransition),
            Transition.SlideBottom => ApplyTransition(uiElement, timespanDuration, SlideBottomTransition),
            Transition.SlideRight => ApplyTransition(uiElement, timespanDuration, SlideRightTransition),
            Transition.SlideLeft => ApplyTransition(uiElement, timespanDuration, SlideLeftTransition),
            _ => false,
        };
    }

    /// <summary>Runs the animation selected for the transition.</summary>
    /// <param name="uiElement">The animated UI element.</param>
    /// <param name="duration">The animation duration.</param>
    /// <param name="transition">The transition action.</param>
    /// <returns><see langword="true"/> after applying the transition.</returns>
    private static bool ApplyTransition(UIElement uiElement, Duration duration, Action<UIElement, Duration> transition)
    {
        transition(uiElement, duration);
        return true;
    }

    /// <summary>Fades the element from transparent to opaque.</summary>
    /// <param name="animatedUiElement">The element whose opacity changes.</param>
    /// <param name="duration">The time from transparent to opaque.</param>
    private static void FadeInTransition(UIElement animatedUiElement, Duration duration)
    {
        var opacityDoubleAnimation = new DoubleAnimation { Duration = duration, DecelerationRatio = DefaultDecelerationRatio, From = 0.0, To = 1.0, };

        animatedUiElement.BeginAnimation(UIElement.OpacityProperty, opacityDoubleAnimation);
    }

    /// <summary>Fades in the element as it slides up from below.</summary>
    /// <param name="animatedUiElement">The element whose opacity and vertical position change.</param>
    /// <param name="duration">The time for both animations.</param>
    private static void FadeInWithSlideTransition(UIElement animatedUiElement, Duration duration)
    {
        SlideAnimation.Begin(animatedUiElement, duration, TranslateTransform.YProperty, VerticalSlideOffset);
        FadeInTransition(animatedUiElement, duration);
    }

    /// <summary>Slides the element into place from below.</summary>
    /// <param name="animatedUiElement">The element whose vertical position changes.</param>
    /// <param name="duration">The time to reach the final position.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void SlideBottomTransition(UIElement animatedUiElement, Duration duration) =>
        SlideAnimation.Begin(animatedUiElement, duration, TranslateTransform.YProperty, VerticalSlideOffset);

    /// <summary>Slides the element into place from the right.</summary>
    /// <param name="animatedUiElement">The element whose horizontal position changes.</param>
    /// <param name="duration">The time to reach the final position.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void SlideRightTransition(UIElement animatedUiElement, Duration duration) =>
        SlideAnimation.Begin(animatedUiElement, duration, TranslateTransform.XProperty, HorizontalSlideOffset);

    /// <summary>Slides the element into place from the left.</summary>
    /// <param name="animatedUiElement">The element whose horizontal position changes.</param>
    /// <param name="duration">The time to reach the final position.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void SlideLeftTransition(UIElement animatedUiElement, Duration duration) =>
        SlideAnimation.Begin(animatedUiElement, duration, TranslateTransform.XProperty, -HorizontalSlideOffset);
}
