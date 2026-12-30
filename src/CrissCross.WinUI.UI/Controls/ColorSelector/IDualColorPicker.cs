// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>A control that edits a main color, a second color and a hint color.</summary>
public interface IDualColorPicker : IColorPicker, IHintColorStateStorage
{
    /// <summary>Gets or sets the state of the second color.</summary>
    ColorState SecondColorState { get; set; }

    /// <summary>Gets or sets the second color as channels that a template can bind.</summary>
    NotifyableColor SecondColor { get; set; }

    /// <summary>Gets or sets the second color.</summary>
    Windows.UI.Color SecondaryColor { get; set; }

    /// <summary>Gets or sets the hint color as channels that a template can bind.</summary>
    NotifyableColor HintNotifyableColor { get; set; }

    /// <summary>Gets or sets the hint color.</summary>
    Windows.UI.Color HintColor { get; set; }

    /// <summary>Gets or sets a value indicating whether the hint color is offered.</summary>
    bool UseHintColor { get; set; }

    /// <summary>Exchanges the main and the second color.</summary>
    void SwapColors();

    /// <summary>Makes the hint color the main color.</summary>
    void SetMainColorFromHintColor();
}
