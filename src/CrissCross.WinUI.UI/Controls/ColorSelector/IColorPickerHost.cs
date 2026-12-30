// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>The members of a picker that the shared color behaviour uses.</summary>
internal interface IColorPickerHost : IColorPicker
{
    /// <summary>Gets the state of the picker.</summary>
    ref PickerControlBaseState PickerState { get; }

    /// <summary>Gets the channel model if one has been made.</summary>
    NotifyableColor? ExistingColor { get; }

    /// <summary>Reports a change of the color channels.</summary>
    void OnComponentsChanged();

    /// <summary>Raises the color changed event.</summary>
    /// <param name="color">The new color.</param>
    void RaiseColorChanged(Windows.UI.Color color);
}
