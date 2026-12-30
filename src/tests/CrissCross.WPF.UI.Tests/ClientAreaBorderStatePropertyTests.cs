// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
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

/// <summary>Property tests for <c>ClientAreaBorderState</c>.</summary>
public sealed class ClientAreaBorderStatePropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<ClientAreaBorderState>[] Members =
    [
        StateChanges.Member(
            static (ClientAreaBorderState state, IDisposable? value) => state with { WindowStateChangedSubscription = value },
            static state => state.WindowStateChangedSubscription,
            StateValues.OrNull<IDisposable>([new MemoryStream(), new MemoryStream()])),
        StateChanges.Member(
            static (ClientAreaBorderState state, IDisposable? value) => state with { WindowClosingSubscription = value },
            static state => state.WindowClosingSubscription,
            StateValues.OrNull<IDisposable>([new MemoryStream(), new MemoryStream()])),
        StateChanges.Member(
            static (ClientAreaBorderState state, System.Windows.Window? value) => state with { OldWindow = value },
            static state => state.OldWindow,
            StateValues.OrNull(StateValues.Instances<System.Windows.Window>())),
        StateChanges.Member(
            static (ClientAreaBorderState state, bool value) => state with { BorderBrushApplied = value },
            static state => state.BorderBrushApplied,
            [false, true]),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(ClientAreaBorderState), Members)).ThrowsNothing();
}
