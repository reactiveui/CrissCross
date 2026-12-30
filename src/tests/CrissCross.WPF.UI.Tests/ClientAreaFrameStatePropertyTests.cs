// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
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

/// <summary>Property tests for <c>ClientAreaFrameState</c>.</summary>
public sealed class ClientAreaFrameStatePropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<ClientAreaFrameState>[] Members =
    [
        StateChanges.Member(
            static (ClientAreaFrameState state, Thickness? value) => state with { ResizeFrame = value },
            static state => state.ResizeFrame,
            StateValues.OrNone([default(Thickness), new Thickness(1D)])),
        StateChanges.Member(
            static (ClientAreaFrameState state, Thickness? value) => state with { NonClientFrame = value },
            static state => state.NonClientFrame,
            StateValues.OrNone([default(Thickness), new Thickness(1D)])),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(ClientAreaFrameState), Members)).ThrowsNothing();
}
