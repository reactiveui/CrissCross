// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.UIExtensions;
#else
namespace CrissCross.WPF.UI.UIExtensions;
#endif

/// <summary>Shows a color gradient for a hue, saturation, or lightness (HSL) component.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public sealed partial class HslColorSlider : System.Windows.Controls.Slider, IPreviewColorSliderHost
{
    /// <summary>Identifies the dependency property for the color used to draw the preview.</summary>
    public static readonly DependencyProperty CurrentColorStateProperty =
        PreviewColorSlider.CurrentColorStateProperty.AddOwner(typeof(HslColorSlider), ColorPreviewSliders.CurrentColorStateMetadata());

    /// <summary>Identifies the dependency property for the slider's small step. The default is 1.</summary>
    public static readonly DependencyProperty SmallChangeBindableProperty =
        PreviewColorSlider.SmallChangeBindableProperty.AddOwner(typeof(HslColorSlider), ColorPreviewSliders.SmallChangeBindableMetadata());

    /// <summary>Identifies the dependency property for <see cref="SliderHslType"/>.</summary>
    public static readonly DependencyProperty SliderHslTypeProperty = DependencyProperty.Register(
        nameof(SliderHslType),
        typeof(string),
        typeof(HslColorSlider),
        new(string.Empty));

    /// <summary>The reusable brush that holds the preview's gradient stops.</summary>
    private readonly LinearGradientBrush _backgroundBrush = new();

    /// <summary>Initializes a new instance of the <see cref="HslColorSlider"/> class.</summary>
    public HslColorSlider()
    {
        Minimum = ColorPreviewSliders.MinimumColorChannelValue;
        Maximum = ColorPreviewSliders.MaximumColorChannelValue;
        SmallChange = 1;
        LargeChange = ColorPreviewSliders.DefaultLargeChange;
        MinHeight = ColorPreviewSliders.DefaultMinimumHeight;
        PreviewMouseWheel += ColorPreviewSliders.OnPreviewMouseWheel;
    }

    /// <summary>Gets or sets the component that varies across the slider's color gradient.</summary>
    /// <value>Use <c>H</c> for hue, <c>S</c> for saturation, or <c>L</c> for lightness. Other values show the current color only.</value>
    public string SliderHslType
    {
        get => (string)GetValue(SliderHslTypeProperty);
        set => SetValue(SliderHslTypeProperty, value);
    }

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

    /// <summary>Updates the end colors and gradient stops to preview the slider's component range.</summary>
    private void GenerateBackground()
    {
        if (SliderHslType == "H")
        {
            ColorPreviewSliders.DrawHueCircle(this, static (slider, hue) => slider.GetColorForSelectedArgb(hue));
            return;
        }

        if (SliderHslType == "L")
        {
            var colorStart = GetColorForSelectedArgb(ColorPreviewSliders.MinimumColorChannelValue);
            var colorEnd = GetColorForSelectedArgb(ColorPreviewSliders.MaximumColorChannelValue);
            ColorPreviewSliders.SetCaps(this, colorStart, colorEnd);
            ColorPreviewSliders.SetGradient(BackgroundGradient, [
                new GradientStop(colorStart, 0),
                new GradientStop(GetColorForSelectedArgb(ColorPreviewSliders.MidpointColorChannelValue), ColorPreviewSliders.CyanGradientOffset),
                new GradientStop(colorEnd, 1),]);
            return;
        }

        var fallbackColorStart = GetColorForSelectedArgb(ColorPreviewSliders.MinimumColorChannelValue);
        var fallbackColorEnd = GetColorForSelectedArgb(ColorPreviewSliders.MaximumColorChannelValue);
        ColorPreviewSliders.SetCaps(this, fallbackColorStart, fallbackColorEnd);
        ColorPreviewSliders.SetGradient(BackgroundGradient, [new GradientStop(fallbackColorStart, 0.0), new GradientStop(fallbackColorEnd, 1)]);
    }

    /// <summary>Builds a preview color by replacing one HSL component.</summary>
    /// <param name="value">A hue angle in degrees, or a byte from 0 to 255 for saturation or lightness.</param>
    /// <returns>The preview with unchanged opacity, or the current color when no component matches.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private Color GetColorForSelectedArgb(int value) => TruncatedColor.From(
        CurrentColorState.A,
        ReplacedColorComponent.ToRgb(CurrentColorState, true, SliderHslType, value, value / ColorPreviewSliders.ColorChannelScale));
}
