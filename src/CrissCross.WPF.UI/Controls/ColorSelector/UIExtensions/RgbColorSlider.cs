// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.UIExtensions;
#else
namespace CrissCross.WPF.UI.UIExtensions;
#endif

/// <summary>Shows a color gradient for opacity or for the red, green, and blue (RGB) components.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public sealed partial class RgbColorSlider : System.Windows.Controls.Slider, IPreviewColorSliderHost
{
    /// <summary>Identifies the dependency property for the color used to draw the preview.</summary>
    public static readonly DependencyProperty CurrentColorStateProperty =
        PreviewColorSlider.CurrentColorStateProperty.AddOwner(typeof(RgbColorSlider), ColorPreviewSliders.CurrentColorStateMetadata());

    /// <summary>Identifies the dependency property for the slider's small step. The default is 1.</summary>
    public static readonly DependencyProperty SmallChangeBindableProperty =
        PreviewColorSlider.SmallChangeBindableProperty.AddOwner(typeof(RgbColorSlider), ColorPreviewSliders.SmallChangeBindableMetadata());

    /// <summary>Identifies the dependency property for <see cref="SliderArgbType"/>.</summary>
    public static readonly DependencyProperty SliderArgbTypeProperty = DependencyProperty.Register(
        nameof(SliderArgbType),
        typeof(string),
        typeof(RgbColorSlider),
        new(string.Empty));

    /// <summary>The reusable brush that holds the preview's gradient stops.</summary>
    private readonly LinearGradientBrush _backgroundBrush = new();

    /// <summary>Initializes a new instance of the <see cref="RgbColorSlider"/> class.</summary>
    public RgbColorSlider()
    {
        Minimum = ColorPreviewSliders.MinimumColorChannelValue;
        Maximum = ColorPreviewSliders.MaximumColorChannelValue;
        SmallChange = 1;
        LargeChange = ColorPreviewSliders.DefaultLargeChange;
        MinHeight = ColorPreviewSliders.DefaultMinimumHeight;
        PreviewMouseWheel += ColorPreviewSliders.OnPreviewMouseWheel;
    }

    /// <summary>Gets or sets the component that varies across the slider's color gradient.</summary>
    /// <value>Use <c>A</c> for opacity, <c>R</c> for red, <c>G</c> for green, or <c>B</c> for blue. Other values show the current color only.</value>
    public string SliderArgbType
    {
        get => (string)GetValue(SliderArgbTypeProperty);
        set => SetValue(SliderArgbTypeProperty, value);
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
        var colorStart = GetColorForSelectedArgb(ColorPreviewSliders.MinimumColorChannelValue);
        var colorEnd = GetColorForSelectedArgb(ColorPreviewSliders.MaximumColorChannelValue);
        ColorPreviewSliders.SetCaps(this, colorStart, colorEnd);
        ColorPreviewSliders.SetGradient(BackgroundGradient, [new GradientStop(colorStart, 0.0), new GradientStop(colorEnd, 1)]);
    }

    /// <summary>Builds a preview color by replacing the component selected for this slider.</summary>
    /// <param name="value">The replacement component from 0 to 255.</param>
    /// <returns>The preview with the other components unchanged, or the original color if no component matches.</returns>
    private Color GetColorForSelectedArgb(int value)
    {
        var a = (byte)(CurrentColorState.A * ColorPreviewSliders.ColorChannelScale);
        var r = (byte)(CurrentColorState.RGB_R * ColorPreviewSliders.ColorChannelScale);
        var g = (byte)(CurrentColorState.RGB_G * ColorPreviewSliders.ColorChannelScale);
        var b = (byte)(CurrentColorState.RGB_B * ColorPreviewSliders.ColorChannelScale);
        return SliderArgbType switch
        {
            "A" => Color.FromArgb((byte)value, r, g, b),
            "R" => Color.FromArgb(a, (byte)value, g, b),
            "G" => Color.FromArgb(a, r, (byte)value, b),
            "B" => Color.FromArgb(a, r, g, (byte)value),
            _ => Color.FromArgb(a, r, g, b),
        };
    }
}
