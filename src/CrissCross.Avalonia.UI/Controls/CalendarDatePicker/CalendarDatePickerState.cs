// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>The part of a calendar date picker that is made when the calendar is first opened.</summary>
/// <param name="Popup">The popup that holds the calendar, or <see langword="null"/> before it is created.</param>
internal readonly record struct CalendarDatePickerState(global::Avalonia.Controls.Primitives.Popup? Popup);
