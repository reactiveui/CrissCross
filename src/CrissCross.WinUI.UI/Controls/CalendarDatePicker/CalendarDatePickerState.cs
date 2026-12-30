// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="CalendarDatePicker"/> that change.</summary>
internal readonly record struct CalendarDatePickerState
{
    /// <summary>Gets the calendar popup, created when it first opens.</summary>
    internal Popup? Popup { get; init; }

    /// <summary>Gets the calendar in the popup.</summary>
    internal Calendar? Calendar { get; init; }
}
