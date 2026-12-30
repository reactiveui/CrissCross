// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>The values of a <see cref="SquarePicker"/> that change.</summary>
internal readonly record struct SquarePickerState
{
    /// <summary>Gets a value indicating whether the picker copies the color to the square, so that the square must not write the color.</summary>
    internal bool IsReading { get; init; }
}
