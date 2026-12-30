// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.UI.Xaml.Controls;
using NativeTextBlock = Microsoft.UI.Xaml.Controls.TextBlock;
using SystemTimeProvider = System.TimeProvider;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="DateTimeRangePicker"/> that change.</summary>
internal readonly record struct DateTimeRangePickerState
{
    /// <summary>Gets the range text in the current template.</summary>
    internal NativeTextBlock? RangeText { get; init; }

    /// <summary>Gets the validation text in the current template.</summary>
    internal NativeTextBlock? ValidationText { get; init; }
}
