// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Threading;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Property tests for <c>NumericPushButtonState</c>.</summary>
public sealed class NumericPushButtonStatePropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<NumericPushButtonState>[] Members =
    [
        StateChanges.Member(
            static (NumericPushButtonState state, DispatcherTimer value) => state with { ErrrorTimer = value },
            static state => state.ErrrorTimer,
            StateValues.Instances<DispatcherTimer>()),
        StateChanges.Member(
            static (NumericPushButtonState state, DispatcherTimer value) => state with { IsEnabledFalseTimer = value },
            static state => state.IsEnabledFalseTimer,
            StateValues.Instances<DispatcherTimer>()),
        StateChanges.Member(
            static (NumericPushButtonState state, NumberPad? value) => state with { Keypad = value },
            static state => state.Keypad,
            StateValues.OrNull(StateValues.Instances<NumberPad>())),
        StateChanges.Member(
            static (NumericPushButtonState state, bool value) => state with { RestoringValue = value },
            static state => state.RestoringValue,
            [false, true]),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(NumericPushButtonState), Members)).ThrowsNothing();
}
