// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.UIExtensions;
#else
namespace CrissCross.WinUI.UI.UIExtensions;
#endif

/// <summary>The behaviour that the preview sliders share.</summary>
internal static class PreviewColorSliders
{
    /// <summary>The number of hue sections of a preview.</summary>
    internal const int HueSectionCount = 6;

    /// <summary>The large change of a slider.</summary>
    private const double DefaultLargeChange = 10D;

    /// <summary>The smallest height of a slider.</summary>
    private const double DefaultMinimumHeight = 12D;

    /// <summary>The step of a drag.</summary>
    private const double DragStep = 0.01D;

    /// <summary>Makes the preview again after a setting changes. The metadata of every slider shares it.</summary>
    private static readonly PropertyChangedCallback SettingChanged = OnPreviewSettingChanged;

    /// <summary>Gives a new slider its range and its track.</summary>
    /// <param name="slider">The slider.</param>
    /// <param name="host">The preview members of the same slider.</param>
    /// <returns>The brush of the track.</returns>
    internal static LinearGradientBrush Initialize(Slider slider, IPreviewColorSlider host)
    {
        var brush = new LinearGradientBrush { StartPoint = new(0D, 0D), EndPoint = new(1D, 0D) };
        slider.Minimum = byte.MinValue;
        slider.Maximum = byte.MaxValue;
        slider.SmallChange = 1D;
        slider.LargeChange = DefaultLargeChange;
        slider.StepFrequency = DragStep;
        slider.MinHeight = DefaultMinimumHeight;
        slider.IsThumbToolTipEnabled = false;
        host.LeftCapColor = new();
        host.RightCapColor = new();
        slider.Background = brush;
        return brush;
    }

    /// <summary>Creates the metadata of the color state property.</summary>
    /// <returns>The metadata.</returns>
    internal static PropertyMetadata ColorStateMetadata() => new(default(ColorState), SettingChanged);

    /// <summary>Creates the metadata of the small change property.</summary>
    /// <returns>The metadata.</returns>
    internal static PropertyMetadata SmallChangeMetadata() => new(1D, static (d, e) => ((Slider)d).SmallChange = (double)e.NewValue);

    /// <summary>Creates the metadata of a property that names the color component of a slider.</summary>
    /// <returns>The metadata.</returns>
    internal static PropertyMetadata ComponentMetadata() => new(string.Empty, SettingChanged);

    /// <summary>Creates the metadata of a cap brush property.</summary>
    /// <param name="propertyName">The name of the property.</param>
    /// <returns>The metadata.</returns>
    internal static PropertyMetadata CapColorMetadata(string propertyName) =>
        new(null, (d, _) => ((IPreviewColorSliderHost)d).RaisePropertyChanged(propertyName));

    /// <summary>Shows a list of colors along the track, with the caps taking the first and the last.</summary>
    /// <param name="slider">The slider.</param>
    /// <param name="colors">The colors.</param>
    internal static void ShowPreview(IPreviewColorSlider slider, ReadOnlySpan<Color> colors)
    {
        SetColor(slider.LeftCapColor, colors[0]);
        SetColor(slider.RightCapColor, colors[^1]);
        var target = slider.BackgroundGradient;
        for (var index = 0; index < colors.Length; index++)
        {
            SetStop(target, index, colors[index], index / (double)(colors.Length - 1));
        }

        Trim(target, colors.Length);
    }

    /// <summary>Shows a track that is sampled at even steps across one colour component.</summary>
    /// <param name="slider">The slider.</param>
    /// <param name="state">The selected colour.</param>
    /// <param name="component">The component that the slider changes.</param>
    /// <param name="sections">The number of steps.</param>
    /// <param name="preview">Gets the colour at a position of the component from 0 to 1.</param>
    internal static void ShowSections(
        IPreviewColorSlider slider,
        ColorState state,
        string component,
        int sections,
        Func<ColorState, string, double, Color> preview)
    {
        var target = slider.BackgroundGradient;
        for (var index = 0; index <= sections; index++)
        {
            var position = index / (double)sections;
            var color = preview(state, component, position);
            SetStop(target, index, color, position);
            if (index == 0)
            {
                SetColor(slider.LeftCapColor, color);
            }

            if (index == sections)
            {
                SetColor(slider.RightCapColor, color);
            }
        }

        Trim(target, sections + 1);
    }

    /// <summary>Replaces the gradient stops of the track.</summary>
    /// <param name="slider">The slider.</param>
    /// <param name="gradientStops">The stops.</param>
    internal static void SetGradient(IPreviewColorSlider slider, IEnumerable<GradientStop> gradientStops)
    {
        ArgumentExceptionHelper.ThrowIfNull(gradientStops);

        var target = slider.BackgroundGradient;
        target.Clear();
        foreach (var gradientStop in gradientStops)
        {
            target.Add(gradientStop);
        }
    }

    /// <summary>Moves a slider with the wheel.</summary>
    /// <param name="slider">The slider.</param>
    /// <param name="e">The event data.</param>
    [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
    internal static void MoveByWheel(Slider slider, PointerRoutedEventArgs e)
    {
        slider.Value = NumberLimits.MoveByWheel(slider.Value, slider.SmallChange, e.GetCurrentPoint(slider).Properties.MouseWheelDelta, slider.Minimum, slider.Maximum);
        e.Handled = true;
    }

    /// <summary>Makes the preview again after a setting changes.</summary>
    /// <param name="d">The slider.</param>
    /// <param name="e">The event data.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static void OnPreviewSettingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((IPreviewColorSliderHost)d).GenerateBackground();

    /// <summary>Colors a brush, leaving it alone when it already has the color.</summary>
    /// <param name="brush">The brush.</param>
    /// <param name="color">The color.</param>
    private static void SetColor(SolidColorBrush brush, Color color)
    {
        if (brush.Color == color)
        {
            return;
        }

        brush.Color = color;
    }

    /// <summary>Sets one stop of the track, reusing the stop that is already there.</summary>
    /// <param name="target">The stops.</param>
    /// <param name="index">The position of the stop, no more than one past the last.</param>
    /// <param name="color">The color.</param>
    /// <param name="offset">The place, from 0 to 1.</param>
    private static void SetStop(GradientStopCollection target, int index, Color color, double offset)
    {
        if (index == target.Count)
        {
            target.Add(new() { Color = color, Offset = offset });
            return;
        }

        var stop = target[index];
        if (stop.Color != color)
        {
            stop.Color = color;
        }

        if (!DoubleComparison.AreClose(stop.Offset, offset))
        {
            stop.Offset = offset;
        }
    }

    /// <summary>Removes the stops past the ones in use.</summary>
    /// <param name="target">The stops.</param>
    /// <param name="count">The number in use.</param>
    private static void Trim(GradientStopCollection target, int count)
    {
        while (target.Count > count)
        {
            target.RemoveAt(target.Count - 1);
        }
    }
}
