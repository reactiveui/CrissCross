// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.UIExtensions;
#else
namespace CrissCross.WPF.UI.UIExtensions;
#endif

/// <summary>A base for a slider whose gradient and end colors preview changes to a color component.</summary>
[System.Diagnostics.DebuggerDisplay("PreviewColorSlider: {SmallChangeBindable}")]
public abstract class PreviewColorSlider : Slider, IPreviewColorSliderHost
{
    /// <summary>Identifies the dependency property for the color used to draw the preview.</summary>
    public static readonly DependencyProperty CurrentColorStateProperty = DependencyProperty.Register(
        nameof(CurrentColorState),
        typeof(ColorState),
        typeof(PreviewColorSlider),
        ColorPreviewSliders.CurrentColorStateMetadata());

    /// <summary>Identifies the dependency property for the slider's small step. The default is 1.</summary>
    public static readonly DependencyProperty SmallChangeBindableProperty = DependencyProperty.Register(
        nameof(SmallChangeBindable),
        typeof(double),
        typeof(PreviewColorSlider),
        ColorPreviewSliders.SmallChangeBindableMetadata());

    /// <summary>The reusable brush that holds the preview's gradient stops.</summary>
    private readonly LinearGradientBrush _backgroundBrush = new();

    /// <summary>Initializes a new instance of the <see cref="PreviewColorSlider"/> class.</summary>
    /// <remarks>The initial range is 0 to 255. The small step is 1, the large step is 10, and the minimum height is 12 device-independent units.</remarks>
    protected PreviewColorSlider()
    {
        Minimum = ColorPreviewSliders.MinimumColorChannelValue;
        Maximum = ColorPreviewSliders.MaximumColorChannelValue;
        SmallChange = 1;
        LargeChange = ColorPreviewSliders.DefaultLargeChange;
        MinHeight = ColorPreviewSliders.DefaultMinimumHeight;
        PreviewMouseWheel += ColorPreviewSliders.OnPreviewMouseWheel;
    }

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

    /// <inheritdoc />
    public override void EndInit()
    {
        base.EndInit();
        Background = _backgroundBrush;
        GenerateBackground();
    }

    /// <inheritdoc />
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    void IPreviewColorSliderHost.GenerateBackground() => GenerateBackground();

    /// <summary>Rebuilds the gradient when the current color changes.</summary>
    /// <param name="d">The slider that received the new color state.</param>
    /// <param name="e">The property change data. The callback reads the current state from the slider.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected static void ColorStateChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((IPreviewColorSliderHost)d).GenerateBackground();

    /// <summary>Updates the end colors and gradient stops to preview the slider's component range.</summary>
    protected abstract void GenerateBackground();

    /// <summary>Replaces the gradient stops while retaining the exposed collection instance.</summary>
    /// <param name="gradientStops">The stops to add in order after clearing the existing collection.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    protected void SetBackgroundGradient(IEnumerable<GradientStop> gradientStops) =>
        ColorPreviewSliders.SetGradient(BackgroundGradient, gradientStops);
}
