// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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

/// <summary>Property tests for <c>SnackbarPresenterState</c>.</summary>
public sealed class SnackbarPresenterStatePropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<SnackbarPresenterState>[] Members =
    [
        StateChanges.Member(
            static (SnackbarPresenterState state, Snackbar? value) => state with { Next = value },
            static state => state.Next,
            StateValues.OrNull(StateValues.Instances<Snackbar>())),
        StateChanges.Member(
            static (SnackbarPresenterState state, Task value) => state with { AllShown = value },
            static state => state.AllShown,
            StateValues.Instances<Task>()),
        StateChanges.Member(
            static (SnackbarPresenterState state, Task value) => state with { CurrentHidden = value },
            static state => state.CurrentHidden,
            StateValues.Instances<Task>()),
        StateChanges.Member(
            static (SnackbarPresenterState state, bool value) => state with { IsShowing = value },
            static state => state.IsShowing,
            [false, true]),
        StateChanges.Member(
            static (SnackbarPresenterState state, bool value) => state with { IsDisposed = value },
            static state => state.IsDisposed,
            [false, true]),
        StateChanges.Member(
            static (SnackbarPresenterState state, CancellationTokenSource value) => state with { CancellationTokenSource = value },
            static state => state.CancellationTokenSource,
            StateValues.Instances<CancellationTokenSource>()),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(SnackbarPresenterState), Members)).ThrowsNothing();
}
