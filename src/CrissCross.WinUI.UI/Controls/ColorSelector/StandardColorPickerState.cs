// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using NativeComboBox = Microsoft.UI.Xaml.Controls.ComboBox;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>The values of a <see cref="StandardColorPicker"/> that change.</summary>
internal readonly record struct StandardColorPickerState
{
    /// <summary>Gets the color model list in the current template.</summary>
    internal NativeComboBox? PickerTypes { get; init; }
}
