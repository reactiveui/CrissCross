// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using NativeSlider = Microsoft.UI.Xaml.Controls.Slider;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.UIExtensions;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.UIExtensions;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Compares the members that the preview colour sliders share with a plain model of them.</summary>
internal static class PreviewSliderChecks
{
    /// <summary>The samples of each property.</summary>
    private const int Iterations = 25;

    /// <summary>The error of an offset, which a gradient stop keeps in single precision.</summary>
    private const double OffsetTolerance = 1E-6;

    /// <summary>Checks the settings are read back, and the cap colours announce their replacement.</summary>
    /// <typeparam name="T">The slider type.</typeparam>
    /// <param name="create">Creates a slider.</param>
    /// <param name="properties">The dependency properties.</param>
    /// <returns>True when every setting follows the model.</returns>
    internal static Task<bool> KeepsTheSettings<T>(Func<T> create, PreviewSliderProperties properties)
        where T : NativeSlider, IPreviewColorSlider
    {
        Gen.Select(Gen.Int[1, 50], Gen.Int[0, byte.MaxValue], Gen.Int[0, byte.MaxValue], static (step, red, alpha) => new SliderSetting(step, red, alpha))
            .Sample(
                setting =>
                {
                    var slider = create();
                    List<string?> announced = [];
                    slider.PropertyChanged += (_, e) => announced.Add(e.PropertyName);
                    var state = default(ColorState);
                    state.SetARGB(setting.Alpha / (double)byte.MaxValue, setting.Red / (double)byte.MaxValue, 0D, 1D);
                    var left = new SolidColorBrush(Microsoft.UI.Colors.Teal);
                    var right = new SolidColorBrush(Microsoft.UI.Colors.Olive);
                    slider.SmallChangeBindable = setting.Step;
                    slider.CurrentColorState = state;
                    slider.LeftCapColor = left;
                    slider.RightCapColor = right;
                    return DoubleComparison.AreClose(slider.SmallChange, setting.Step)
                        && DoubleComparison.AreClose(slider.SmallChangeBindable, setting.Step)
                        && slider.CurrentColorState == state
                        && Equals(slider.GetValue(properties.CurrentColorState), state)
                        && ReferenceEquals(slider.LeftCapColor, left)
                        && ReferenceEquals(slider.GetValue(properties.LeftCapColor), left)
                        && ReferenceEquals(slider.RightCapColor, right)
                        && ReferenceEquals(slider.GetValue(properties.RightCapColor), right)
                        && announced.SequenceEqual(new[] { nameof(slider.LeftCapColor), nameof(slider.RightCapColor) });
                },
                iter: Iterations,
                threads: 1);
        return Task.FromResult(true);
    }

    /// <summary>Checks the gradient and the cap colours follow the colour and the component.</summary>
    /// <typeparam name="T">The slider type.</typeparam>
    /// <param name="create">Creates a slider.</param>
    /// <param name="components">The components that the slider can show.</param>
    /// <param name="setComponent">Selects the component.</param>
    /// <param name="preview">The colour at a position of the slider.</param>
    /// <param name="sections">The number of sections of the gradient of a component.</param>
    /// <returns>True when the gradient always matches.</returns>
    internal static Task<bool> DrawsTheComponent<T>(
        Func<T> create,
        string[] components,
        Action<T, string> setComponent,
        Func<ColorState, string, double, Windows.UI.Color> preview,
        Func<string, int> sections)
        where T : NativeSlider, IPreviewColorSlider
    {
        var steps = Gen.Select(Gen.OneOf(components), UiValues.AnyColor, static (component, color) => new ComponentAndColor(component, color)).Array[1, 6];
        return ShownSamples.Sample(
            steps,
            (panel, sequence) =>
            {
                var slider = create();
                _ = ShownSamples.Place(panel, slider);
                if (slider.BackgroundGradient.Count < 2)
                {
                    return false;
                }

                foreach (var step in sequence)
                {
                    var state = default(ColorState);
                    state.SetARGB(
                        step.Color.A / (double)byte.MaxValue,
                        step.Color.R / (double)byte.MaxValue,
                        step.Color.G / (double)byte.MaxValue,
                        step.Color.B / (double)byte.MaxValue);
                    setComponent(slider, step.Component);
                    slider.CurrentColorState = state;
                    if (!Matches(slider, sections(step.Component), offset => preview(state, step.Component, offset)))
                    {
                        return false;
                    }
                }

                return true;
            });
    }

    /// <summary>Gets whether the gradient has evenly spaced stops of the previewed colours, and the caps its ends.</summary>
    /// <param name="slider">The slider.</param>
    /// <param name="sections">The number of sections of the gradient.</param>
    /// <param name="preview">The colour at a position.</param>
    /// <returns>Whether everything matches.</returns>
    private static bool Matches(IPreviewColorSlider slider, int sections, Func<double, Windows.UI.Color> preview)
    {
        var stops = slider.BackgroundGradient;
        if (stops.Count != sections + 1)
        {
            return false;
        }

        for (var index = 0; index <= sections; index++)
        {
            var offset = index / (double)sections;
            if (Math.Abs(stops[index].Offset - offset) > OffsetTolerance || stops[index].Color != preview(offset))
            {
                return false;
            }
        }

        return slider.LeftCapColor.Color == preview(0D) && slider.RightCapColor.Color == preview(1D);
    }
}
