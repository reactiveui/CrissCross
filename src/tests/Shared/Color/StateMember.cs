// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>One value of a state record, with the ways to change and read it.</summary>
/// <typeparam name="TState">The state record.</typeparam>
/// <param name="Change">Changes the value with <c>with</c>, taking the choice numbered by the second argument.</param>
/// <param name="Read">Reads the value from a state.</param>
/// <param name="Choose">The value that a choice number stands for.</param>
internal sealed record StateMember<TState>(
    Func<TState, int, TState> Change,
    Func<TState, object?> Read,
    Func<int, object?> Choose);
