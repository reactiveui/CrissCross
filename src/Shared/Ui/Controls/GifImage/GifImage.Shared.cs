// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using NativeImage = Microsoft.UI.Xaml.Controls.Image;

namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using NativeImage = Microsoft.UI.Xaml.Controls.Image;

namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace CrissCross.Reactive.WPF.UI.Controls;
#else
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public partial class GifImage
{
    /// <summary>Gets or sets the limits on the image this control loads.</summary>
    /// <value>Null, the default, follows <see cref="ControlResourceLimits.Default"/>.</value>
    public ControlResourceLimits? ResourceLimits
    {
        get => (ControlResourceLimits?)GetValue(ResourceLimitsProperty);
        set => SetValue(ResourceLimitsProperty, value);
    }

    /// <summary>Gets or sets how the image fills the available area. The default preserves its proportions.</summary>
    public Stretch Stretch
    {
        get => (Stretch)GetValue(StretchProperty);
        set => SetValue(StretchProperty, value);
    }

    /// <summary>Gets or sets whether the image can scale up, down or both. The default allows both directions.</summary>
    /// <remarks>Use one direction to keep the image from growing above or shrinking below its native size.</remarks>
    public StretchDirection StretchDirection
    {
        get => (StretchDirection)GetValue(StretchDirectionProperty);
        set => SetValue(StretchDirectionProperty, value);
    }

    /// <summary>Gets or sets how long or how often the animation repeats.</summary>
    /// <value>A repeat count, a time limit or continuous playback. The default follows the GIF's repeat setting.</value>
    public RepeatBehavior RepeatBehavior
    {
        get => (RepeatBehavior)GetValue(RepeatBehaviorProperty);
        set => SetValue(RepeatBehaviorProperty, value);
    }

    /// <summary>Gets or sets the optional animation speed ratio for a custom template.</summary>
    /// <value>The speed multiplier, or null if none is set.</value>
    /// <remarks>The default template does not use this property.</remarks>
    public double? AnimationSpeedRatio
    {
        get => (double?)GetValue(AnimationSpeedRatioProperty);
        set => SetValue(AnimationSpeedRatioProperty, value);
    }

    /// <summary>Gets or sets the optional animation duration for a custom template.</summary>
    /// <value>The requested duration, or null if none is set.</value>
    /// <remarks>The default template does not use this property.</remarks>
    public Duration? AnimationDuration
    {
        get => (Duration?)GetValue(AnimationDurationProperty);
        set => SetValue(AnimationDurationProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the GIF plays in the XAML designer.</summary>
    /// <value>True to enable playback in the designer; otherwise, false. The default is false.</value>
    public bool AnimateInDesignMode
    {
        get => (bool)GetValue(AnimateInDesignModeProperty);
        set => SetValue(AnimateInDesignModeProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets a value indicating whether playback starts when the animation loads.</summary>
    /// <value>True to start without a separate play request; otherwise, false. The default is true.</value>
    public bool AutoStart
    {
        get => (bool)GetValue(AutoStartProperty);
        set => SetValue(AutoStartProperty, BooleanBoxes.Of(value));
    }
}
