// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>The template parts of a color picker, and whether it is updating itself.</summary>
/// <param name="RedSlider">The red slider (<c>PART_RedSlider</c>), or <see langword="null"/> when there is none.</param>
/// <param name="GreenSlider">The green slider (<c>PART_GreenSlider</c>), or <see langword="null"/> when there is none.</param>
/// <param name="BlueSlider">The blue slider (<c>PART_BlueSlider</c>), or <see langword="null"/> when there is none.</param>
/// <param name="AlphaSlider">The alpha slider (<c>PART_AlphaSlider</c>), or <see langword="null"/> when there is none.</param>
/// <param name="ColorPreview">The preview border (<c>PART_ColorPreview</c>), or <see langword="null"/> when there is none.</param>
/// <param name="HexTextBox">The hex text box (<c>PART_HexTextBox</c>), or <see langword="null"/> when there is none.</param>
/// <param name="IsUpdating">Set while the control updates its own values, so that those changes do not start another update.</param>
internal readonly record struct ColorPickerState(
    global::Avalonia.Controls.Slider? RedSlider,
    global::Avalonia.Controls.Slider? GreenSlider,
    global::Avalonia.Controls.Slider? BlueSlider,
    global::Avalonia.Controls.Slider? AlphaSlider,
    global::Avalonia.Controls.Border? ColorPreview,
    global::Avalonia.Controls.TextBox? HexTextBox,
    bool IsUpdating)
{
    /// <summary>Gets the hex text last made, kept because a drag often rounds to the same color.</summary>
    public ColorHexText Hex { get; init; }

    /// <summary>Gets the brush last given to the preview.</summary>
    public global::Avalonia.Media.SolidColorBrush? PreviewBrush { get; init; }
}
