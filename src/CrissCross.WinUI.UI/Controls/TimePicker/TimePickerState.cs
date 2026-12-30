// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using NativeTextBlock = Microsoft.UI.Xaml.Controls.TextBlock;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="TimePicker"/> that change.</summary>
internal readonly record struct TimePickerState
{
    /// <summary>Gets the list of hours and minutes, created when it first opens.</summary>
    internal TimePickerFlyout? Flyout { get; init; }

    /// <summary>Gets the hour text in the current template.</summary>
    internal NativeTextBlock? Hour { get; init; }

    /// <summary>Gets the minute text in the current template.</summary>
    internal NativeTextBlock? Minute { get; init; }

    /// <summary>Gets the AM or PM text in the current template.</summary>
    internal NativeTextBlock? Period { get; init; }
}
