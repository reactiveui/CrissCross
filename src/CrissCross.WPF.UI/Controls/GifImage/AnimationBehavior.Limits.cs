// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Holds the limits that protect the app from hostile or oversized images.</summary>
public static partial class AnimationBehavior
{
    /// <summary>Identifies the attached limits of an image. Changing them loads the source again.</summary>
    public static readonly DependencyProperty ResourceLimitsProperty = DependencyProperty.RegisterAttached(
        "ResourceLimits",
        typeof(ControlResourceLimits),
        typeof(AnimationBehavior),
        new(null, SourceChanged));

    /// <summary>Gets the limits of an image's animated source.</summary>
    /// <param name="image">The image.</param>
    /// <returns>The image's limits, or null when it follows <see cref="ControlResourceLimits.Default"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="image"/> is null.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ControlResourceLimits? GetResourceLimits(System.Windows.Controls.Image image)
    {
        ArgumentExceptionHelper.ThrowIfNull(image);
        return (ControlResourceLimits?)image.GetValue(ResourceLimitsProperty);
    }

    /// <summary>Sets the limits of an image's animated source.</summary>
    /// <param name="image">The image.</param>
    /// <param name="value">The limits, or null to follow <see cref="ControlResourceLimits.Default"/>.</param>
    /// <exception cref="ArgumentNullException"><paramref name="image"/> is null.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void SetResourceLimits(System.Windows.Controls.Image image, ControlResourceLimits? value)
    {
        ArgumentExceptionHelper.ThrowIfNull(image);
        image.SetValue(ResourceLimitsProperty, value);
    }
}
