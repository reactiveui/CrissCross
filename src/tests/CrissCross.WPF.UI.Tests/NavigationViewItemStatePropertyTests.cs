// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI.Primitives.Disposables;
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

/// <summary>Property tests for <c>NavigationViewItemState</c>.</summary>
public sealed class NavigationViewItemStatePropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<NavigationViewItemState>[] Members =
    [
        StateChanges.Member(
            static (NavigationViewItemState state, CompositeDisposable? value) => state with { Subscriptions = value },
            static state => state.Subscriptions,
            StateValues.OrNull(StateValues.Instances<CompositeDisposable>())),
        StateChanges.Member(
            static (NavigationViewItemState state, Action? value) => state with { SubMenuChanged = value },
            static state => state.SubMenuChanged,
            StateValues.OrNull([static () => { }, static () => { }])),
        StateChanges.Member(
            static (NavigationViewItemState state, System.Windows.Controls.Grid? value) => state with { ChevronGrid = value },
            static state => state.ChevronGrid,
            StateValues.OrNull(StateValues.Instances<System.Windows.Controls.Grid>())),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(NavigationViewItemState), Members)).ThrowsNothing();
}
