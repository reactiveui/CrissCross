// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;
using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Compares the colour members that the pickers share with a plain model of their rules.</summary>
internal static class PickerChecks
{
    /// <summary>The samples of each property. Building controls is slow, so this is below the default.</summary>
    private const int Iterations = 25;

    /// <summary>The kinds of write that a picker with one colour takes.</summary>
    private const int SingleKinds = 3;

    /// <summary>The full intensity of a channel.</summary>
    private const double Full = byte.MaxValue;

    /// <summary>A colour that is often one of a few, so that writes repeat.</summary>
    private static readonly Gen<Color> AnyColor = Gen.OneOf(
        Gen.OneOf(Microsoft.UI.Colors.Black, Microsoft.UI.Colors.White, Microsoft.UI.Colors.Red),
        UiValues.AnyColor);

    /// <summary>Checks the colour state, the selected colour, the channel model and the change event follow each other.</summary>
    /// <param name="create">Creates a picker.</param>
    /// <param name="stateProperty">The property of the colour state.</param>
    /// <param name="selectedProperty">The property of the selected colour.</param>
    /// <param name="modelProperty">The property of the channel model.</param>
    /// <returns>True when every write follows the model.</returns>
    internal static Task<bool> FollowsTheMainColor(
        Func<IColorPicker> create,
        DependencyProperty stateProperty,
        DependencyProperty selectedProperty,
        DependencyProperty modelProperty)
    {
        Gen.Select(Gen.Int[0, SingleKinds - 1], AnyColor, static (kind, color) => new ColorWrite(kind, color))
            .Array[1, 8]
            .Sample(
                writes =>
                {
                    var picker = create();
                    var owner = (DependencyObject)picker;
                    List<Color> raised = [];
                    picker.ColorChanged += (_, e) => raised.Add(e.Color);
                    var model = picker.Color;
                    var expected = Microsoft.UI.Colors.Black;
                    List<Color> changes = [];
                    foreach (var write in writes)
                    {
                        var next = Write(picker, write, expected);
                        if (next != expected)
                        {
                            changes.Add(next);
                            expected = next;
                        }

                        if (picker.SelectedColor != expected || !Describes(picker.ColorState, expected) || !Reads(model, expected))
                        {
                            return false;
                        }
                    }

                    return ReferenceEquals(picker.Color, model)
                        && ReferenceEquals(owner.GetValue(modelProperty), model)
                        && Equals(owner.GetValue(selectedProperty), expected)
                        && Equals(owner.GetValue(stateProperty), picker.ColorState)
                        && raised.SequenceEqual(changes);
                },
                iter: Iterations,
                threads: 1);
        return Task.FromResult(true);
    }

    /// <summary>Checks the channel model can be replaced and a replacement is kept.</summary>
    /// <param name="create">Creates a picker.</param>
    /// <returns>True when the replacement is read back.</returns>
    internal static Task<bool> KeepsAReplacedModel(Func<IColorPicker> create)
    {
        var picker = create();
        var replacement = create().Color;
        picker.Color = replacement;
        return Task.FromResult(ReferenceEquals(picker.Color, replacement));
    }

    /// <summary>Checks the second colour follows its state and its setting.</summary>
    /// <param name="create">Creates a picker.</param>
    /// <param name="stateProperty">The property of the second colour state.</param>
    /// <param name="colorProperty">The property of the second colour.</param>
    /// <returns>True when every write follows the model.</returns>
    internal static Task<bool> FollowsTheSecondColor(
        Func<IDualColorPicker> create,
        DependencyProperty stateProperty,
        DependencyProperty colorProperty)
    {
        Gen.Select(Gen.Bool, AnyColor, static (asState, color) => new ColorWrite(asState ? 1 : 0, color))
            .Array[1, 8]
            .Sample(
                writes =>
                {
                    var picker = create();
                    var owner = (DependencyObject)picker;
                    var model = picker.SecondColor;
                    var main = picker.ColorState;
                    foreach (var write in writes)
                    {
                        if (write.Kind == 1)
                        {
                            picker.SecondColorState = StateOf(write.Color);
                        }
                        else
                        {
                            picker.SecondaryColor = write.Color;
                        }

                        if (picker.SecondaryColor != write.Color || !Describes(picker.SecondColorState, write.Color) || !Reads(model, write.Color))
                        {
                            return false;
                        }
                    }

                    var replacement = create().SecondColor;
                    picker.SecondColor = replacement;
                    return picker.ColorState == main
                        && ReferenceEquals(picker.SecondColor, replacement)
                        && Equals(owner.GetValue(colorProperty), picker.SecondaryColor)
                        && Equals(owner.GetValue(stateProperty), picker.SecondColorState);
                },
                iter: Iterations,
                threads: 1);
        return Task.FromResult(true);
    }

