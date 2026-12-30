// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>The values that change while the instance is in use.</summary>
/// <param name="SecondColorDecorator">Connects the secondary color's change notifications to the picker state.</param>
/// <param name="HintColorDecorator">Connects the hint color's change notifications to the picker state.</param>
/// <param name="IgnoreSecondaryColorChange">Skips notifications that would write the secondary color back to its dependency property.</param>
/// <param name="IgnoreSecondaryColorPropertyChange">Skips the secondary dependency property callback while the notifying color writes to it.</param>
/// <param name="IgnoreHintNotifyableColorChange">Skips notifications that would write the hint color back to its dependency property.</param>
/// <param name="IgnoreHintColorPropertyChange">Skips the hint dependency property callback while the notifying color writes to it.</param>
internal readonly record struct DualPickerControlBaseState(
    SecondColorDecorator SecondColorDecorator,
    HintColorDecorator HintColorDecorator,
    bool IgnoreSecondaryColorChange,
    bool IgnoreSecondaryColorPropertyChange,
    bool IgnoreHintNotifyableColorChange,
    bool IgnoreHintColorPropertyChange);
