// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.UIExtensions;
#else
namespace CrissCross.WinUI.UI.UIExtensions;
#endif

/// <summary>Provides a slider whose gradient and end colors preview changes to a color component.</summary>
[DebuggerDisplay("PreviewColorSlider: {SmallChangeBindable}")]
public abstract class PreviewColorSlider : Slider, IPreviewColorSliderHost
{
    /// <summary>Property for <see cref="CurrentColorState"/>.</summary>
    public static readonly DependencyProperty CurrentColorStateProperty = DependencyProperty.Register(
        nameof(CurrentColorState),
        typeof(ColorState),
        typeof(PreviewColorSlider),
        PreviewColorSliders.ColorStateMetadata());

    /// <summary>Property for <see cref="SmallChangeBindable"/>.</summary>
    public static readonly DependencyProperty SmallChangeBindableProperty = DependencyProperty.Register(
        nameof(SmallChangeBindable),
        typeof(double),
        typeof(PreviewColorSlider),
        PreviewColorSliders.SmallChangeMetadata());

    /// <summary>Property for <see cref="LeftCapColor"/>.</summary>
    public static readonly DependencyProperty LeftCapColorProperty = DependencyProperty.Register(
        nameof(LeftCapColor),
        typeof(SolidColorBrush),
        typeof(PreviewColorSlider),
        PreviewColorSliders.CapColorMetadata(nameof(LeftCapColor)));

    /// <summary>Property for <see cref="RightCapColor"/>.</summary>
    public static readonly DependencyProperty RightCapColorProperty = DependencyProperty.Register(
        nameof(RightCapColor),
        typeof(SolidColorBrush),
        typeof(PreviewColorSlider),
        PreviewColorSliders.CapColorMetadata(nameof(RightCapColor)));

    /// <summary>The brush of the track.</summary>
    private readonly LinearGradientBrush _backgroundBrush;

    /// <summary>Initializes a new instance of the <see cref="PreviewColorSlider"/> class.</summary>
    protected PreviewColorSlider() => _backgroundBrush = PreviewColorSliders.Initialize(this, this);

    /// <inheritdoc/>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <inheritdoc/>
    public double SmallChangeBindable
    {
        get => (double)GetValue(SmallChangeBindableProperty);
        set => SetValue(SmallChangeBindableProperty, value);
    }

    /// <inheritdoc/>
    public ColorState CurrentColorState
    {
        get => (ColorState)GetValue(CurrentColorStateProperty);
        set => SetValue(CurrentColorStateProperty, value);
    }

    /// <inheritdoc/>
    public GradientStopCollection BackgroundGradient => _backgroundBrush.GradientStops;

    /// <inheritdoc/>
    public SolidColorBrush LeftCapColor
    {
        get => (SolidColorBrush)GetValue(LeftCapColorProperty);
        set => SetValue(LeftCapColorProperty, value);
    }

    /// <inheritdoc/>
    public SolidColorBrush RightCapColor
    {
        get => (SolidColorBrush)GetValue(RightCapColorProperty);
        set => SetValue(RightCapColorProperty, value);
    }

    /// <summary>Makes the preview again when the color changes. Use it as the callback of a property of a derived slider.</summary>
    /// <param name="d">The slider.</param>
    /// <param name="e">The event data.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    protected static void ColorStateChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        PreviewColorSliders.OnPreviewSettingChanged(d, e);

    /// <summary>Makes the preview of the track.</summary>
    protected abstract void GenerateBackground();

    /// <summary>Replaces the gradient stops of the track.</summary>
    /// <param name="gradientStops">The stops.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    protected void SetBackgroundGradient(IEnumerable<GradientStop> gradientStops) => PreviewColorSliders.SetGradient(this, gradientStops);

    /// <inheritdoc/>
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        GenerateBackground();
    }

    /// <inheritdoc/>
    [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
    protected override void OnPointerWheelChanged(PointerRoutedEventArgs e)
    {
        base.OnPointerWheelChanged(e);
        PreviewColorSliders.MoveByWheel(this, e);
    }

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    void IPreviewColorSliderHost.GenerateBackground() => GenerateBackground();

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    void IPreviewColorSliderHost.RaisePropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new(propertyName));
}
