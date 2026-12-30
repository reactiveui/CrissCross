// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>What <see cref="ColorPickers"/> needs from a picker control with a secondary and a hint color.</summary>
internal interface IDualColorPickerHost : IColorPickerHost, IDualColorPicker, ISecondColorStorage
{
    /// <summary>Gets or sets the full picker state for the secondary color.</summary>
    new ColorState SecondColorState { get; set; }

    /// <summary>Gets or sets the values that change while the picker is in use.</summary>
    DualPickerControlBaseState DualState { get; set; }
}
