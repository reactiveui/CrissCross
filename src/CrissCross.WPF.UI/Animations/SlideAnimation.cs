// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Media;
using System.Windows.Media.Animation;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Animations;
#else
namespace CrissCross.WPF.UI.Animations;
#endif

/// <summary>Slides an element into its place along one axis.</summary>
internal static class SlideAnimation
{
    /// <summary>The center of the element, as a part of its size.</summary>
    private const double Center = 0.5D;

    /// <summary>The part of the duration spent slowing down.</summary>
    private const double Deceleration = 0.7D;

    /// <summary>Gives the element a translation around its center and animates one axis of it to zero.</summary>
    /// <param name="element">The element to move.</param>
    /// <param name="duration">The time to reach the final position.</param>
    /// <param name="axis">The property of <see cref="TranslateTransform"/> to animate.</param>
    /// <param name="offset">The distance the element starts from its place.</param>
    internal static void Begin(UIElement element, Duration duration, DependencyProperty axis, double offset)
    {
        var animation = new DoubleAnimation { Duration = duration, DecelerationRatio = Deceleration, From = offset, To = 0, };

        if (element.RenderTransform is not TranslateTransform)
        {
            element.SetCurrentValue(UIElement.RenderTransformProperty, new TranslateTransform(0, 0));
        }

        if (!element.RenderTransformOrigin.Equals(new(Center, Center)))
        {
            element.SetCurrentValue(UIElement.RenderTransformOriginProperty, new Point(Center, Center));
        }

        element.RenderTransform.BeginAnimation(axis, animation);
    }
}
