// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.UIExtensions;
#else
namespace CrissCross.WinUI.UI.UIExtensions;
#endif

/// <summary>Shows a color gradient for a hue, saturation, or value (HSV) component.</summary>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
public sealed partial class HsvColorSlider : Slider, IPreviewColorSliderHost
{
    /// <summary>Property for <see cref="CurrentColorState"/>.</summary>
    public static readonly DependencyProperty CurrentColorStateProperty = DependencyProperty.Register(
        nameof(CurrentColorState),
        typeof(ColorState),
        typeof(HsvColorSlider),
        PreviewColorSliders.ColorStateMetadata());

    /// <summary>Property for <see cref="SmallChangeBindable"/>.</summary>
    public static readonly DependencyProperty SmallChangeBindableProperty = DependencyProperty.Register(
        nameof(SmallChangeBindable),
        typeof(double),
        typeof(HsvColorSlider),
        PreviewColorSliders.SmallChangeMetadata());

    /// <summary>Property for <see cref="LeftCapColor"/>.</summary>
    public static readonly DependencyProperty LeftCapColorProperty = DependencyProperty.Register(
        nameof(LeftCapColor),
        typeof(SolidColorBrush),
        typeof(HsvColorSlider),
        PreviewColorSliders.CapColorMetadata(nameof(LeftCapColor)));

    /// <summary>Property for <see cref="RightCapColor"/>.</summary>
    public static readonly DependencyProperty RightCapColorProperty = DependencyProperty.Register(
        nameof(RightCapColor),
        typeof(SolidColorBrush),
        typeof(HsvColorSlider),
        PreviewColorSliders.CapColorMetadata(nameof(RightCapColor)));

    /// <summary>Identifies the dependency property for <see cref="SliderHsvType"/>.</summary>
    public static readonly DependencyProperty SliderHsvTypeProperty = DependencyProperty.Register(
        nameof(SliderHsvType),
        typeof(string),
        typeof(HsvColorSlider),
        PreviewColorSliders.ComponentMetadata());

    /// <summary>The angle of the full color wheel.</summary>
    private const double FullHueDegrees = 360D;

    /// <summary>The brush of the track.</summary>
    private readonly LinearGradientBrush _backgroundBrush;

    /// <summary>Initializes a new instance of the <see cref="HsvColorSlider"/> class.</summary>
    public HsvColorSlider()
    {
        DefaultStyleKey = typeof(HsvColorSlider);
        _backgroundBrush = PreviewColorSliders.Initialize(this, this);
    }

    /// <summary>Gets or sets the component that varies across the slider's color gradient.</summary>
    /// <value>Use <c>H</c> for hue, <c>S</c> for saturation, or <c>V</c> for value. Other values show the current color only.</value>
    public string SliderHsvType
    {
        get => (string)GetValue(SliderHsvTypeProperty);
        set => SetValue(SliderHsvTypeProperty, value);
    }

    /// <summary>Builds a preview color by replacing one component.</summary>
    /// <param name="state">The current color.</param>
    /// <param name="component">The component to replace.</param>
    /// <param name="value">The replacement from 0 to 1. For the hue, 1 is the full circle.</param>
    /// <returns>The preview with unchanged opacity, or the current color when no component matches.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Color GetPreview(ColorState state, string component, double value) =>
        PickerColors.ToColor(state.A, ReplacedColorComponent.ToRgb(state, false, component, value * FullHueDegrees, value));

    /// <summary>Counts the gradient sections that a component needs.</summary>
    /// <param name="component">The component that the slider edits.</param>
    /// <returns>One section between each pair of main hues, and a single section for other components.</returns>
    internal static int GetSectionCount(string component) => component == "H" ? PreviewColorSliders.HueSectionCount : 1;
}
