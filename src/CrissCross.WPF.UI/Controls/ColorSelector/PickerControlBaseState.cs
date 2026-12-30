// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>The values that change while the instance is in use.</summary>
/// <param name="PreviousColor">The last reported color, used to avoid raising the same change twice in a row.</param>
/// <param name="IgnoreColorPropertyChange">Prevents a selection written by the picker from updating the model again.</param>
/// <param name="IgnoreColorChange">Prevents intermediate component changes from replacing the incoming selection.</param>
internal readonly record struct PickerControlBaseState(
    Color PreviousColor,
    bool IgnoreColorPropertyChange,
    bool IgnoreColorChange);
