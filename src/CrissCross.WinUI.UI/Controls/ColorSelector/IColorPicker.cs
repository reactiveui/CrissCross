// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>A control that edits one color.</summary>
public interface IColorPicker : IColorStateStorage
{
    /// <summary>Occurs when the selected color changes.</summary>
    event EventHandler<ColorRoutedEventArgs>? ColorChanged;

    /// <summary>Gets or sets the selected color.</summary>
    Windows.UI.Color SelectedColor { get; set; }

    /// <summary>Gets or sets the color as channels that a template can bind.</summary>
    NotifyableColor Color { get; set; }
}
