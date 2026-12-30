// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>The color behaviour that the pickers share.</summary>
internal static class ColorPickers
{
    /// <summary>Creates the state of a new picker.</summary>
    /// <returns>The state.</returns>
    internal static PickerControlBaseState NewState() => new() { ReportedColor = Colors.Black };

    /// <summary>Creates the metadata of the color state property.</summary>
    /// <returns>The metadata.</returns>
    internal static PropertyMetadata ColorStateMetadata() => new(
        new ColorState(new(0, 0, 0), 1, new(0, 0, 0), new(0, 0, 0)),
        static (d, e) => OnColorStateChanged((IColorPickerHost)d, (ColorState)e.OldValue));

    /// <summary>Creates the metadata of the selected color property.</summary>
    /// <returns>The metadata.</returns>
    internal static PropertyMetadata SelectedColorMetadata() => new(
        Colors.Black,
        static (d, e) => OnSelectedColorChanged((IColorPickerHost)d, (Windows.UI.Color)e.NewValue));

    /// <summary>Creates the metadata of the second color state property.</summary>
    /// <returns>The metadata.</returns>
    internal static PropertyMetadata SecondColorStateMetadata() => new(
        new ColorState(new(1, 1, 1), 1, new(0, 0, 1), new(0, 0, 1)),
        static (d, e) => OnSecondColorStateChanged((IDualColorPickerHost)d, (ColorState)e.OldValue));

    /// <summary>Creates the metadata of the second color property.</summary>
    /// <returns>The metadata.</returns>
    internal static PropertyMetadata SecondaryColorMetadata() => new(
        Colors.White,
        static (d, e) => OnSecondaryColorChanged((IDualColorPickerHost)d, (Windows.UI.Color)e.NewValue));

    /// <summary>Creates the metadata of the hint color state property.</summary>
    /// <returns>The metadata.</returns>
    internal static PropertyMetadata HintColorStateMetadata() => new(
        new ColorState(new(0, 0, 0), 0, new(0, 0, 0), new(0, 0, 0)),
        static (d, e) => OnHintColorStateChanged((IDualColorPickerHost)d, (ColorState)e.OldValue));

    /// <summary>Creates the metadata of the hint color property.</summary>
    /// <returns>The metadata.</returns>
    internal static PropertyMetadata HintColorMetadata() => new(
        Colors.Transparent,
        static (d, e) => OnHintColorChanged((IDualColorPickerHost)d, (Windows.UI.Color)e.NewValue));

    /// <summary>Creates the metadata of the hint setting.</summary>
    /// <returns>The metadata.</returns>
    internal static PropertyMetadata UseHintColorMetadata() => new(false, static (d, _) => ((IDualColorPickerHost)d).OnUseHintColorChanged());

    /// <summary>Exchanges the main and the second color.</summary>
    /// <param name="picker">The picker.</param>
    internal static void Swap(IDualColorPickerHost picker)
    {
        var main = picker.ColorState;
        var second = ((ISecondColorStorage)picker).SecondColorState;
        ((ISecondColorStorage)picker).SecondColorState = main;
        picker.ColorState = second;
    }

    /// <summary>Follows a change of the main color state.</summary>
    /// <param name="picker">The picker.</param>
    /// <param name="oldState">The previous state.</param>
    private static void OnColorStateChanged(IColorPickerHost picker, ColorState oldState)
    {
        picker.ExistingColor?.UpdateEverything(oldState);
        picker.OnComponentsChanged();
        var color = PickerColors.ToColor(picker.ColorState);
        if (color == picker.PickerState.ReportedColor)
        {
            return;
        }

        picker.PickerState = picker.PickerState with { ReportedColor = color };
        picker.SelectedColor = color;
        picker.RaiseColorChanged(color);
    }

    /// <summary>Follows a change of the selected color.</summary>
    /// <param name="picker">The picker.</param>
    /// <param name="color">The new color.</param>
    private static void OnSelectedColorChanged(IColorPickerHost picker, Windows.UI.Color color)
    {
        // The state is more exact than the color, so a color that it already describes must not replace it.
        if (color == PickerColors.ToColor(picker.ColorState))
        {
            return;
        }

        picker.ColorState = PickerColors.WithColor(picker.ColorState, color);
    }

    /// <summary>Follows a change of the second color state.</summary>
    /// <param name="picker">The picker.</param>
    /// <param name="oldState">The previous state.</param>
    private static void OnSecondColorStateChanged(IDualColorPickerHost picker, ColorState oldState)
    {
        picker.SecondColor.UpdateEverything(oldState);
        picker.SecondaryColor = PickerColors.ToColor(picker.SecondColorState);
    }

    /// <summary>Follows a change of the second color.</summary>
    /// <param name="picker">The picker.</param>
    /// <param name="color">The new color.</param>
    private static void OnSecondaryColorChanged(IDualColorPickerHost picker, Windows.UI.Color color)
    {
        if (color == PickerColors.ToColor(picker.SecondColorState))
        {
            return;
        }

        picker.SecondColorState = PickerColors.WithColor(picker.SecondColorState, color);
    }

    /// <summary>Follows a change of the hint color state.</summary>
    /// <param name="picker">The picker.</param>
    /// <param name="oldState">The previous state.</param>
    private static void OnHintColorStateChanged(IDualColorPickerHost picker, ColorState oldState)
    {
        picker.HintNotifyableColor.UpdateEverything(oldState);
        picker.HintColor = PickerColors.ToColor(picker.HintColorState);
    }

    /// <summary>Follows a change of the hint color.</summary>
    /// <param name="picker">The picker.</param>
    /// <param name="color">The new color.</param>
    private static void OnHintColorChanged(IDualColorPickerHost picker, Windows.UI.Color color)
    {
        // Transparent white and the transparent black of the default state look the same, but the channels must follow the color.
        if (color == PickerColors.ToColor(picker.HintColorState))
        {
            return;
        }

        picker.HintColorState = PickerColors.WithColor(picker.HintColorState, color);
    }
}
