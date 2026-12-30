// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>What <see cref="ColorPickers"/> needs from a picker control.</summary>
internal interface IColorPickerHost : IColorPicker
{
    /// <summary>Gets or sets the values that change while the picker is in use.</summary>
    PickerControlBaseState PickerState { get; set; }

    /// <summary>Raises a routed event on the control.</summary>
    /// <param name="e">The event.</param>
    void RaiseEvent(RoutedEventArgs e);

    /// <summary>Sets a property without replacing its binding.</summary>
    /// <param name="dp">The property.</param>
    /// <param name="value">The value.</param>
    void SetCurrentValue(DependencyProperty dp, object value);
}
