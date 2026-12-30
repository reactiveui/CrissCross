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
/// <param name="LimitsTimer">The timer used to clear the input limit warning.</param>
/// <param name="CurrentValue">The editable number text, including any sign or separator.</param>
/// <param name="HasFocus">Tracks whether the numeric editor handles the keyboard input itself.</param>
/// <param name="OwnerWasEnabled">Whether an owner that is not an element was enabled before the keypad opened.</param>
internal readonly record struct NumberPadState(
    DispatcherTimer? LimitsTimer,
    string? CurrentValue,
    bool HasFocus,
    bool OwnerWasEnabled);
