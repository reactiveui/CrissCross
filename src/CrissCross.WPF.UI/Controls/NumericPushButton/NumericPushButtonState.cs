// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Threading;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>The values that change while the instance is in use.</summary>
/// <param name="ErrrorTimer">The timer used to clear the visible error state.</param>
/// <param name="IsEnabledFalseTimer">The timer used for temporary button disablement.</param>
/// <param name="Keypad">The keypad currently owned by the button, if any.</param>
/// <param name="RestoringValue">Set while a rejected value is being replaced by the one before it.</param>
/// <param name="KeypadHeld">Set while an open keypad holds its button disabled.</param>
internal readonly record struct NumericPushButtonState(
    DispatcherTimer ErrrorTimer,
    DispatcherTimer IsEnabledFalseTimer,
    NumberPad? Keypad,
    bool RestoringValue,
    bool KeypadHeld);
