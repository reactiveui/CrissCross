// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using INavigationView = CrissCross.Reactive.WinUI.UI.Controls.INavigationView;
using NavigationView = CrissCross.Reactive.WinUI.UI.Controls.NavigationView;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using INavigationView = CrissCross.WinUI.UI.Controls.INavigationView;
using NavigationView = CrissCross.WinUI.UI.Controls.NavigationView;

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

/// <summary>Property tests for <c>NavigationServiceState</c>.</summary>
public sealed class NavigationServiceStatePropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<NavigationServiceState>[] Members =
    [
        StateChanges.Member(
            static (NavigationServiceState state, INavigationView? value) => state with { NavigationControl = value },
            static state => state.NavigationControl,
            StateValues.OrNull<INavigationView>([.. StateValues.Instances<NavigationView>()])),
        StateChanges.Member(
            static (NavigationServiceState state, IPageService? value) => state with { PageService = value },
            static state => state.PageService,
            StateValues.OrNull<IPageService>([new InertServices.Pages(), new InertServices.Pages()])),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(NavigationServiceState), Members)).ThrowsNothing();
}
