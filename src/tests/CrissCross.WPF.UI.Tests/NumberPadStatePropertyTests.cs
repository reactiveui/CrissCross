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

/// <summary>Property tests for <c>NumberPadState</c>.</summary>
public sealed class NumberPadStatePropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<NumberPadState>[] Members =
    [
        StateChanges.Member(
            static (NumberPadState state, DispatcherTimer? value) => state with { LimitsTimer = value },
            static state => state.LimitsTimer,
            StateValues.OrNull(StateValues.Instances<DispatcherTimer>())),
        StateChanges.Member(
            static (NumberPadState state, string? value) => state with { CurrentValue = value },
            static state => state.CurrentValue,
            StateValues.OrNull([string.Empty, "one", "two"])),
        StateChanges.Member(
            static (NumberPadState state, bool value) => state with { HasFocus = value },
            static state => state.HasFocus,
            [false, true]),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(NumberPadState), Members)).ThrowsNothing();
}
