// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
#else
using CrissCross.WPF.UI;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Property tests for <c>AppBarState</c>.</summary>
public sealed class AppBarStatePropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<AppBarState>[] Members =
    [
        StateChanges.Member(
            static (AppBarState state, bool value) => state with { AppBarVisible = value },
            static state => state.AppBarVisible,
            [false, true]),
        StateChanges.Member(
            static (AppBarState state, bool value) => state with { MouseIsOverAppBar = value },
            static state => state.MouseIsOverAppBar,
            [false, true]),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(AppBarState), Members)).ThrowsNothing();
}
