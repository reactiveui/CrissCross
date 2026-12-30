// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI;
using CrissCross.Reactive.WinUI.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI;
using CrissCross.WinUI.UI;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF;
using CrissCross.Reactive.WPF.UI;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF;
using CrissCross.WPF.UI;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Property tests for <c>ApplicationVMHostServiceState</c>.</summary>
public sealed class ApplicationVMHostServiceStatePropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<ApplicationVMHostServiceState>[] Members =
    [
        StateChanges.Member(
            static (ApplicationVMHostServiceState state, INavigationHostWindow? value) => state with { NavigationWindow = value },
            static state => state.NavigationWindow,
            StateValues.OrNull(Array.ConvertAll(StateValues.Instances<NavigationWindow>(), static window => (INavigationHostWindow)window))),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(ApplicationVMHostServiceState), Members)).ThrowsNothing();
}
