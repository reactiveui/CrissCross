// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>A color picker: a selected color and the editable components it is made of.</summary>
public interface IColorPicker : IColorStateStorage
{
    /// <summary>Occurs when the picker reports a different color in <see cref="ColorRoutedEventArgs"/>.</summary>
    event EventHandler<RoutedEventArgs> ColorChanged;

    /// <summary>Gets or sets the selected color.</summary>
    Color SelectedColor { get; set; }

    /// <summary>Gets or sets the color model that supplies editable components to bindings.</summary>
    NotifyableColor Color { get; set; }
}
