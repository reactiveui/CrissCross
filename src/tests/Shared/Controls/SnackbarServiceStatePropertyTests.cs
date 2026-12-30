// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Property tests for <c>SnackbarServiceState</c>.</summary>
public sealed class SnackbarServiceStatePropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<SnackbarServiceState>[] Members =
    [
        StateChanges.Member(
            static (SnackbarServiceState state, SnackbarPresenter? value) => state with { Presenter = value },
            static state => state.Presenter,
            StateValues.OrNull(StateValues.Instances<SnackbarPresenter>())),
        StateChanges.Member(
            static (SnackbarServiceState state, Snackbar? value) => state with { Snackbar = value },
            static state => state.Snackbar,
            StateValues.OrNull(StateValues.Instances<Snackbar>())),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(SnackbarServiceState), Members)).ThrowsNothing();
}
