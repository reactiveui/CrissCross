// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
#endif
using MessageBoxResult = System.Windows.MessageBoxResult;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Property tests for <c>MessageBoxAsyncState</c>.</summary>
public sealed class MessageBoxAsyncStatePropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<MessageBoxAsyncState>[] Members =
    [
        StateChanges.Member(
            static (MessageBoxAsyncState state, CustomMessageBoxResult value) => state with { CustomMessageBoxResult = value },
            static state => state.CustomMessageBoxResult,
            StateValues.Each<CustomMessageBoxResult>()),
        StateChanges.Member(
            static (MessageBoxAsyncState state, MessageBoxResult value) => state with { MessageBoxResult = value },
            static state => state.MessageBoxResult,
            StateValues.Each<MessageBoxResult>()),
        StateChanges.Member(
            static (MessageBoxAsyncState state, Button? value) => state with { CancelButton = value },
            static state => state.CancelButton,
            StateValues.OrNull(StateValues.Instances<Button>())),
        StateChanges.Member(
            static (MessageBoxAsyncState state, Button? value) => state with { CloseButton = value },
            static state => state.CloseButton,
            StateValues.OrNull(StateValues.Instances<Button>())),
        StateChanges.Member(
            static (MessageBoxAsyncState state, Button? value) => state with { NoButton = value },
            static state => state.NoButton,
            StateValues.OrNull(StateValues.Instances<Button>())),
        StateChanges.Member(
            static (MessageBoxAsyncState state, Button? value) => state with { Okbutton = value },
            static state => state.Okbutton,
            StateValues.OrNull(StateValues.Instances<Button>())),
        StateChanges.Member(
            static (MessageBoxAsyncState state, Button? value) => state with { YesButton = value },
            static state => state.YesButton,
            StateValues.OrNull(StateValues.Instances<Button>())),
        StateChanges.Member(
            static (MessageBoxAsyncState state, Button? value) => state with { CustomButton0 = value },
            static state => state.CustomButton0,
            StateValues.OrNull(StateValues.Instances<Button>())),
        StateChanges.Member(
            static (MessageBoxAsyncState state, Button? value) => state with { CustomButton1 = value },
            static state => state.CustomButton1,
            StateValues.OrNull(StateValues.Instances<Button>())),
        StateChanges.Member(
            static (MessageBoxAsyncState state, Button? value) => state with { CustomButton2 = value },
            static state => state.CustomButton2,
            StateValues.OrNull(StateValues.Instances<Button>())),
        StateChanges.Member(
            static (MessageBoxAsyncState state, Button? value) => state with { CustomButton3 = value },
            static state => state.CustomButton3,
            StateValues.OrNull(StateValues.Instances<Button>())),
        StateChanges.Member(
            static (MessageBoxAsyncState state, Button? value) => state with { CustomButton4 = value },
            static state => state.CustomButton4,
            StateValues.OrNull(StateValues.Instances<Button>())),
        StateChanges.Member(
            static (MessageBoxAsyncState state, Button? value) => state with { CustomButton5 = value },
            static state => state.CustomButton5,
            StateValues.OrNull(StateValues.Instances<Button>())),
        StateChanges.Member(
            static (MessageBoxAsyncState state, Button? value) => state with { CustomButton6 = value },
            static state => state.CustomButton6,
            StateValues.OrNull(StateValues.Instances<Button>())),
        StateChanges.Member(
            static (MessageBoxAsyncState state, Button? value) => state with { CustomButton7 = value },
            static state => state.CustomButton7,
            StateValues.OrNull(StateValues.Instances<Button>())),
        StateChanges.Member(
            static (MessageBoxAsyncState state, Button? value) => state with { CustomButton8 = value },
            static state => state.CustomButton8,
            StateValues.OrNull(StateValues.Instances<Button>())),
        StateChanges.Member(
            static (MessageBoxAsyncState state, Button? value) => state with { CustomButton9 = value },
            static state => state.CustomButton9,
            StateValues.OrNull(StateValues.Instances<Button>())),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(MessageBoxAsyncState), Members)).ThrowsNothing();
}
