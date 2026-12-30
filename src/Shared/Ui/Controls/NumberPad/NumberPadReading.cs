// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>A value of a number pad button, with who set it.</summary>
/// <typeparam name="T">The numeric type the value is read as.</typeparam>
/// <param name="UserChanged">Whether the user entered the value.</param>
/// <param name="Value">The value.</param>
[System.Diagnostics.DebuggerDisplay("{Value} (user changed: {UserChanged})")]
public readonly record struct NumberPadReading<T>(bool UserChanged, T Value)
    where T : struct;
