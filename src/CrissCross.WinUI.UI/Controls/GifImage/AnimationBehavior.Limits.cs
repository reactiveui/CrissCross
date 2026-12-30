// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Sets how large an image's animation may be.</summary>
public static partial class AnimationBehavior
{
    /// <summary>Identifies the attached property for an image's limits. A change reloads the animation.</summary>
    public static readonly DependencyProperty ResourceLimitsProperty = DependencyProperty.RegisterAttached(
        "ResourceLimits",
        typeof(ControlResourceLimits),
        typeof(AnimationBehavior),
        new(null, SourceChanged));

    /// <summary>Gets the image's own limits.</summary>
    /// <param name="image">The animated image.</param>
    /// <returns>The limits, or null when <see cref="ControlResourceLimits.Default"/> applies.</returns>
    /// <exception cref="ArgumentNullException">The image is null.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ControlResourceLimits? GetResourceLimits(Microsoft.UI.Xaml.Controls.Image image)
    {
        ArgumentExceptionHelper.ThrowIfNull(image);
        return (ControlResourceLimits?)image.GetValue(ResourceLimitsProperty);
    }

    /// <summary>Gives an image its own limits.</summary>
    /// <param name="image">The animated image.</param>
    /// <param name="value">The limits, or null to use <see cref="ControlResourceLimits.Default"/>.</param>
    /// <exception cref="ArgumentNullException">The image is null.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void SetResourceLimits(Microsoft.UI.Xaml.Controls.Image image, ControlResourceLimits? value)
    {
        ArgumentExceptionHelper.ThrowIfNull(image);
        image.SetValue(ResourceLimitsProperty, value);
    }
}