    /// <summary>Checks the hint colour follows its state and its setting, and can become the main colour.</summary>
    /// <param name="create">Creates a picker.</param>
    /// <param name="stateProperty">The property of the hint colour state.</param>
    /// <param name="colorProperty">The property of the hint colour.</param>
    /// <param name="useProperty">The property that shows the hint.</param>
    /// <returns>True when every write follows the model.</returns>
    internal static Task<bool> FollowsTheHintColor(
        Func<IDualColorPicker> create,
        DependencyProperty stateProperty,
        DependencyProperty colorProperty,
        DependencyProperty useProperty)
    {
        Gen.Select(Gen.Bool, AnyColor, static (asState, color) => new ColorWrite(asState ? 1 : 0, color))
            .Array[1, 8]
            .Sample(
                writes =>
                {
                    var picker = create();
                    var owner = (DependencyObject)picker;
                    var model = picker.HintNotifyableColor;
                    foreach (var write in writes)
                    {
                        var changed = picker.HintColorState != StateOf(write.Color);
                        if (write.Kind == 1)
                        {
                            picker.HintColorState = StateOf(write.Color);
                        }
                        else
                        {
                            picker.HintColor = write.Color;
                        }

                        if ((changed && picker.HintColor != write.Color) || !Describes(picker.HintColorState, write.Color) || !Reads(model, write.Color))
                        {
                            return false;
                        }
                    }

                    picker.UseHintColor = !picker.UseHintColor;
                    var used = picker.UseHintColor;
                    picker.SetMainColorFromHintColor();
                    var replacement = create().HintNotifyableColor;
                    picker.HintNotifyableColor = replacement;
                    return used
                        && picker.ColorState == picker.HintColorState
                        && picker.SelectedColor == writes[^1].Color
                        && ReferenceEquals(picker.HintNotifyableColor, replacement)
                        && Equals(owner.GetValue(useProperty), true)
                        && Equals(owner.GetValue(colorProperty), picker.HintColor)
                        && Equals(owner.GetValue(stateProperty), picker.HintColorState);
                },
                iter: Iterations,
                threads: 1);
        return Task.FromResult(true);
    }

    /// <summary>Checks each swap exchanges the two colours.</summary>
    /// <param name="create">Creates a picker.</param>
    /// <returns>True when an odd number of swaps exchanges the colours and an even number does not.</returns>
    internal static Task<bool> SwapsTheColors(Func<IDualColorPicker> create)
    {
        Gen.Select(AnyColor, AnyColor, Gen.Int[1, 4], static (first, second, swaps) => new ColorsToSwap(first, second, swaps))
            .Sample(
                input =>
                {
                    var picker = create();
                    picker.SelectedColor = input.First;
                    picker.SecondaryColor = input.Second;
                    for (var index = 0; index < input.Swaps; index++)
                    {
                        picker.SwapColors();
                    }

                    var swapped = (input.Swaps & 1) == 1;
                    return picker.SelectedColor == (swapped ? input.Second : input.First)
                        && picker.SecondaryColor == (swapped ? input.First : input.Second);
                },
                iter: Iterations,
                threads: 1);
        return Task.FromResult(true);
    }

    /// <summary>Gets the state that describes a colour.</summary>
    /// <param name="color">The colour.</param>
    /// <returns>The state.</returns>
    private static ColorState StateOf(Color color)
    {
        var state = default(ColorState);
        state.SetARGB(color.A / Full, color.R / Full, color.G / Full, color.B / Full);
        return state;
    }

    /// <summary>Writes a colour to a picker through its state, its setting or one channel of its model.</summary>
    /// <param name="picker">The picker.</param>
    /// <param name="write">The way and the colour.</param>
    /// <param name="before">The colour before the write.</param>
    /// <returns>The colour that the picker must show after the write.</returns>
    private static Color Write(IColorPicker picker, ColorWrite write, Color before)
    {
        switch (write.Kind)
        {
            case 0:
            {
                picker.ColorState = StateOf(write.Color);
                return write.Color;
            }

            case 1:
            {
                picker.SelectedColor = write.Color;
                return write.Color;
            }

            default:
            {
                picker.Color.RGB_R = write.Color.R;
                return Color.FromArgb(before.A, write.Color.R, before.G, before.B);
            }
        }
    }

    /// <summary>Gets whether a state describes a colour.</summary>
    /// <param name="state">The state.</param>
    /// <param name="color">The colour.</param>
    /// <returns>Whether every channel rounds to the channel of the colour.</returns>
    private static bool Describes(ColorState state, Color color) =>
        Channel(state.A * Full) == color.A
        && Channel(state.RGB_R * Full) == color.R
        && Channel(state.RGB_G * Full) == color.G
        && Channel(state.RGB_B * Full) == color.B;

    /// <summary>Gets whether a channel model reads a colour.</summary>
    /// <param name="model">The model.</param>
    /// <param name="color">The colour.</param>
    /// <returns>Whether every channel rounds to the channel of the colour.</returns>
    private static bool Reads(NotifyableColor model, Color color) =>
        Channel(model.A) == color.A
        && Channel(model.RGB_R) == color.R
        && Channel(model.RGB_G) == color.G
        && Channel(model.RGB_B) == color.B;

    /// <summary>Rounds an intensity to a channel.</summary>
    /// <param name="value">The intensity from 0 to 255.</param>
    /// <returns>The channel.</returns>
    private static byte Channel(double value) => (byte)Math.Round(value);
}
