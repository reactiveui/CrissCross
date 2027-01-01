// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Input;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.UIExtensions;
#else
namespace CrissCross.WPF.UI.UIExtensions;
#endif

/// <summary>The behavior the color preview sliders share.</summary>
internal static class ColorPreviewSliders
{
    /// <summary>The scale used to convert normalized color channels to byte channel values.</summary>
    internal const double ColorChannelScale = byte.MaxValue;

    /// <summary>The minimum value for an ARGB byte channel.</summary>
    internal const int MinimumColorChannelValue = byte.MinValue;

    /// <summary>The maximum value for an ARGB byte channel.</summary>
    internal const int MaximumColorChannelValue = byte.MaxValue;

    /// <summary>The midpoint value for an ARGB byte channel.</summary>
    internal const int MidpointColorChannelValue = 128;

    /// <summary>The minimum hue angle in degrees.</summary>
    internal const int MinimumHueDegrees = 0;

    /// <summary>The full hue-circle angle in degrees.</summary>
    internal const int FullHueDegrees = 360;

    /// <summary>The gradient offset for the cyan hue stop.</summary>
    internal const double CyanGradientOffset = 0.5D;

    /// <summary>The default large-change step for preview sliders.</summary>
    internal const double DefaultLargeChange = 10D;

    /// <summary>The default minimum height for preview sliders.</summary>
    internal const double DefaultMinimumHeight = 12D;

    /// <summary>The yellow hue stop angle in degrees.</summary>
    private const int YellowHueDegrees = 60;

    /// <summary>The green hue stop angle in degrees.</summary>
    private const int GreenHueDegrees = 120;

    /// <summary>The cyan hue stop angle in degrees.</summary>
    private const int CyanHueDegrees = 180;

    /// <summary>The blue hue stop angle in degrees.</summary>
    private const int BlueHueDegrees = 240;

    /// <summary>The magenta hue stop angle in degrees.</summary>
    private const int MagentaHueDegrees = 300;

    /// <summary>The gradient offset for the yellow hue stop.</summary>
    private const double YellowGradientOffset = 1D / 6D;

    /// <summary>The gradient offset for the green hue stop.</summary>
    private const double GreenGradientOffset = 2D / 6D;

    /// <summary>The gradient offset for the blue hue stop.</summary>
    private const double BlueGradientOffset = 4D / 6D;

    /// <summary>The gradient offset for the magenta hue stop.</summary>
    private const double MagentaGradientOffset = 5D / 6D;

    /// <summary>The metadata of the previewed color.</summary>
    /// <returns>New metadata.</returns>
    internal static PropertyMetadata CurrentColorStateMetadata() => new(OnColorStateChanged);

    /// <summary>The metadata of the bindable small step. The default is 1.</summary>
    /// <returns>New metadata.</returns>
    internal static PropertyMetadata SmallChangeBindableMetadata() => new(1.0, OnSmallChangeBindableChanged);

    /// <summary>Replaces the gradient stops while retaining the collection instance.</summary>
    /// <param name="target">The collection.</param>
    /// <param name="gradientStops">The stops to add in order.</param>
    internal static void SetGradient(GradientStopCollection target, IEnumerable<GradientStop> gradientStops)
    {
        target.Clear();
        foreach (var gradientStop in gradientStops)
        {
            target.Add(gradientStop);
        }
    }

    /// <summary>Makes the gradient hold the given stops, reusing the stop objects it already has.</summary>
    /// <param name="target">The collection.</param>
    /// <param name="stops">The stops in order.</param>
    /// <remarks>A preview is redrawn on every pointer move while a color is dragged.</remarks>
    internal static void UpdateStops(GradientStopCollection target, ReadOnlySpan<PreviewStop> stops)
    {
        for (var index = 0; index < stops.Length; index++)
        {
            var (color, offset) = stops[index];
            if (index == target.Count)
            {
                target.Add(new(color, offset));
                continue;
            }

            var stop = target[index];
            if (stop.IsFrozen)
            {
                target[index] = new(color, offset);
                continue;
            }

            if (stop.Color != color)
            {
                stop.Color = color;
            }

            if (!DoubleComparison.AreClose(stop.Offset, offset))
            {
                stop.Offset = offset;
            }
        }

        while (target.Count > stops.Length)
        {
            target.RemoveAt(target.Count - 1);
        }
    }

    /// <summary>Colors the two ends of a slider.</summary>
    /// <param name="slider">The slider.</param>
    /// <param name="start">The low end.</param>
    /// <param name="end">The high end.</param>
    internal static void SetCaps(IPreviewColorSlider slider, Color start, Color end)
    {
        SetColor(slider.LeftCapColor, start);
        SetColor(slider.RightCapColor, end);
    }

    /// <summary>Draws the whole hue circle.</summary>
    /// <typeparam name="T">The slider type.</typeparam>
    /// <param name="slider">The slider.</param>
    /// <param name="colorOfHue">The preview color of a hue in degrees.</param>
    internal static void DrawHueCircle<T>(T slider, Func<T, int, Color> colorOfHue)
        where T : IPreviewColorSlider
    {
        var start = colorOfHue(slider, MinimumHueDegrees);
        var end = colorOfHue(slider, FullHueDegrees);
        SetCaps(slider, start, end);
        UpdateStops(
            slider.BackgroundGradient,
            [
                new(start, 0),
                new(colorOfHue(slider, YellowHueDegrees), YellowGradientOffset),
                new(colorOfHue(slider, GreenHueDegrees), GreenGradientOffset),
                new(colorOfHue(slider, CyanHueDegrees), CyanGradientOffset),
                new(colorOfHue(slider, BlueHueDegrees), BlueGradientOffset),
                new(colorOfHue(slider, MagentaHueDegrees), MagentaGradientOffset),
                new(end, 1),
            ]);
    }

    /// <summary>Moves the value by the small step per wheel notch and keeps it within the slider's bounds.</summary>
    /// <param name="sender">The slider that received the wheel event.</param>
    /// <param name="args">The wheel movement. The handler marks the event as handled.</param>
    internal static void OnPreviewMouseWheel(object sender, MouseWheelEventArgs args)
    {
        var slider = (Slider)sender;
        slider.Value = NumberLimits.MoveByWheel(slider.Value, slider.SmallChange, args.Delta, slider.Minimum, slider.Maximum);
        args.Handled = true;
    }

    /// <summary>Rebuilds the gradient when the current color changes.</summary>
    /// <param name="d">The slider that received the new color state.</param>
    /// <param name="e">The property change data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnColorStateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((IPreviewColorSliderHost)d).GenerateBackground();

    /// <summary>Copies a new bindable step to the slider.</summary>
    /// <param name="d">The slider whose step changed.</param>
    /// <param name="e">The property change data that supplies the new step.</param>
    private static void OnSmallChangeBindableChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((Slider)d).SmallChange = (double)e.NewValue;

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
}
