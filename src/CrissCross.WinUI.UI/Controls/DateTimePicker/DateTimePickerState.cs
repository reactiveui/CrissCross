// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using NativeComboBox = Microsoft.UI.Xaml.Controls.ComboBox;
using NativeTextBlock = Microsoft.UI.Xaml.Controls.TextBlock;
using NativeToggleButton = Microsoft.UI.Xaml.Controls.Primitives.ToggleButton;
using SystemTimeProvider = System.TimeProvider;
#if REACTIVELIST_REACTIVE
using Calendar = CrissCross.Reactive.WinUI.UI.Controls.Calendar;
#else
using Calendar = CrissCross.WinUI.UI.Controls.Calendar;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>The values of a <see cref="DateTimePicker"/> that change.</summary>
internal readonly record struct DateTimePickerState
{
    /// <summary>Gets the button in the current template.</summary>
    internal NativeToggleButton? Toggle { get; init; }

    /// <summary>Gets the date and time text in the current template.</summary>
    internal NativeTextBlock? Display { get; init; }

    /// <summary>Gets the popup in the current template.</summary>
    internal Popup? Popup { get; init; }

    /// <summary>Gets the calendar in the current template.</summary>
    internal Calendar? Calendar { get; init; }

    /// <summary>Gets the hour list in the current template.</summary>
    internal NativeComboBox? Hours { get; init; }

    /// <summary>Gets the minute list in the current template.</summary>
    internal NativeComboBox? Minutes { get; init; }

    /// <summary>Gets the save button in the current template.</summary>
    internal ButtonBase? Save { get; init; }
}
