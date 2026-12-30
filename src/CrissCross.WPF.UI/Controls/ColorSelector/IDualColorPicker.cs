// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>A color picker that also keeps a secondary color and a hint color.</summary>
public interface IDualColorPicker : IColorPicker, IHintColorStateStorage
{
    /// <summary>Gets or sets the full picker state for the secondary color.</summary>
    ColorState SecondColorState { get; set; }

    /// <summary>Gets or sets the secondary color object that reports channel changes.</summary>
    NotifyableColor SecondColor { get; set; }

    /// <summary>Gets or sets the secondary color for binding from other controls.</summary>
    Color SecondaryColor { get; set; }

    /// <summary>Gets or sets the hint color object that reports channel changes.</summary>
    NotifyableColor HintNotifyableColor { get; set; }

    /// <summary>Gets or sets the hint color for binding from other controls.</summary>
    Color HintColor { get; set; }

    /// <summary>Gets or sets a value indicating whether the display shows the optional hint swatch.</summary>
    bool UseHintColor { get; set; }

    /// <summary>Exchanges the full states of the main and secondary colors. The hint color stays the same.</summary>
    void SwapColors();

    /// <summary>Copies the full hint color state to the main color.</summary>
    void SetMainColorFromHintColor();
}
