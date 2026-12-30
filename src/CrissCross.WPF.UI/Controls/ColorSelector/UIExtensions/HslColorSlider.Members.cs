// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.UIExtensions;
#else
namespace CrissCross.WPF.UI.UIExtensions;
#endif

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public sealed partial class HslColorSlider
{
    /// <summary>Occurs when the slider receives a new brush for either end.</summary>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>Gets or sets the small step in slider units. One wheel notch moves the slider by this amount.</summary>
    /// <value>The step copied to the base slider. The default is 1.</value>
    public double SmallChangeBindable
    {
        get => (double)GetValue(SmallChangeBindableProperty);
        set => SetValue(SmallChangeBindableProperty, value);
    }

    /// <summary>Gets or sets the color used to draw the gradient. A change rebuilds the preview.</summary>
    public ColorState CurrentColorState
    {
        get => (ColorState)GetValue(CurrentColorStateProperty);
        set => SetValue(CurrentColorStateProperty, value);
    }

    /// <summary>Gets the live collection of gradient stops in the slider track.</summary>
    public GradientStopCollection BackgroundGradient => _backgroundBrush.GradientStops;

    /// <summary>Gets or sets the brush at the low end of the slider's color preview.</summary>
    public SolidColorBrush LeftCapColor
    {
        get => field;
        set
        {
            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(LeftCapColor)));
        }
    } = new();

    /// <summary>Gets or sets the brush at the high end of the slider's color preview.</summary>
    public SolidColorBrush RightCapColor
    {
        get => field;
        set
        {
            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(RightCapColor)));
        }
    } = new();
}
