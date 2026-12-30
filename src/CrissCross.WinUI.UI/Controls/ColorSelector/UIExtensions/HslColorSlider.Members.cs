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

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public sealed partial class HslColorSlider
{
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

    /// <summary>Makes the preview of the track.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void GenerateBackground() =>
        PreviewColorSliders.ShowSections(this, CurrentColorState, SliderHslType, GetSectionCount(SliderHslType), GetPreview);
}
