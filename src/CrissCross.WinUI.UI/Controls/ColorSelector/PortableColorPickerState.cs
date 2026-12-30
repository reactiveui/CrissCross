// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls.Primitives;
using NativeToggleButton = Microsoft.UI.Xaml.Controls.Primitives.ToggleButton;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>The values of a <see cref="PortableColorPicker"/> that change.</summary>
internal readonly record struct PortableColorPickerState
{
    /// <summary>Gets the button in the current template.</summary>
    internal NativeToggleButton? Toggle { get; init; }

    /// <summary>Gets the popup in the current template.</summary>
    internal Popup? Popup { get; init; }
}
